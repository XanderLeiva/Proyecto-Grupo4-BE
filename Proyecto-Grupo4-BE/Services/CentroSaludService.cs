using Google.Cloud.Firestore;
using Proyecto_Grupo4_BE.DTOs;
using Proyecto_Grupo4_BE.Models;

namespace Proyecto_Grupo4_BE.Services;

public class CentroSaludService
{
    private readonly CollectionReference _centros;
    private readonly CollectionReference _servicios;
    private readonly CollectionReference _personalAsignado;

    public CentroSaludService(FirebaseService firebaseService)
    {
        _centros = firebaseService.GetCollection("CentrosSalud");
        _servicios = firebaseService.GetCollection("ServiciosSalud");
        _personalAsignado = firebaseService.GetCollection("PersonalCentroSalud");
    }

    // Registrar
    public async Task<string> CrearCentroSalud(CentroSaludDto.CrearCentroSalud datos)
    {
        var documento = _centros.Document();

        var centro = new CentroSalud
        {
            Id = documento.Id,
            Nombre = datos.Nombre,
            Direccion = datos.Direccion,
            Municipio = datos.Municipio,
            Departamento = datos.Departamento,
            Telefono = datos.Telefono,
            EstaActivo = true,
            CreatedAt = DateTime.UtcNow
        };

        await documento.SetAsync(centro);

        return documento.Id;
    }

    // Consultar todos los centros
    public async Task<List<CentroSaludDto.CentroSaludRespuesta>> ObtenerCentrosSalud()
    {
        var resultado = await _centros.GetSnapshotAsync();

        var centros = new List<CentroSaludDto.CentroSaludRespuesta>();

        foreach (var documento in resultado.Documents)
        {
            var centro = documento.ConvertTo<CentroSalud>();

            centros.Add(new CentroSaludDto.CentroSaludRespuesta
            {
                Id = documento.Id,
                Nombre = centro.Nombre,
                Direccion = centro.Direccion,
                Municipio = centro.Municipio,
                Departamento = centro.Departamento,
                Telefono = centro.Telefono,
                EstaActivo = centro.EstaActivo
            });
        }

        return centros;
    }

    // Consultar un centro por su Id
    public async Task<CentroSaludDto.CentroSaludRespuesta?> ObtenerCentroSaludPorId(string id)
    {
        var documento = _centros.Document(id);
        var resultado = await documento.GetSnapshotAsync();

        if (!resultado.Exists)
            return null;

        var centro = resultado.ConvertTo<CentroSalud>();

        return new CentroSaludDto.CentroSaludRespuesta
        {
            Id = resultado.Id,
            Nombre = centro.Nombre,
            Direccion = centro.Direccion,
            Municipio = centro.Municipio,
            Departamento = centro.Departamento,
            Telefono = centro.Telefono,
            EstaActivo = centro.EstaActivo
        };
    }

    // Actualizar
    public async Task<bool> ActualizarCentroSalud(
        string id,
        CentroSaludDto.ActualizarCentroSalud datos)
    {
        var documento = _centros.Document(id);
        var resultado = await documento.GetSnapshotAsync();

        if (!resultado.Exists)
            return false;

        var centroExistente = resultado.ConvertTo<CentroSalud>();

        var centro = new CentroSalud
        {
            Id = id,
            Nombre = datos.Nombre,
            Direccion = datos.Direccion,
            Municipio = datos.Municipio,
            Departamento = datos.Departamento,
            Telefono = datos.Telefono,
            EstaActivo = datos.EstaActivo,
            CreatedAt = centroExistente?.CreatedAt ?? DateTime.UtcNow
        };

        await documento.SetAsync(centro);

        return true;
    }

    // Desactivar
    public async Task<bool> DesactivarCentroSalud(string id)
    {
        var documento = _centros.Document(id);
        var resultado = await documento.GetSnapshotAsync();

        if (!resultado.Exists)
            return false;

        await documento.UpdateAsync("EstaActivo", false);

        return true;
    }

    // Reactivar
    public async Task<bool> ReactivarCentroSalud(string id)
    {
        var documento = _centros.Document(id);
        var resultado = await documento.GetSnapshotAsync();

        if (!resultado.Exists)
            return false;

        await documento.UpdateAsync("EstaActivo", true);

        return true;
    }

    // Eliminar
    public async Task<bool> EliminarCentroSalud(string id)
    {
        var documento = _centros.Document(id);
        var resultado = await documento.GetSnapshotAsync();

        if (!resultado.Exists)
            return false;

        // Verificar si el centro tiene servicios asociados
        var serviciosAsociados = await _servicios
            .WhereEqualTo("CentroSaludId", id)
            .GetSnapshotAsync();

        if (serviciosAsociados.Count > 0)
            throw new InvalidOperationException(
                "No se puede eliminar el centro porque tiene servicios asociados."
            );

        await documento.DeleteAsync();

        return true;
    }

