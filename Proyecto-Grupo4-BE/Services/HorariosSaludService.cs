using Google.Cloud.Firestore;
using Proyecto_Grupo4_BE.DTOs;

namespace Proyecto_Grupo4_BE.Services;

public class HorariosSaludService
{
    private readonly CollectionReference _horarios;
    private readonly CollectionReference _centros;
    private readonly CollectionReference _servicios;

    private static readonly string[] DiasValidos =
    {
        "lunes", "martes", "miércoles", "jueves", "viernes", "sábado", "domingo"
    };

    public HorariosSaludService(FirebaseService firebaseService)
    {
        _horarios = firebaseService.GetCollection("HorariosSalud");
        _centros = firebaseService.GetCollection("CentrosSalud");
        _servicios = firebaseService.GetCollection("ServiciosMSalud");
    }

    private static string NormalizarDiaSemana(string diaSemana)
    {
        var dia = (diaSemana ?? string.Empty).Trim().ToLower();
        if (!DiasValidos.Contains(dia))
            throw new ArgumentException("El día debe ser: lunes, martes, miércoles, jueves, viernes, sábado o domingo.");

        return dia;
    }

    // Validar formato y orden de las horas
    private void ValidarHoras(string horaInicio, string horaFin)
    {
        if (!TimeOnly.TryParseExact(
                horaInicio, "HH:mm",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None,
                out var inicio))
        {
            throw new ArgumentException("La hora de inicio debe tener el formato HH:mm.");
        }

        if (!TimeOnly.TryParseExact(
                horaFin, "HH:mm",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None,
                out var fin))
        {
            throw new ArgumentException("La hora de finalización debe tener el formato HH:mm.");
        }

        if (fin <= inicio)
        {
            throw new ArgumentException("La hora de finalización debe ser posterior a la hora de inicio.");
        }
    }

    private async Task ValidarCentroYServicio(string centroSaludId, string servicioSaludId)
    {
        var centroDoc = await _centros.Document(centroSaludId).GetSnapshotAsync();

        if (!centroDoc.Exists)
            throw new InvalidOperationException("El centro de salud no existe.");

        var centroDatos = centroDoc.ToDictionary();
        var centroActivo = centroDatos.TryGetValue("EstaActivo", out var cActivo) && Convert.ToBoolean(cActivo);

        if (!centroActivo)
            throw new InvalidOperationException("El centro de salud está inactivo.");

        var servicioDoc = await _servicios.Document(servicioSaludId).GetSnapshotAsync();

        if (!servicioDoc.Exists)
            throw new InvalidOperationException("El servicio de salud no existe.");

        var servicioDatos = servicioDoc.ToDictionary();

        if (Convert.ToString(servicioDatos["CentroSaludId"]) != centroSaludId)
            throw new InvalidOperationException("El servicio no pertenece al centro de salud seleccionado.");

        var servicioActivo = servicioDatos.TryGetValue("EstaActivo", out var sActivo) && Convert.ToBoolean(sActivo);

        if (!servicioActivo)
            throw new InvalidOperationException("El servicio de salud está inactivo.");
    }

    // Crear horario
    public async Task<string> CrearHorario(HorariosSaludDto datos)
    {
        var dia = NormalizarDiaSemana(datos.DiaSemana);
        ValidarHoras(datos.HoraInicio, datos.HoraFin);

        if (datos.CapacidadDiaria < 1 || datos.CapacidadDiaria > 500)
            throw new ArgumentException("La capacidad diaria debe estar entre 1 y 500.");

        await ValidarCentroYServicio(datos.CentroSaludId, datos.ServicioSaludId);

        var documento = _horarios.Document();

        var horario = new Dictionary<string, object>
        {
            { "Id", documento.Id },
            { "CentroSaludId", datos.CentroSaludId },
            { "ServiciosMSaludId", datos.ServicioSaludId },
            { "DiaSemana", dia },
            { "HoraInicio", datos.HoraInicio },
            { "HoraFin", datos.HoraFin },
            { "CapDiaria", datos.CapacidadDiaria },
            { "EstaActivo", true }
        };

        await documento.SetAsync(horario);

        return documento.Id;
    }

    // Obtener todos los horarios
    public async Task<List<HorariosSaludDto>> ObtenerHorarios()
    {
        var resultado = await _horarios.GetSnapshotAsync();

        return resultado.Documents
            .Select(documento => ConvertirADTO(documento))
            .ToList();
    }

    // Obtener horarios por centro de salud
    public async Task<List<HorariosSaludDto>> ObtenerHorariosPorCentro(string centroSaludId)
    {
        var resultado = await _horarios
            .WhereEqualTo("CentroSaludId", centroSaludId)
            .GetSnapshotAsync();

        return resultado.Documents
            .Select(documento => ConvertirADTO(documento))
            .ToList();
    }

    // Obtener horarios por servicio
    public async Task<List<HorariosSaludDto>> ObtenerHorariosPorServicio(string servicioSaludId)
    {
        var resultado = await _horarios
            .WhereEqualTo("ServiciosMSaludId", servicioSaludId)
            .GetSnapshotAsync();

        return resultado.Documents
            .Select(documento => ConvertirADTO(documento))
            .ToList();
    }

    // Actualizar horario
    public async Task<bool> ActualizarHorario(string id, HorariosSaludDto datos)
    {
        var documento = _horarios.Document(id);
        var resultado = await documento.GetSnapshotAsync();

        if (!resultado.Exists)
            return false;

        var dia = NormalizarDiaSemana(datos.DiaSemana);
        ValidarHoras(datos.HoraInicio, datos.HoraFin);

        if (datos.CapacidadDiaria < 1 || datos.CapacidadDiaria > 500)
            throw new ArgumentException("La capacidad diaria debe estar entre 1 y 500.");

        await ValidarCentroYServicio(datos.CentroSaludId, datos.ServicioSaludId);

        var horario = new Dictionary<string, object>
        {
            { "Id", id },
            { "CentroSaludId", datos.CentroSaludId },
            { "ServiciosMSaludId", datos.ServicioSaludId },
            { "DiaSemana", dia },
            { "HoraInicio", datos.HoraInicio },
            { "HoraFin", datos.HoraFin },
            { "CapDiaria", datos.CapacidadDiaria },
            { "EstaActivo", datos.EstaActivo }
        };

        await documento.SetAsync(horario);

        return true;
    }

    // Eliminar horario
    public async Task<bool> EliminarHorario(string id)
    {
        var documento = _horarios.Document(id);
        var resultado = await documento.GetSnapshotAsync();

        if (!resultado.Exists)
            return false;

        await documento.DeleteAsync();

        return true;
    }

    // Convertir documento de Firebase a DTO
    private HorariosSaludDto ConvertirADTO(DocumentSnapshot documento)
    {
        var datos = documento.ToDictionary();

        return new HorariosSaludDto
        {
            Id = documento.Id,
            CentroSaludId = Convert.ToString(datos["CentroSaludId"]) ?? string.Empty,
            ServicioSaludId = Convert.ToString(datos["ServiciosMSaludId"]) ?? string.Empty,
            DiaSemana = Convert.ToString(datos["DiaSemana"]) ?? string.Empty,
            HoraInicio = Convert.ToString(datos["HoraInicio"]) ?? string.Empty,
            HoraFin = Convert.ToString(datos["HoraFin"]) ?? string.Empty,
            CapacidadDiaria = Convert.ToInt32(datos["CapDiaria"]),
            EstaActivo = Convert.ToBoolean(datos["EstaActivo"])
        };
    }
}