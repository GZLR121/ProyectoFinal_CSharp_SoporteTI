// Autores: Gael Zair Limón Rodríguez, Sebastián Vázquez Hernández y Ervin Axel Rocha Mireles
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using SistemaSoporteTI.Dominio;

namespace SistemaSoporteTI.Servicios
{
    /// <summary>
    /// Servicio responsable de auditar, sanitizar y reconciliar importaciones CSV hacia SQL Server,
    /// así como exportar reportes de órdenes cerradas o corte diario a CSV.
    /// </summary>
    public class ServicioCatalogoCsv
    {
        /// <summary>
        /// Recorre línea por línea un archivo CSV de servicios/insumos, limpia caracteres basura,
        /// registra filas corruptas en bitácora sin abortar, fusiona SKUs duplicados en memoria
        /// y clasifica cada concepto como alta o actualización frente a SQL Server.
        /// </summary>
        /// <param name="rutaCsv">Ruta física del archivo CSV de entrada.</param>
        /// <param name="catalogoActualBd">Diccionario SKU -> Precio actual registrado en SQL Server.</param>
        /// <returns>Resultado completo de auditoría para vista previa y sincronización.</returns>
        public ResultadoAuditoriaCsv AuditarYSanitizarCsv(
            string rutaCsv,
            IReadOnlyDictionary<string, decimal> catalogoActualBd)
        {
            if (string.IsNullOrWhiteSpace(rutaCsv) || !File.Exists(rutaCsv))
                throw new FileNotFoundException("El archivo CSV especificado no existe.", rutaCsv);
            if (catalogoActualBd == null) throw new ArgumentNullException(nameof(catalogoActualBd));

            var enMemoria = new Dictionary<string, ItemCsvReconciliado>(StringComparer.OrdinalIgnoreCase);
            var ordenAparicion = new List<string>();
            var errores = new List<ErrorLineaCsv>();
            int duplicadosCsv = 0;

            using (var lector = new StreamReader(rutaCsv, Encoding.UTF8))
            {
                int numeroLinea = 0;
                string? linea;
                while ((linea = lector.ReadLine()) != null)
                {
                    numeroLinea++;
                    if (string.IsNullOrWhiteSpace(linea)) continue;

                    List<string> campos = ParsearLineaCsv(linea);

                    // Omitir encabezado si coincide con el nombre de columna esperado
                    if (numeroLinea == 1 && campos.Count > 0 &&
                        campos[0].Trim().Equals("CodigoSku", StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    if (campos.Count < 7)
                    {
                        errores.Add(new ErrorLineaCsv(numeroLinea, linea, $"Columnas incompletas ({campos.Count}/7 esperadas)."));
                        continue;
                    }

                    string sku = SanitizarTextoSku(campos[0]);
                    string tipoRaw = SanitizarTextoSimple(campos[1]);
                    string nombre = SanitizarTextoSimple(campos[2]);
                    string descripcion = SanitizarTextoSimple(campos[3]);
                    string precioTxt = SanitizarMontoNumerico(campos[4]);
                    string stockTxt = SanitizarTextoSimple(campos[5]);
                    string stockMinTxt = SanitizarTextoSimple(campos[6]);

                    if (string.IsNullOrWhiteSpace(sku) || sku.Length < 3)
                    {
                        errores.Add(new ErrorLineaCsv(numeroLinea, linea, "Código SKU inválido o demasiado corto."));
                        continue;
                    }

                    string tipoNormalizado;
                    if (tipoRaw.Equals("Servicio", StringComparison.OrdinalIgnoreCase))
                        tipoNormalizado = "Servicio";
                    else if (tipoRaw.Equals("Refaccion", StringComparison.OrdinalIgnoreCase) || tipoRaw.Equals("Refacción", StringComparison.OrdinalIgnoreCase))
                        tipoNormalizado = "Refaccion";
                    else
                    {
                        errores.Add(new ErrorLineaCsv(numeroLinea, linea, $"Tipo '{tipoRaw}' inválido (use 'Servicio' o 'Refaccion')."));
                        continue;
                    }

                    if (string.IsNullOrWhiteSpace(nombre))
                    {
                        errores.Add(new ErrorLineaCsv(numeroLinea, linea, "El nombre del servicio o refacción es obligatorio."));
                        continue;
                    }

                    if (!decimal.TryParse(precioTxt, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal precio) || precio <= 0m)
                    {
                        errores.Add(new ErrorLineaCsv(numeroLinea, linea, $"Precio unitario inválido ('{campos[4]}')."));
                        continue;
                    }

                    if (!int.TryParse(stockTxt, NumberStyles.Integer, CultureInfo.InvariantCulture, out int stock) || stock < 0)
                    {
                        errores.Add(new ErrorLineaCsv(numeroLinea, linea, $"Cantidad de stock inválida o negativa ('{campos[5]}')."));
                        continue;
                    }

                    if (!int.TryParse(stockMinTxt, NumberStyles.Integer, CultureInfo.InvariantCulture, out int stockMin) || stockMin < 0)
                    {
                        stockMin = 3;
                    }

                    bool existeEnBd = catalogoActualBd.TryGetValue(sku, out decimal precioBd);
                    AccionReconciliacionCsv accion = existeEnBd ? AccionReconciliacionCsv.ActualizarExistente : AccionReconciliacionCsv.InsertarNuevo;
                    decimal? precioAnterior = existeEnBd ? precioBd : null;

                    if (enMemoria.TryGetValue(sku, out ItemCsvReconciliado? previo))
                    {
                        // Reconciliación de SKU duplicado dentro del mismo CSV: se conserva el precio más reciente y se acumula stock
                        duplicadosCsv++;
                        enMemoria[sku] = previo with
                        {
                            Nombre = nombre,
                            Descripcion = descripcion,
                            PrecioNuevo = Math.Round(precio, 2),
                            Stock = tipoNormalizado == "Servicio" ? stock : previo.Stock + stock,
                            StockMinimo = stockMin,
                            FusionadoPorDuplicadoCsv = true
                        };
                    }
                    else
                    {
                        ordenAparicion.Add(sku);
                        enMemoria[sku] = new ItemCsvReconciliado(
                            sku,
                            tipoNormalizado,
                            nombre,
                            descripcion,
                            Math.Round(precio, 2),
                            precioAnterior,
                            stock,
                            stockMin,
                            accion,
                            false);
                    }
                }
            }

            var itemsValidos = new List<ItemCsvReconciliado>(ordenAparicion.Count);
            foreach (string sku in ordenAparicion)
            {
                itemsValidos.Add(enMemoria[sku]);
            }

            return new ResultadoAuditoriaCsv(itemsValidos, errores, duplicadosCsv);
        }

        /// <summary>
        /// Exporta las órdenes cerradas (Finalizadas) y un resumen de corte de caja a un archivo CSV estructurado.
        /// </summary>
        /// <param name="rutaDestino">Ruta del archivo CSV de salida.</param>
        /// <param name="ordenes">Colección de órdenes del tablero.</param>
        /// <param name="config">Configuración comercial y moneda vigente.</param>
        /// <returns>Cantidad de órdenes cerradas exportadas.</returns>
        public int ExportarOrdenesCerradasCsv(string rutaDestino, IEnumerable<OrdenServicio> ordenes, ConfiguracionNegocio config)
        {
            if (string.IsNullOrWhiteSpace(rutaDestino)) throw new ArgumentNullException(nameof(rutaDestino));
            if (ordenes == null) throw new ArgumentNullException(nameof(ordenes));
            if (config == null) throw new ArgumentNullException(nameof(config));

            int exportadas = 0;
            decimal acumuladoSub = 0m;
            decimal acumuladoIva = 0m;
            decimal acumuladoTotal = 0m;

            using (var escritor = new StreamWriter(rutaDestino, false, new UTF8Encoding(true)))
            {
                escritor.WriteLine("Folio,Cliente,Equipo,Tecnico,Modalidad,FechaInicio,FechaFin,SubtotalManoObra,SubtotalInsumos,AjustePolimorfico,Descuentos,Impuesto,Total,Moneda");

                foreach (OrdenServicio ord in ordenes)
                {
                    if (ord.Estatus != EstatusOrden.Finalizada) continue;

                    escritor.WriteLine(string.Join(",",
                        EscaparCsv(ord.Folio),
                        EscaparCsv(ord.NombreCliente),
                        EscaparCsv(ord.EquipoResumen),
                        EscaparCsv(ord.NombreTecnico),
                        EscaparCsv(ord.TipoServicio.ToString()),
                        ord.FechaHoraInicio.ToString("yyyy-MM-dd HH:mm"),
                        ord.FechaHoraFin.ToString("yyyy-MM-dd HH:mm"),
                        ord.SubtotalManoObra.ToString("F2", CultureInfo.InvariantCulture),
                        ord.SubtotalInsumos.ToString("F2", CultureInfo.InvariantCulture),
                        ord.AjustePolimorfico.ToString("F2", CultureInfo.InvariantCulture),
                        ord.DescuentoAplicado.ToString("F2", CultureInfo.InvariantCulture),
                        ord.Impuesto.ToString("F2", CultureInfo.InvariantCulture),
                        ord.Total.ToString("F2", CultureInfo.InvariantCulture),
                        EscaparCsv(config.Moneda)));

                    exportadas++;
                    acumuladoSub += (ord.SubtotalManoObra + ord.SubtotalInsumos + ord.AjustePolimorfico - ord.DescuentoAplicado);
                    acumuladoIva += ord.Impuesto;
                    acumuladoTotal += ord.Total;
                }

                escritor.WriteLine();
                escritor.WriteLine($"RESUMEN CORTE DE CAJA - {EscaparCsv(config.NombreComercial)},Ordenes Finalizadas: {exportadas},Base Neta: {acumuladoSub.ToString("F2", CultureInfo.InvariantCulture)},IVA Total: {acumuladoIva.ToString("F2", CultureInfo.InvariantCulture)},Total Ingresos: {acumuladoTotal.ToString("F2", CultureInfo.InvariantCulture)} {config.Moneda}");
            }

            return exportadas;
        }

        /// <summary>
        /// Autómata finito para dividir una línea CSV respetando campos entrecomillados y comillas escapadas.
        /// </summary>
        private static List<string> ParsearLineaCsv(string linea)
        {
            var resultado = new List<string>();
            var actual = new StringBuilder();
            bool dentroDeComillas = false;

            for (int i = 0; i < linea.Length; i++)
            {
                char c = linea[i];
                if (c == '"')
                {
                    if (dentroDeComillas && i + 1 < linea.Length && linea[i + 1] == '"')
                    {
                        actual.Append('"');
                        i++;
                    }
                    else
                    {
                        dentroDeComillas = !dentroDeComillas;
                    }
                }
                else if (c == ',' && !dentroDeComillas)
                {
                    resultado.Add(actual.ToString());
                    actual.Clear();
                }
                else
                {
                    actual.Append(c);
                }
            }

            resultado.Add(actual.ToString());
            return resultado;
        }

        private static string SanitizarTextoSimple(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto)) return string.Empty;
            var sb = new StringBuilder();
            bool espacioPrevio = false;
            foreach (char c in texto.Trim())
            {
                if (char.IsControl(c)) continue;
                if (char.IsWhiteSpace(c))
                {
                    if (!espacioPrevio)
                    {
                        sb.Append(' ');
                        espacioPrevio = true;
                    }
                }
                else
                {
                    sb.Append(c);
                    espacioPrevio = false;
                }
            }
            return sb.ToString().Trim();
        }

        private static string SanitizarTextoSku(string sku)
        {
            string limpio = SanitizarTextoSimple(sku).ToUpperInvariant();
            var sb = new StringBuilder();
            foreach (char c in limpio)
            {
                if (char.IsLetterOrDigit(c) || c == '-' || c == '_')
                    sb.Append(c);
            }
            return sb.ToString();
        }

        private static string SanitizarMontoNumerico(string monto)
        {
            if (string.IsNullOrWhiteSpace(monto)) return string.Empty;
            string sinSimbolos = monto.Replace("$", "").Replace("MXN", "").Replace("USD", "").Replace(",", "").Trim();
            return sinSimbolos;
        }

        private static string EscaparCsv(string valor)
        {
            string limpio = (valor ?? string.Empty).Replace("\"", "\"\"");
            return $"\"{limpio}\"";
        }
    }
}
