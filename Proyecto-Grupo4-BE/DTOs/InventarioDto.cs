using System.ComponentModel.DataAnnotations;

namespace Proyecto_Grupo4_BE.DTOs;

public class InventarioDto
{
    public class EntradaStock
    {
        [Required(ErrorMessage = "El medicamento es obligatorio")]
        public string IdMedicamento { get; set; } = string.Empty;

        [Required(ErrorMessage = "El lote es obligatorio")]
        public string Lote { get; set; } = string.Empty;

        public DateTime FechaVencimiento { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor a 0")]
        public int Cantidad { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "El nivel minimo no puede ser negativo")]
        public int NivelMinimo { get; set; }
    }

    public class ActualizarStock
    {
        [Range(0, int.MaxValue, ErrorMessage = "El stock no puede ser negativo")]
        public int NuevoStock { get; set; }
    }
}