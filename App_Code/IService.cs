using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.ServiceModel;

// NOTA: puede usar el comando "Rename" del menú "Refactorizar" para cambiar el nombre de interfaz "IService1" en el código y en el archivo de configuración a la vez.
[ServiceContract]
public interface IService
{

    [OperationContract]
    string GetData(int value);

    [OperationContract]
    CompositeType GetDataUsingDataContract(CompositeType composite);

    // TODO: agregue aquí sus operaciones de servicio
    [OperationContract]
    List<Sesion> ValidarUsuario(string login, string password);

    [OperationContract]
    string InsertarUsuario(string login, string password, string email, byte estado, int idPrivilegio, string nombre, string apellido, string telefono);
    [OperationContract]
    List<Usuario> MostrarDatos();

    [OperationContract]
    string EliminarUsuario(int idUsuario);

    [OperationContract]
    string ActualizarUsuario(int IdUsuarios, string login, string nombre, string apellido, string email,string telefono, byte estado, int idPrivilegio);


    [OperationContract]
    List<Cancha> MostrarCanchas(string tipo = null, string nombre = null, string numeroCanchas = null, string estados = null);

    [OperationContract]
    string EliminarCancha(int id);

    [OperationContract]
    string InsertarCancha(string nombre, string tipo, string ubicacion, int numeroCancha, byte estado);

    [OperationContract]

    string ActualizarCancha(int id, string nombre, string tipo, string ubicacion, int numeroCancha, byte estado);

    [OperationContract]
    List<ReservaPendiente> MostrarSolicitudes(string correo);

    [OperationContract]
    string InsertarSolicitud(string nombre, string apellido, string correo, string cancha, string fechaSolicitadaStr, string horaSolicitadaStr, string horaFinalizacionStr, string motivo, string estado, int idUsuario, int idCancha);

    [OperationContract]
    string ActualizarSolicitud(int idReservaPendiente, string nombre, string apellido, string correo,
    string cancha, string fechaSolicitadaStr, string horaSolicitadaStr, string horaFinalizacionStr,
    string motivo, string estado, int idUsuario, int idCancha);
    
    [OperationContract]
    string EliminarSolicitud(int idReservaPendiente);
    
    [OperationContract]
    string InsertarHorario(int idCancha, string cancha, string fechaStr, string horaInicialStr, string horaFinalStr);
    
    [OperationContract]
    List<Horario> MostrarHorarios(string dia = null, string cancha = null, string horaInicial = null, string horaFinal = null);
    
    [OperationContract]
    string ActualizarHorario(int idHorario, int idCancha, string cancha, string diaStr, string horaInicialStr, string horaFinalStr);

    [OperationContract]
    string EliminarHorario(int IdHorario);

    [OperationContract]
    List<HistorialReserva> MostrarHistorialReservas(string estadoReserva = null);

    [OperationContract]
    List<Reserva> MostrarReservas();

    [OperationContract]
    string InsertarTipo(string nombre);

    [OperationContract]
    string EliminarTipo(int id);

    [OperationContract]
    string ActualizarTipo(int id, string nombre);

    [OperationContract]
    List<Tipo> MostrarTipos();

    [OperationContract]
    string ActualizarContrasena(string login, string email, string newPassword);
}

//////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

[DataContract]
public class Usuario
{
    [DataMember]
    public int IdUsuarios { get; set; }

    [DataMember]
    public string Login { get; set; }

    [DataMember]
    public string Nombre { get; set; }

    [DataMember]
    public string Apellido { get; set; }

    [DataMember]
    public string Password { get; set; }

    [DataMember]
    public string Email { get; set; }

    [DataMember]
    public string Telefono { get; set; }

    [DataMember]
    public int IdPrivilegio { get; set; }

    [DataMember]
    public byte Estado { get; set; }

}
public class Sesion
{
    [DataMember]
    public int IdUsuario { get; set; }

    [DataMember]
    public string Login { get; set; }

    [DataMember]
    public string Nombre { get; set; }

    [DataMember]
    public string Apellido { get; set; }

    [DataMember]
    public string Password { get; set; }

    [DataMember]
    public string Email { get; set; }

    [DataMember]
    public string Telefono { get; set; }

    [DataMember]
    public int Privilegio { get; set; }

    [DataMember]
    public int Estado { get; set; }

}
public class Cancha
{
    public int IdCancha { get; set; }
    public int NumeroCancha { get; set; }
    public string Tipo { get; set; }
    public string Direccion { get; set; }
    public string Nombre { get; set; }
    public byte Estado { get; set; }
}
public class Horario
{
    public int IdHorario { get; set; }
    public int IdCancha { get; set; }
    public string Cancha { get; set; }
    public DateTime Dia { get; set; }
    public TimeSpan? HoraInicial { get; set; }
    public TimeSpan? HoraFinal { get; set; }
}
public class ReservaPendiente
{
    public int IdReservaPendiente { get; set; }
    public string Nombre { get; set; }
    public string Apellido { get; set; }
    public string Correo { get; set; }
    public string Cancha { get; set; }
    public DateTime FechaSolicitud { get; set; }
    public DateTime FechaSolicitada { get; set; }
    public TimeSpan HoraSolicitada { get; set; }
    public TimeSpan HoraFinalizacion { get; set; }
    public string Motivo { get; set; }
    public string Estado { get; set; }
    public int IdUsuario {  get; set; }
    public int IdCancha { get; set; }
}
public class Reserva
{
    public int IdReserva { get; set; }
    public string Nombre { get; set; }
    public string Apellido { get; set; }
    public string Correo { get; set; }
    public string Cancha { get; set; }
    public DateTime FechaReserva { get; set; } // Fecha de la reserva (sistema)
    public DateTime FechaSolicitada { get; set; } // Fecha solicitada por el usuario
    public TimeSpan? Hora { get; set; }  // Hora de la reserva
    public int IdReservaPendiente { get; set; }
    public int IdCancha { get; set; }
    public int IdUsuario { get; set; }
}
public class HistorialReserva
{
    public int IdHistorialReserva { get; set; }
    public string Nombre { get; set; }
    public string Apellido { get; set; }
    public string Correo { get; set; }
    public string Cancha { get; set; }
    public DateTime FechaReserva { get; set; }
    public TimeSpan? Hora { get; set; }
    public string EstadoReserva { get; set; }
    public int IdReservaPendiente { get; set; }
    public int IdUsuario { get; set; }
    public int IdCancha { get; set; }
}
public class Tipo
{ 
    public int ID { get; set; }
    public string Nombre { get; set; }
}


///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
[DataContract]
public class CompositeType
{
    bool boolValue = true;
    string stringValue = "Hello ";

    [DataMember]
    public bool BoolValue
    {
        get { return boolValue; }
        set { boolValue = value; }
    }

    [DataMember]
    public string StringValue
    {
        get { return stringValue; }
        set { stringValue = value; }
    }
}
