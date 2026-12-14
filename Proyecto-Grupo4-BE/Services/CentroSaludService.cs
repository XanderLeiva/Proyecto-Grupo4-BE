using Google.Cloud.Firestore;
using Proyecto_Grupo4_BE.DTOs;
using Proyecto_Grupo4_BE.Models;

namespace Proyecto_Grupo4_BE.Services;

public class CentroSaludService
{
    private readonly CollectionReference _centros;
    private readonly CollectionReference _servicios;
    private readonly CollectionReference _personalAsignado;
    private readonly CollectionReference _usuarios;

    public CentroSaludService(FirebaseService firebaseService)
    {
        _centros = firebaseService.GetCollection("CentrosSalud");
        _servicios = firebaseService.GetCollection("ServiciosMSalud");
        _personalAsignado = firebaseService.GetCollection("PersonalCentroSalud");
        _usuarios = firebaseService.GetCollection("user");
    }

    // Registrar centro
    public async Task<string> CrearCentroSalud(CentroSaludDto.CrearCentroSalud datos)
    {
        var documento = _centros.Document();
        var ahora = DateTime.UtcNow;

        var datosCentro = new Dictionary<string, object>
        {
            { "Id", documento.Id },
            { "Nombre", datos.Nombre },
            { "Direccion", datos.Direccion },
            { "Municipio", datos.Municipio },
            { "Departamento", datos.Departamento },
            { "Telefono", datos.Telefono },
            { "EstaActivo", true },
            { "CreatedAt", Timestamp.FromDateTime(ahora) }
        };

        await documento.SetAsync(datosCentro);

        return documento.Id;
    }

