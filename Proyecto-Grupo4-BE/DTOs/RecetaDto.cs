using System.ComponentModel.DataAnnotations;

namespace Proyecto_Grupo4_BE.DTOs;

public class RecetaDto
{
    public class CrearReceta
    {
        [Required(ErrorMessage = "La cita es obligatoria")]
        public string IdCita { get; set; } = string.Empty;

        [Required(ErrorMessage = "El paciente es obligatorio")]
        public string IdPaciente { get; set; } = string.Empty;

        [Required(ErrorMessage = "El medicamento es obligatorio")]
        public string IdMedicamento { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor a 0")]
        public int Cantidad { get; set; }
    }

    public class NuevaEntrega
    {
        [Required(ErrorMessage = "El inventario es obligatorio")]
        public string IdInventario { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor a 0")]
        public int Cantidad { get; set; }
    }
}