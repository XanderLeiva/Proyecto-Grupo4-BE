using System.ComponentModel.DataAnnotations;

namespace Proyecto_Grupo4_BE.DTOs;

public class MedicamentoDto
{
    public class CrearMedicamento
    {
        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string Nombre { get; set; } = string.Empty;

        [Range(0.01, double.MaxValue, ErrorMessage = "La dosis debe ser mayor a 0")]
        public double Dosis { get; set; }

        public string Descripcion { get; set; } = string.Empty;
    }
}