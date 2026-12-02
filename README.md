# TechCore TI — Sistema Integral de Gestión para Centro de Soporte Técnico en TI

Aplicación de escritorio empresarial desarrollada en **C# (.NET 8 Windows Forms)** con persistencia transaccional en **Microsoft SQL Server**, diseñada bajo una arquitectura estricta en **4 capas** (Dominio, Acceso a Datos, Servicios y Presentación), internacionalización dinámica en tiempo real (**Español / Inglés**), auditoría/conciliación **CSV -> SQL Server** y suite automatizada de **18 pruebas (unitarias e integración)** con MSTest.

## Integrantes del Equipo
- **Gael Zair Limón Rodríguez** — Capa de Dominio, Motor Polimórfico, Configuración JSON, Multi-idioma e Instalador
- **Sebastián Vázquez Hernández** — Base de Datos SQL Server (`SoporteTIDB`), Repositorios ADO.NET y Algoritmo de No-Solapamiento
- **Ervin Axel Rocha Mireles** — Auditor/Reconciliador CSV, Interfaz WinForms, Pruebas Automatizadas MSTest y Documentación

## Estructura de la Solución (`SistemaSoporteTI.sln`)
- `SistemaSoporteTI/` — Aplicación principal WinForms dividida en `Dominio/`, `Datos/`, `Servicios/`, `Presentacion/` y `Recursos/`.
- `SistemaSoporteTI.Tests/` — 10 pruebas unitarias y 8 pruebas de integración reales sobre SQL Server LocalDB con MSTest (`18/18` aprobadas).
- `InstaladorSoporteTI/` — Asistente gráfico de instalación (`Instalador_TechCoreTI_Setup.exe`) con despliegue automático de la base de datos SQL Server.
- `BaseDeDatos/` — Script `SoporteTIDB.sql` y respaldo completo `SoporteTIDB.bak`.
- `Entregables/` — Documentos técnicos, manuales, evidencia de pruebas, guion de video y paquetes `.zip`.

## Requisitos Rápidos de Ejecución
1. Abrir `SistemaSoporteTI.sln` en Visual Studio 2022+ o ejecutar `dotnet test` / `dotnet build`.
2. Asegurar instancia SQL Server LocalDB (`(localdb)\MSSQLLocalDB`) o ajustar `CadenaConexionSql` en `appsettings.json`.
3. Al iniciar `SistemaSoporteTI.exe`, el sistema verifica automáticamente si existe `SoporteTIDB` y ejecuta `Datos\Scripts\SoporteTIDB.sql` en caso necesario.

## Repositorio Oficial en GitHub
* https://github.com/GZLR121/ProyectoFinal_CSharp_SoporteTI
