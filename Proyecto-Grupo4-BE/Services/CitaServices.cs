using Google.Cloud.Firestore;
using Proyecto_Grupo4_BE.DTOs;
using Proyecto_Grupo4_BE.Models;
using Proyecto_Grupo4_BE.Services;
<<<<<<< HEAD
=======
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Grpc.Core;



namespace Proyecto_Grupo4_BE.Services;


public class CitaServices
{
    private readonly FirebaseService _firebaseService;

    //inyeccion de dependencias
    public CitaServices(FirebaseService firebaseService)
    {
        _firebaseService = firebaseService;
    }


    private static Dictionary<string, object> ADiccionario(Cita cita)
    {
        return new Dictionary<string, object>
        {
            { "Id", cita.Id },
            { "IdPaciente", cita.IdPaciente },
            { "IdCentro", cita.IdCentro },
            { "Servicio", cita.Servicio },
            { "FechaCita", cita.FechaCita },
            { "EstadoCita", cita.EstadoCita },
            { "MotivoEstado", cita.MotivoEstado },
            { "FechaRegistro", cita.FechaRegistro },
            { "FechaModificacion", cita.FechaModificacion },
            { "ActualizadaPor", cita.ActualizadaPor }
        };
    }

    private static Cita MapearCita(DocumentSnapshot doc)
    {
        var data = doc.ToDictionary();

        return new Cita
        {
            Id = data["Id"].ToString()!,
            IdPaciente = data["IdPaciente"].ToString()!,
            IdCentro = data["IdCentro"].ToString()!,
            Servicio = data["Servicio"].ToString()!,
            FechaCita = data["FechaCita"].ToString()!,
            EstadoCita = data["EstadoCita"].ToString()!,
            MotivoEstado = data["MotivoEstado"].ToString()!,

            FechaRegistro = ((Timestamp)data["FechaRegistro"]).ToDateTime(),
            FechaModificacion = ((Timestamp)data["FechaModificacion"]).ToDateTime(),
            ActualizadaPor = data["ActualizadaPor"].ToString()!
        };
    }

    private async Task<Cita> ObtenerPorId(string idCita)
    {
        var snapshot = await _firebaseService.GetCollection("cita")
            .WhereEqualTo("Id", idCita)
            .GetSnapshotAsync();

        if(snapshot.Count == 0)
          throw new Exception("La cita no existe");

        return MapearCita(snapshot.Documents[0]);
    }

    // ---------------------------------------------------------------
    // CUPOS
    // ---------------------------------------------------------------

    // quita tildes y mayusculas para comparar textos ("Miércoles" == "miercoles")
    private static string Normalizar(string texto)
    {
        var descompuesto = texto.Trim().ToLowerInvariant().Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder();

        foreach (var c in descompuesto)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                sb.Append(c);
        }

