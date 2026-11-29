namespace Proyecto_Grupo4_BE.DTOs;

public class CentroSaludDto
{
    public class CrearCentroSalud
    {
        public string Nombre { get; set; } = string.Empty;
        
        public string Direccion { get; set; } = string.Empty;
        
        public string Municipio { get; set; } = string.Empty;
        
        public string Departamento { get; set; } = string.Empty;
        
        public string Telefono { get; set; } = string.Empty;
    }

    public class ActualizarCentroSalud
    {
        public string Nombre { get; set; } = string.Empty;
        
        public string Direccion { get; set; } = string.Empty;
        
        public string Municipio { get; set; } = string.Empty;
        
        public string Departamento { get; set; } = string.Empty;
        
        public string Telefono { get; set; } = string.Empty;

        public bool EstaActivo { get; set; }
    }

    public class CentroSaludRespuesta
    {
        public string Id { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;
        public string Municipio { get; set; } = string.Empty;
        public string Departamento { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public bool EstaActivo { get; set; }
    }
}