    // SERVICIOS MEDICOS

    // Registrar
    public async Task<string> CrearServicioSalud(ServiciosMSalud datos)
    {
        var centro = await _centros
            .Document(datos.CentroSaludId)
            .GetSnapshotAsync();

        if (!centro.Exists)
            throw new ArgumentException("El centro de salud no existe.");

        var documento = _servicios.Document();

        var servicio = new ServiciosMSalud
        {
            Id = documento.Id,
            CentroSaludId = datos.CentroSaludId,
            Nombre = datos.Nombre,
            Descripcion = datos.Descripcion,
            EstaActivo = true
        };

        await documento.SetAsync(servicio);

        return documento.Id;
    }

    // Consultar todos los servicios médicos
    public async Task<List<ServiciosMSaludDto>> ObtenerServiciosSalud()
    {
        var resultado = await _servicios.GetSnapshotAsync();

        var servicios = new List<ServiciosMSaludDto>();

        foreach (var documento in resultado.Documents)
        {
            var servicio = documento.ConvertTo<ServiciosMSalud>();

            servicios.Add(new ServiciosMSaludDto
            {
                Id = documento.Id,
                CentroSaludId = servicio.CentroSaludId,
                Nombre = servicio.Nombre,
                Descripcion = servicio.Descripcion,
                EstaActivo = servicio.EstaActivo
            });
        }

        return servicios;
    }

    // Consultar servicios de un centro específico
    public async Task<List<ServiciosMSaludDto>> ObtenerServiciosPorCentro(
        string centroSaludId)
    {
        var resultado = await _servicios
            .WhereEqualTo("CentroSaludId", centroSaludId)
            .GetSnapshotAsync();

        var servicios = new List<ServiciosMSaludDto>();

        foreach (var documento in resultado.Documents)
        {
            var servicio = documento.ConvertTo<ServiciosMSalud>();

            servicios.Add(new ServiciosMSaludDto
            {
                Id = documento.Id,
                CentroSaludId = servicio.CentroSaludId,
                Nombre = servicio.Nombre,
                Descripcion = servicio.Descripcion,
                EstaActivo = servicio.EstaActivo
            });
        }

        return servicios;
    }

    // Actualizar
    public async Task<bool> ActualizarServicioSalud(
        string id,
        ServiciosMSaludDto datos)
    {
        var documento = _servicios.Document(id);
        var resultado = await documento.GetSnapshotAsync();

        if (!resultado.Exists)
            return false;

        var centro = await _centros
            .Document(datos.CentroSaludId)
            .GetSnapshotAsync();

        if (!centro.Exists)
            throw new ArgumentException("El centro de salud no existe.");

        var servicio = new ServiciosMSalud
        {
            Id = id,
            CentroSaludId = datos.CentroSaludId,
            Nombre = datos.Nombre,
            Descripcion = datos.Descripcion,
            EstaActivo = datos.EstaActivo
        };

        await documento.SetAsync(servicio);

        return true;
    }

    // Eliminar
    public async Task<bool> EliminarServicioSalud(string id)
    {
        var documento = _servicios.Document(id);
        var resultado = await documento.GetSnapshotAsync();

        if (!resultado.Exists)
            return false;

        await documento.DeleteAsync();

        return true;
    }

    // PERSONAL DE SALUD ASOCIADO A CENTROS

    // Asignar personal a un centro
    public async Task<string> AsignarPersonalACentro(AsignarPersonalCentroDto datos)
    {
        var centro = await _centros
            .Document(datos.CentroSaludId)
            .GetSnapshotAsync();

        if (!centro.Exists)
            throw new ArgumentException("El centro de salud no existe.");

        var documento = _personalAsignado.Document();

        var asignacion = new AsignacionPersonalSalud
        {
            Id = documento.Id,
            CentroSaludId = datos.CentroSaludId,
            PersonalSaludId = datos.PersonalSaludId,
            RolEnCentro = datos.RolEnCentro,
            EstaActivo = datos.EstaActivo
        };

        await documento.SetAsync(asignacion);

        return documento.Id;
    }

    // Consultar personal activo asignado a un centro
    public async Task<List<AsignacionPersonalSalud>> ObtenerPersonalPorCentro(string centroSaludId)
    {
        var resultado = await _personalAsignado
            .WhereEqualTo("CentroSaludId", centroSaludId)
            .WhereEqualTo("EstaActivo", true)
            .GetSnapshotAsync();

        return resultado.Documents
            .Select(d => d.ConvertTo<AsignacionPersonalSalud>())
            .ToList();
    }

    // Desvincular/desactivar asignación de personal
    public async Task<bool> RemoverPersonalDeCentro(string asignacionId)
    {
        var documento = _personalAsignado.Document(asignacionId);
        var resultado = await documento.GetSnapshotAsync();

        if (!resultado.Exists)
            return false;

        await documento.UpdateAsync("EstaActivo", false);

        return true;
    }
}