        return sb.ToString();
    }

    // nombre del dia de la semana en el mismo formato que se compara (minusculas, sin tildes)
    private static string NombreDia(DateTime fecha)
    {
        return fecha.DayOfWeek switch
        {
            DayOfWeek.Monday => "lunes",
            DayOfWeek.Tuesday => "martes",
            DayOfWeek.Wednesday => "miercoles",
            DayOfWeek.Thursday => "jueves",
            DayOfWeek.Friday => "viernes",
            DayOfWeek.Saturday => "sabado",
            _ => "domingo"
        };
    }

    // id fijo del cupo: centro + servicio + fecha. Asi dos pacientes a la vez no crean cupos duplicados
    private static string IdCupo(string idCentro, string servicio, string fecha)
    {
        var servicioLimpio = Regex.Replace(Normalizar(servicio), "[^a-z0-9]+", "-");
        return $"{idCentro}_{servicioLimpio}_{fecha}";
    }

    // busca un cupo ya existente (no crea nada)
    private async Task<DocumentSnapshot?> BuscarCupo(string idCentro, string servicio, string fecha)
    {
        // 1. por el id fijo (cupos creados automaticamente)
        var porId = await _firebaseService.GetCollection("cupo")
            .Document(IdCupo(idCentro, servicio, fecha))
            .GetSnapshotAsync();

        if (porId.Exists)
            return porId;

        // 2. por campos (cupos creados a mano en Firestore)
        var snapshot = await _firebaseService.GetCollection("cupo")
            .WhereEqualTo("IdCentro", idCentro)
            .WhereEqualTo("Servicio", servicio)
            .WhereEqualTo("Fecha", fecha)
            .GetSnapshotAsync();

        if (snapshot.Count == 0)
            return null;

        return snapshot.Documents[0];
    }

    // devuelve el cupo del dia; si no existe lo crea a partir de los horarios del centro (modulo de Xander)
    // devuelve null si el centro no ofrece ese servicio o no tiene horario ese dia
    private async Task<DocumentSnapshot?> BuscarOCrearCupo(string idCentro, string servicio, string fecha)
    {
        var existente = await BuscarCupo(idCentro, servicio, fecha);

        if (existente != null)
            return existente;

        // 1. del nombre del servicio al id del servicio (coleccion ServiciosMSalud)
        var servicios = await _firebaseService.GetCollection("ServiciosMSalud")
            .WhereEqualTo("CentroSaludId", idCentro)
            .GetSnapshotAsync();

        var servicioDoc = servicios.Documents.FirstOrDefault(d =>
        {
            var s = d.ToDictionary();

            return s.TryGetValue("Nombre", out var nombre)
                   && nombre != null
                   && Normalizar(nombre.ToString()!) == Normalizar(servicio)
                   && s.TryGetValue("EstaActivo", out var activo)
                   && Convert.ToBoolean(activo);
        });

        if (servicioDoc == null)
            return null;

        // 2. capacidad del dia: suma de CapDiaria de los horarios activos de ese dia de la semana
        var dia = NombreDia(DateTime.ParseExact(fecha, "yyyy-MM-dd", CultureInfo.InvariantCulture));

        var horarios = await _firebaseService.GetCollection("HorariosSalud")
            .WhereEqualTo("CentroSaludId", idCentro)
            .WhereEqualTo("ServiciosMSaludId", servicioDoc.Id)
            .GetSnapshotAsync();

        var capacidad = 0;

        foreach (var doc in horarios.Documents)
        {
            var h = doc.ToDictionary();

            if (!h.TryGetValue("EstaActivo", out var activo) || !Convert.ToBoolean(activo))
                continue;

            if (!h.TryGetValue("DiaSemana", out var diaSemana) || diaSemana == null)
                continue;

            if (Normalizar(diaSemana.ToString()!) != dia)
                continue;

            if (h.TryGetValue("CapDiaria", out var cap) && cap != null)
                capacidad += Convert.ToInt32(cap);
        }

        if (capacidad == 0)
            return null;

        // 3. crear el cupo con id fijo
        var docRef = _firebaseService.GetCollection("cupo")
            .Document(IdCupo(idCentro, servicio, fecha));

        try
        {
            await docRef.CreateAsync(new Dictionary<string, object>
            {
                { "IdCentro", idCentro },
                { "Servicio", servicio },
                { "Fecha", fecha },
                { "Total", capacidad },
                { "Ocupados", 0 }
            });
        }
        catch (RpcException ex) when (ex.StatusCode == StatusCode.AlreadyExists)
        {
            // otro paciente lo creo en el mismo instante, se usa ese
        }

        return await docRef.GetSnapshotAsync();
    }

    private static int LeerNumero(DocumentSnapshot cupo, string campo)
    {
        var data = cupo.ToDictionary();
        return int.Parse(data[campo].ToString()!);
    }

    // validacion de fecha para crear cita
    private static void ValidarFecha(string fecha)
    {
        if (string.IsNullOrEmpty(fecha))
            throw new Exception("Fecha es obligatoria");

        var hoy = DateTime.UtcNow.AddHours(-6).ToString("yyyy-MM-dd");

        if (string.Compare(fecha, hoy, StringComparison.Ordinal) < 0)
            throw new Exception("La fecha no puede ser anterior a hoy");
    }

    private async Task ActualizarOcupados(DocumentSnapshot cupo, int nuevoValor)
    {
        var data = cupo.ToDictionary();
        data["Ocupados"] = nuevoValor;

        await _firebaseService.GetCollection("cupo")
            .Document(cupo.Id)
            .SetAsync(data);
    }

    private async Task LiberarCupo(string idCentro, string servicio, string fecha)
    {
        // el cupo de una cita existente ya fue creado, por eso solo se busca
        var cupo = await BuscarCupo(idCentro, servicio, fecha);

        if (cupo == null)
            return;

        var ocupados = LeerNumero(cupo, "Ocupados");

        if (ocupados > 0)
            await ActualizarOcupados(cupo, ocupados - 1);
    }

    //el metodo busca cupos disponibles en los proximos 7 dias
    private async Task<List<string>> BuscarFechasCercanas(string idCentro, string servicio, string fecha)
    {
        var fechas = new List<string>();
        var inicio = DateTime.Parse(fecha);

        for (int i = 1; i <= 7; i++)
        {
            var fechaCercana = inicio.AddDays(i).ToString("yyyy-MM-dd");
            var cupo = await BuscarOCrearCupo(idCentro, servicio, fechaCercana);

            if (cupo != null && LeerNumero(cupo, "Ocupados") < LeerNumero(cupo, "Total"))
                fechas.Add(fechaCercana);
        }
        return fechas;
    }

    // ---------------------------------------------------------------
    // CITAS
    // ---------------------------------------------------------------

    //el paciente solicita una cita
    public async Task<Cita> Solicitar(CitaDto dto, string idPaciente)
    {
        //validar que se hayan llenado todos los campos de datos
        if (string.IsNullOrEmpty(dto.IdCentro) || string.IsNullOrEmpty(dto.Servicio))
            throw new Exception("El centro y el Servicio son obligatorios");

        ValidarFecha(dto.Fecha);

        //buscar el cupo en la fecha solicitada (si no existe se crea desde el horario del centro)
        var cupo = await BuscarOCrearCupo(dto.IdCentro, dto.Servicio, dto.Fecha);

        if (cupo == null)
            throw new Exception("El centro no atiende ese servicio en esa fecha");

        //validar que haya cupos
        var total = LeerNumero(cupo, "Total");
        var ocupados = LeerNumero(cupo, "Ocupados");

        //si el cupo esta agotado revisar si hay cupos cercanos disponibles si los hay los muestra
        if (ocupados >= total)
        {
            var cercanas = await BuscarFechasCercanas(dto.IdCentro, dto.Servicio, dto.Fecha);

            if (cercanas.Count == 0)
                throw new Exception("Ya se agotaron los cupos de ese dia y no hay disponibles en los proximos 7 dias");

            throw new Exception("Ya se agotaron los cupos de ese dia. Fechas cercanas con cupo: " + string.Join(", ", cercanas));
        }

        //validar que el usuario no tenga citas duplicadas
        var activas = await _firebaseService.GetCollection("cita")
            .WhereEqualTo("IdPaciente", idPaciente)
            .WhereEqualTo("Servicio", dto.Servicio)
            .WhereEqualTo("EstadoCita", EstadosCita.Programada)
            .GetSnapshotAsync();

        if (activas.Count > 0)
        {
            var existente = MapearCita((activas.Documents[0]));
            throw new Exception("Ya tiene una cita para ese servicio, programada el " + existente.FechaCita);
        }

        //crear una cita
        var cita = new Cita()
        {
            Id = Guid.NewGuid().ToString(),
            IdPaciente = idPaciente,
            IdCentro = dto.IdCentro,
            Servicio = dto.Servicio,
            FechaCita = dto.Fecha,
            EstadoCita = EstadosCita.Programada,
            MotivoEstado = string.Empty,
            FechaRegistro = DateTime.UtcNow,
            FechaModificacion = DateTime.UtcNow,
            ActualizadaPor = idPaciente
        };

        //guardar la cita en firebase
        await _firebaseService.GetCollection("cita")
            .Document(cita.Id)
            .SetAsync(ADiccionario(cita));

        //marcar el cupo como ocupado
        await ActualizarOcupados(cupo, ocupados + 1);

        return cita;
    }

    //el paciente puede ver sus citas
    public async Task<List<Cita>> ObtenerMisCitas(string idPaciente)
    {
        var snapshot = await _firebaseService.GetCollection("cita")
            .WhereEqualTo("IdPaciente", idPaciente)
            .GetSnapshotAsync();

        var citas = new List<Cita>();

        foreach (var doc in snapshot.Documents)
        {
          citas.Add(MapearCita(doc));
        }

        return citas;
    }

    //para que el personal vea las citas agendadas del dia
    public async Task<List<Cita>> ObtenerAgenda(string idCentro, string fecha)
    {
        if (string.IsNullOrEmpty(fecha))
            throw new Exception("La fecha es obligatoria");

        var snapshot = await _firebaseService.GetCollection("cita")
            .WhereEqualTo("IdCentro", idCentro)
            .WhereEqualTo("FechaCita", fecha)
            .GetSnapshotAsync();

        var citas = new List<Cita>();

        foreach (var doc in snapshot.Documents)
        {
            citas.Add(MapearCita(doc));
        }

        return citas;
    }

    //para cancelar citas, el personal con una justificacion obligatoria
    public async Task<Cita> Cancelar(string idCita, CancelarCitaDto dto, string idUsuario, string rol, string idCentro)
    {
        var cita = await ObtenerPorId(idCita);

        if (rol == RolesSistema.PersonalSalud)
        {
            if (cita.IdCentro != idCentro)
                throw new Exception("Esta cita no pertenece a este centro");

            if (string.IsNullOrEmpty(dto.Justificacion))
                throw new Exception("Justificacion obligatoria");

            cita.MotivoEstado = dto.Justificacion;
        }
        else
        {
            if (cita.IdPaciente != idUsuario)
                throw new Exception("Esta cita no es suya");

            cita.MotivoEstado = "Cancelada por el paciente";
        }

        if (cita.EstadoCita != EstadosCita.Programada)
            throw new Exception("Solo se pueden cancelar citas ya programadas");

        //cambiar datos de cita
        cita.EstadoCita = EstadosCita.Cancelada;
        cita.FechaModificacion = DateTime.UtcNow;
        cita.ActualizadaPor = idUsuario;

        //guardar
        await _firebaseService.GetCollection("cita")
            .Document(cita.Id)
            .SetAsync(ADiccionario(cita));

        //liberar cupo
        await LiberarCupo(cita.IdCentro, cita.Servicio, cita.FechaCita);

        return cita;
    }

    //reprogramar cita
    public async Task<Cita> Reprogramar(string idCita, ReprogramarCitaDto dto, string idUsuario, string idCentro)
    {
        var cita = await ObtenerPorId(idCita);

        if (cita.IdCentro != idCentro)
            throw new Exception("Esta cita no pertenece a su centro");

        if (cita.EstadoCita != EstadosCita.Programada)
            throw new Exception("Solo puede reprogramar citas ya programadas");

        if (string.IsNullOrEmpty(dto.Justificacion))
            throw new Exception("Justificacion obligatoria");

        ValidarFecha(dto.NuevaFecha);

        if (cita.FechaCita == dto.NuevaFecha)
            throw new Exception("La nueva fecha no puede ser igual a la actual");

        //verificar que haya cupos en la nueva fecha (si no existe se crea desde el horario del centro)
        var nuevoCupo = await BuscarOCrearCupo(cita.IdCentro, cita.Servicio, dto.NuevaFecha);

        if (nuevoCupo == null)
            throw new Exception("El centro no atiende ese servicio en la nueva fecha");

        var ocupadosNuevo = LeerNumero(nuevoCupo, "Ocupados");

        if (ocupadosNuevo >= LeerNumero(nuevoCupo, "Total"))
            throw new Exception("Cupos en la nueva fecha ya estan agotados");

        //liberar cupo de fecha vieja
        await LiberarCupo(cita.IdCentro, cita.Servicio, cita.FechaCita);

        //llenar cupo de nueva fecha
        await ActualizarOcupados(nuevoCupo, ocupadosNuevo + 1);

        //actualizar cita
        cita.FechaCita = dto.NuevaFecha;
        cita.MotivoEstado = dto.Justificacion;
        cita.FechaModificacion = DateTime.UtcNow;
        cita.ActualizadaPor = idUsuario;

        await _firebaseService.GetCollection("cita")
            .Document(cita.Id)
            .SetAsync(ADiccionario(cita));

        return cita;
    }

    //marcar cita como atendida/ no asistio
    public async Task<Cita> MarcarEstado(string idCita, string nuevoEstado, string idUsuario, string idCentro)
    {
        var cita = await ObtenerPorId(idCita);

        if (cita.IdCentro != idCentro)
            throw new Exception("Solo el personal del centro puede cambiar el estado de la cita");

        if (cita.EstadoCita != EstadosCita.Programada)
            throw new Exception("Solo se pueden atender citas programadas");

        cita.EstadoCita = nuevoEstado;
        cita.FechaModificacion = DateTime.UtcNow;
        cita.ActualizadaPor = idUsuario;

        await _firebaseService.GetCollection("cita")
            .Document(cita.Id)
            .SetAsync(ADiccionario(cita));

        return cita;
    }
}