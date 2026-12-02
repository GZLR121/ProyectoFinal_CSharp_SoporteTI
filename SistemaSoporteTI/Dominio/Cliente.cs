// Autores: Gael Zair Limón Rodríguez, Sebastián Vázquez Hernández y Ervin Axel Rocha Mireles
using System;

namespace SistemaSoporteTI.Dominio
{
    /// <summary>
    /// Representa a un cliente registrado en el centro de soporte técnico en TI.
    /// </summary>
    public class Cliente
    {
        private int _idCliente;
        private string _nombreCompleto = string.Empty;
        private string _rfc = string.Empty;
        private string _telefono = string.Empty;
        private string _correo = string.Empty;
        private NivelMembresiaCliente _nivelMembresia;
        private DateTime _fechaRegistro = DateTime.Now;
        private bool _activo = true;

        /// <summary>Identificador único autoincremental en SQL Server.</summary>
        public int IdCliente { get => _idCliente; set => _idCliente = value; }

        /// <summary>Nombre completo o razón social del cliente.</summary>
        public string NombreCompleto { get => _nombreCompleto; set => _nombreCompleto = value ?? string.Empty; }

        /// <summary>Registro Federal de Contribuyentes único.</summary>
        public string Rfc { get => _rfc; set => _rfc = (value ?? string.Empty).Trim().ToUpperInvariant(); }

        /// <summary>Teléfono de contacto principal.</summary>
        public string Telefono { get => _telefono; set => _telefono = value ?? string.Empty; }

        /// <summary>Correo electrónico para notificaciones y envío de presupuestos.</summary>
        public string Correo { get => _correo; set => _correo = value ?? string.Empty; }

        /// <summary>Nivel de membresía que determina beneficios en mano de obra.</summary>
        public NivelMembresiaCliente NivelMembresia { get => _nivelMembresia; set => _nivelMembresia = value; }

        /// <summary>Fecha y hora de alta en el sistema.</summary>
        public DateTime FechaRegistro { get => _fechaRegistro; set => _fechaRegistro = value; }

        /// <summary>Indica si el cliente está activo (baja lógica cuando es false).</summary>
        public bool Activo { get => _activo; set => _activo = value; }

        /// <summary>Devuelve una representación legible para listas desplegables.</summary>
        /// <returns>Nombre completo y membresía del cliente.</returns>
        public override string ToString() => $"{_nombreCompleto} [{_nivelMembresia}]";
    }
}