    // Consultar todos los centros
    public async Task<List<CentroSaludDto.CentroSaludRespuesta>> ObtenerCentrosSalud()
    {
        var resultado = await _centros.GetSnapshotAsync();
        var centros = new List<CentroSaludDto.CentroSaludRespuesta>();

        foreach (var documento in resultado.Documents)
        {
            var centro = MapearCentro(documento);
            centros.Add(new CentroSaludDto.CentroSaludRespuesta
            {
                Id = centro.Id,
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

        var centro = MapearCentro(resultado);

        return new CentroSaludDto.CentroSaludRespuesta
        {
            Id = centro.Id,
            Nombre = centro.Nombre,
            Direccion = centro.Direccion,
            Municipio = centro.Municipio,
            Departamento = centro.Departamento,
            Telefono = centro.Telefono,
            EstaActivo = centro.EstaActivo
        };
    }

    // Actualizar centro conservando CreatedAt
    public async Task<bool> ActualizarCentroSalud(
        string id,
        CentroSaludDto.ActualizarCentroSalud datos)
    {
        var documento = _centros.Document(id);
        var resultado = await documento.GetSnapshotAsync();

        if (!resultado.Exists)
            return false;

        var dictActual = resultado.ToDictionary();
        object createdAtValor = dictActual.TryGetValue("CreatedAt", out var existente) && existente != null
            ? existente
            : Timestamp.FromDateTime(DateTime.UtcNow);

        var datosActualizados = new Dictionary<string, object>
        {
            { "Id", id },
            { "Nombre", datos.Nombre },
            { "Direccion", datos.Direccion },
            { "Municipio", datos.Municipio },
            { "Departamento", datos.Departamento },
            { "Telefono", datos.Telefono },
            { "EstaActivo", datos.EstaActivo },
            { "CreatedAt", createdAtValor }
        };

        await documento.SetAsync(datosActualizados);

        return true;
    }

    // Desactivar centro
    public async Task<bool> DesactivarCentroSalud(string id)
    {
        var documento = _centros.Document(id);
        var resultado = await documento.GetSnapshotAsync();

        if (!resultado.Exists)
            return false;

        await documento.UpdateAsync("EstaActivo", false);

        return true;
    }

    // Reactivar centro
    public async Task<bool> ReactivarCentroSalud(string id)
    {
        var documento = _centros.Document(id);
        var resultado = await documento.GetSnapshotAsync();

        if (!resultado.Exists)
            return false;

        await documento.UpdateAsync("EstaActivo", true);

        return true;
    }

    // Eliminar centro
    public async Task<bool> EliminarCentroSalud(string id)
    {
        var documento = _centros.Document(id);
        var resultado = await documento.GetSnapshotAsync();

        if (!resultado.Exists)
            return false;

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

    // SERVICIOS MEDICOS (Colección: ServiciosMSalud)

    public async Task<string> CrearServicioSalud(ServiciosMSalud datos)
    {
        var centro = await _centros
            .Document(datos.CentroSaludId)
            .GetSnapshotAsync();

        if (!centro.Exists)
            throw new ArgumentException("El centro de salud no existe.");

        var documento = _servicios.Document();

        var datosServicio = new Dictionary<string, object>
        {
            { "Id", documento.Id },
            { "CentroSaludId", datos.CentroSaludId },
            { "Nombre", datos.Nombre },
            { "Descripcion", datos.Descripcion },
            { "EstaActivo", true }
        };

        await documento.SetAsync(datosServicio);

        return documento.Id;
    }

    public async Task<List<ServiciosMSaludDto>> ObtenerServiciosSalud()
    {
        var resultado = await _servicios.GetSnapshotAsync();
        var servicios = new List<ServiciosMSaludDto>();

        foreach (var documento in resultado.Documents)
        {
            var servicio = MapearServicio(documento);
            servicios.Add(new ServiciosMSaludDto
            {
                Id = servicio.Id,
                CentroSaludId = servicio.CentroSaludId,
                Nombre = servicio.Nombre,
                Descripcion = servicio.Descripcion,
                EstaActivo = servicio.EstaActivo
            });
        }

        return servicios;
    }

    public async Task<List<ServiciosMSaludDto>> ObtenerServiciosPorCentro(string centroSaludId)
    {
        var resultado = await _servicios
            .WhereEqualTo("CentroSaludId", centroSaludId)
            .GetSnapshotAsync();

        var servicios = new List<ServiciosMSaludDto>();

        foreach (var documento in resultado.Documents)
        {
            var servicio = MapearServicio(documento);
            servicios.Add(new ServiciosMSaludDto
            {
                Id = servicio.Id,
                CentroSaludId = servicio.CentroSaludId,
                Nombre = servicio.Nombre,
                Descripcion = servicio.Descripcion,
                EstaActivo = servicio.EstaActivo
            });
        }

        return servicios;
    }

    public async Task<bool> ActualizarServicioSalud(string id, ServiciosMSaludDto datos)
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

        var datosServicio = new Dictionary<string, object>
        {
            { "Id", id },
            { "CentroSaludId", datos.CentroSaludId },
            { "Nombre", datos.Nombre },
            { "Descripcion", datos.Descripcion },
            { "EstaActivo", datos.EstaActivo }
        };

        await documento.SetAsync(datosServicio);

        return true;
    }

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

    public async Task<string> AsignarPersonalACentro(AsignarPersonalCentroDto datos)
    {
        var centro = await _centros
            .Document(datos.CentroSaludId)
            .GetSnapshotAsync();

        if (!centro.Exists)
            throw new ArgumentException("El centro de salud no existe.");

        var usuarioRef = _usuarios.Document(datos.PersonalSaludId);
        var usuario = await usuarioRef.GetSnapshotAsync();

        if (!usuario.Exists)
            throw new ArgumentException("El usuario no existe.");

        var documento = _personalAsignado.Document();

        var datosAsignacion = new Dictionary<string, object>
        {
            { "Id", documento.Id },
            { "CentroSaludId", datos.CentroSaludId },
            { "PersonalSaludId", datos.PersonalSaludId },
            { "RolEnCentro", datos.RolEnCentro },
            { "EstaActivo", datos.EstaActivo }
        };

        await documento.SetAsync(datosAsignacion);

        // el token del usuario toma el centro de este campo (claim "idCentro")
        if (datos.EstaActivo)
            await usuarioRef.UpdateAsync("IdCentro", datos.CentroSaludId);

        return documento.Id;
    }

    public async Task<List<AsignacionPersonalSalud>> ObtenerPersonalPorCentro(string centroSaludId)
    {
        var resultado = await _personalAsignado
            .WhereEqualTo("CentroSaludId", centroSaludId)
            .WhereEqualTo("EstaActivo", true)
            .GetSnapshotAsync();

        return resultado.Documents
            .Select(MapearAsignacion)
            .ToList();
    }

    public async Task<bool> RemoverPersonalDeCentro(string asignacionId)
    {
        var documento = _personalAsignado.Document(asignacionId);
        var resultado = await documento.GetSnapshotAsync();

        if (!resultado.Exists)
            return false;

        await documento.UpdateAsync("EstaActivo", false);

        // si el usuario seguia ligado a este centro, se limpia su IdCentro
        var d = resultado.ToDictionary();
        var personalId = d.TryGetValue("PersonalSaludId", out var p) ? Convert.ToString(p) ?? string.Empty : string.Empty;
        var centroId = d.TryGetValue("CentroSaludId", out var c) ? Convert.ToString(c) ?? string.Empty : string.Empty;

        if (personalId != string.Empty)
        {
            var usuarioRef = _usuarios.Document(personalId);
            var usuario = await usuarioRef.GetSnapshotAsync();

            if (usuario.Exists && usuario.TryGetValue<string>("IdCentro", out var actual) && actual == centroId)
                await usuarioRef.UpdateAsync("IdCentro", string.Empty);
        }

        return true;
    }

    // HELPERS DE MAPEO

    private static CentroSalud MapearCentro(DocumentSnapshot doc)
    {
        var d = doc.ToDictionary();
        DateTime createdAt = DateTime.UtcNow;

        if (d.TryGetValue("CreatedAt", out var rawCreated))
        {
            if (rawCreated is Timestamp ts)
                createdAt = ts.ToDateTime();
            else if (rawCreated is DateTime dt)
                createdAt = dt;
        }

        return new CentroSalud
        {
            Id = d.TryGetValue("Id", out var idVal) && idVal != null ? Convert.ToString(idVal) ?? doc.Id : doc.Id,
            Nombre = d.TryGetValue("Nombre", out var nom) ? Convert.ToString(nom) ?? string.Empty : string.Empty,
            Direccion = d.TryGetValue("Direccion", out var dir) ? Convert.ToString(dir) ?? string.Empty : string.Empty,
            Municipio = d.TryGetValue("Municipio", out var mun) ? Convert.ToString(mun) ?? string.Empty : string.Empty,
            Departamento = d.TryGetValue("Departamento", out var dep) ? Convert.ToString(dep) ?? string.Empty : string.Empty,
            Telefono = d.TryGetValue("Telefono", out var tel) ? Convert.ToString(tel) ?? string.Empty : string.Empty,
            EstaActivo = d.TryGetValue("EstaActivo", out var act) && act != null && Convert.ToBoolean(act),
            CreatedAt = createdAt
        };
    }

    private static ServiciosMSalud MapearServicio(DocumentSnapshot doc)
    {
        var d = doc.ToDictionary();

        return new ServiciosMSalud
        {
            Id = d.TryGetValue("Id", out var idVal) && idVal != null ? Convert.ToString(idVal) ?? doc.Id : doc.Id,
            CentroSaludId = d.TryGetValue("CentroSaludId", out var cId) ? Convert.ToString(cId) ?? string.Empty : string.Empty,
            Nombre = d.TryGetValue("Nombre", out var nom) ? Convert.ToString(nom) ?? string.Empty : string.Empty,
            Descripcion = d.TryGetValue("Descripcion", out var desc) ? Convert.ToString(desc) ?? string.Empty : string.Empty,
            EstaActivo = d.TryGetValue("EstaActivo", out var act) && act != null && Convert.ToBoolean(act)
        };
    }

    private static AsignacionPersonalSalud MapearAsignacion(DocumentSnapshot doc)
    {
        var d = doc.ToDictionary();

        return new AsignacionPersonalSalud
        {
            Id = d.TryGetValue("Id", out var idVal) && idVal != null ? Convert.ToString(idVal) ?? doc.Id : doc.Id,
            CentroSaludId = d.TryGetValue("CentroSaludId", out var cId) ? Convert.ToString(cId) ?? string.Empty : string.Empty,
            PersonalSaludId = d.TryGetValue("PersonalSaludId", out var pId) ? Convert.ToString(pId) ?? string.Empty : string.Empty,
            RolEnCentro = d.TryGetValue("RolEnCentro", out var rol) ? Convert.ToString(rol) ?? string.Empty : string.Empty,
            EstaActivo = d.TryGetValue("EstaActivo", out var act) && act != null && Convert.ToBoolean(act)
        };
    }
}
