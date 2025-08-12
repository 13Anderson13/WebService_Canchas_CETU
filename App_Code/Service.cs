using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;

// NOTA: puede usar el comando "Rename" del menú "Refactorizar" para cambiar el nombre de clase "Service1" en el código, en svc y en el archivo de configuración.

public class Service : IService
{
    string connectionString = ConfigurationManager.ConnectionStrings["MySqlConnection"].ConnectionString;
    public List<Sesion> ValidarUsuario(string login, string password)
    {

        List<Sesion> usuarios = new List<Sesion>();

        try
        {
            using (var connection = new MySqlConnection(connectionString))
            {
                using (var command = new MySqlCommand("Validar_Usuario", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("LoginSp", login);
                    command.Parameters.AddWithValue("PasswordSp", password);

                    connection.Open();

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var usuario = new Sesion
                            {
                                IdUsuario = Convert.ToInt32(reader["IdUsuarios"]),
                                Login = reader["Login"].ToString(),
                                Nombre = reader["Nombre"].ToString(),
                                Apellido = reader["Apellido"].ToString(),
                                Password = reader["Password"].ToString(),
                                Email = reader["Email"].ToString(),
                                Telefono = reader["Telefono"].ToString(),
                                Privilegio = Convert.ToInt32(reader["IdPrivilegio"]),
                                Estado = Convert.ToInt32(reader["Estado"])

                            };

                            // Añadir otros campos si es necesario
                            usuarios.Add(usuario);
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }

        return usuarios;  // Ahora devolvemos directamente la lista de usuarios
    }
    public string InsertarUsuario(string login, string password, string email, byte estado, int idPrivilegio, string nombre, String apellido, string telefono)
    {

        try
        {
            using (var connection = new MySqlConnection(connectionString))
            {
                // Preparar la llamada al procedimiento almacenado
                using (var command = new MySqlCommand("Insertar_Usuario", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    // Agregar los parámetros al procedimiento almacenado
                    command.Parameters.AddWithValue("LoginSp", login);
                    command.Parameters.AddWithValue("NombreSp", nombre);
                    command.Parameters.AddWithValue("ApellidoSp", apellido);
                    command.Parameters.AddWithValue("TelefonoSp", telefono);
                    command.Parameters.AddWithValue("PasswordSp", password);
                    command.Parameters.AddWithValue("EmailSp", email);
                    command.Parameters.AddWithValue("EstadoSp", estado);
                    command.Parameters.AddWithValue("IdPrivilegioSp", idPrivilegio);

                    // Abrir la conexión a la base de datos
                    connection.Open();

                    // Ejecutar el SP para insertar el usuario
                    command.ExecuteNonQuery();
                }
            }

            // Si todo va bien, retornamos un mensaje de éxito
            return "Usuario insertado correctamente.";
        }
        catch (Exception ex)
        {
            // Si ocurre un error, retornamos el mensaje de error
            return "Error al insertar el usuario: " + ex.Message;
        }
        // Otros métodos...


    }
    public string EliminarUsuario(int idUsuario)
    {

        try
        {
            using (var connection = new MySqlConnection(connectionString))
            {
                // Llamamos al procedimiento almacenado
                using (var command = new MySqlCommand("Eliminar_Usuario", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    // Añadimos el parámetro
                    command.Parameters.AddWithValue("IdUsuarioSp", idUsuario);

                    connection.Open();

                    // Ejecutamos el comando
                    int affectedRows = command.ExecuteNonQuery();

                    // Verificamos si se eliminó algún registro
                    if (affectedRows > 0)
                    {
                        return "Usuario eliminado correctamente.";
                    }
                    else
                    {
                        return "No se encontró el usuario con el ID proporcionado.";
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Manejo de excepciones
            return "Error al eliminar el usuario: " + ex.Message;
        }
    }
    public string ActualizarUsuario(int IdUsuarios, string login, string nombre, string apellido, string email,string telefono, byte estado, int idPrivilegio)
    {

        try
        {
            using (var connection = new MySqlConnection(connectionString))
            {
                // Llamar al procedimiento almacenado
                using (var command = new MySqlCommand("Actualizar_Usuario", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    // Añadir los parámetros
                    command.Parameters.AddWithValue("IdUsuariosSp", IdUsuarios);
                    command.Parameters.AddWithValue("NombreSp", nombre);
                    command.Parameters.AddWithValue("ApellidoSp", apellido);
                    command.Parameters.AddWithValue("LoginSp", login);
                    command.Parameters.AddWithValue("EmailSp", email);
                    command.Parameters.AddWithValue("TelefonoSp", telefono);
                    command.Parameters.AddWithValue("EstadoSp", estado);
                    command.Parameters.AddWithValue("IdPrivilegioSp", idPrivilegio);

                    connection.Open();

                    // Ejecutar el comando
                    int affectedRows = command.ExecuteNonQuery();

                    // Verificamos si se actualizó algún registro
                    if (affectedRows > 0)
                    {
                        return "Usuario actualizado correctamente.";
                    }
                    else
                    {
                        return "No se encontró el usuario con el Login proporcionado.";
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Manejo de excepciones
            return "Error al actualizar el usuario: " + ex.Message;
        }
    }
    public List<Usuario> MostrarDatos()
    {
        List<Usuario> usuarios = new List<Usuario>();

        try
        {
            using (var connection = new MySqlConnection(connectionString))
            {
                // Ejecutamos el procedimiento almacenado
                using (var command = new MySqlCommand("Mostrar_Usuarios", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    connection.Open();

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            // Llenamos la lista con los datos del resultado
                            var usuario = new Usuario
                            {
                                IdUsuarios = Convert.ToInt32(reader["IdUsuarios"]),
                                Login = reader["Login"].ToString(),
                                Password = reader["Password"].ToString(),
                                Email = reader["Email"].ToString(),
                                Estado = Convert.ToByte(reader["Estado"]),  // Conversión a byte
                                IdPrivilegio = Convert.ToInt32(reader["IdPrivilegio"]),
                                Telefono = reader["Telefono"].ToString(),
                                Nombre = reader["Nombre"].ToString(),
                                Apellido = reader["Apellido"].ToString()
                            };

                            usuarios.Add(usuario);
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
            return null;  // En caso de error, puedes devolver null o manejarlo de otra manera
        }

        return usuarios; // Devolvemos la lista de usuarios
    }
    public List<Cancha> MostrarCanchas(string tipo = null, string nombre = null, string numeroCanchas = null, string estados = null)
    {
        List<Cancha> canchas = new List<Cancha>();

        try
        {
            using (var connection = new MySqlConnection(connectionString))
            {
                // Llamamos al procedimiento almacenado 'Mostrar_Canchas'
                using (var command = new MySqlCommand("Mostrar_Canchas", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;



                    command.Parameters.AddWithValue("p_Tipo", (object)tipo ?? DBNull.Value);
                    command.Parameters.AddWithValue("p_Nombre", (object)nombre ?? DBNull.Value);
                    command.Parameters.AddWithValue("p_NumeroCancha", (object)numeroCanchas ?? DBNull.Value);
                    if (estados == null)
                    {
                        command.Parameters.AddWithValue("p_Estado", (object)estados ?? DBNull.Value);
                    }
                    else if (estados == "1")
                    {

                        command.Parameters.AddWithValue("p_Estado", (object)1);
                    }
                    else if (estados == "0")
                    {
                        command.Parameters.AddWithValue("p_Estado", (object)0);
                    }


                    connection.Open();

                    // Ejecutar el procedimiento y leer los resultados
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var cancha = new Cancha
                            {
                                IdCancha = Convert.ToInt32(reader["IdCancha"]),
                                NumeroCancha = Convert.ToInt32(reader["NumeroCancha"]),
                                Tipo = reader["Tipo"].ToString(),
                                Direccion = reader["Ubicacion"].ToString(),
                                Nombre = reader["Nombre"].ToString(),
                                Estado = Convert.ToByte(reader["Estado"])
                            };

                            canchas.Add(cancha);
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
            return null;  // En caso de error, puedes devolver null o manejarlo de otra manera
        }

        return canchas;  // Devolvemos la lista de canchas
    }
    public string ActualizarCancha(int id, string nombre, string tipo, string ubicacion, int numeroCancha, byte estado)
    {
        try
        {
            using (var connection = new MySqlConnection(connectionString))
            {
                // Llamamos al procedimiento almacenado 'Actualizar_Cancha'
                using (var command = new MySqlCommand("Actualizar_Cancha", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("p_Id", id);
                    command.Parameters.AddWithValue("p_Nombre", nombre);
                    command.Parameters.AddWithValue("p_Tipo", tipo);
                    command.Parameters.AddWithValue("p_Ubicacion", ubicacion);
                    command.Parameters.AddWithValue("p_NumeroCancha", numeroCancha);
                    command.Parameters.AddWithValue("p_Estado", estado);

                    connection.Open();

                    // Ejecutar el procedimiento
                    int rowsAffected = command.ExecuteNonQuery();
                    return rowsAffected > 0 ? "Cancha actualizada correctamente" : "Error: No se pudo actualizar la cancha.";
                }
            }
        }
        catch (Exception ex)
        {
            return "Error: " + ex.Message;  // Devolvemos el mensaje de error si ocurre una excepción
        }
    }
    public string InsertarCancha(string nombre, string tipo, string ubicacion, int numeroCancha, byte estado)
    {
        try
        {
            using (var connection = new MySqlConnection(connectionString))
            {
                // Llamamos al procedimiento almacenado 'Insertar_Cancha'
                using (var command = new MySqlCommand("Insertar_Cancha", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("p_Nombre", nombre);
                    command.Parameters.AddWithValue("p_Tipo", tipo);
                    command.Parameters.AddWithValue("p_Ubicacion", ubicacion);
                    command.Parameters.AddWithValue("p_NumeroCancha", numeroCancha);
                    command.Parameters.AddWithValue("p_Estado", estado);

                    connection.Open();

                    // Ejecutar el procedimiento
                    int rowsAffected = command.ExecuteNonQuery();
                    return rowsAffected > 0 ? "Cancha insertada correctamente" : "Error: No se pudo insertar la cancha.";
                }
            }
        }
        catch (Exception ex)
        {
            return "Error: " + ex.Message;  // Devolvemos el mensaje de error si ocurre una excepción
        }
    }
    public string EliminarCancha(int id)
    {
        try
        {
            using (var connection = new MySqlConnection(connectionString))
            {
                // Llamamos al procedimiento almacenado 'Eliminar_Cancha'
                using (var command = new MySqlCommand("Eliminar_Cancha", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("ID", id);

                    connection.Open();

                    // Ejecutar el procedimiento
                    int rowsAffected = command.ExecuteNonQuery();
                    return rowsAffected > 0 ? "Cancha eliminada correctamente" : "Error: No se pudo eliminar la cancha.";
                }
            }
        }
        catch (Exception ex)
        {
            return "Error: " + ex.Message;  // Devolvemos el mensaje de error si ocurre una excepción
        }
    }
    public List<ReservaPendiente> MostrarSolicitudes(string correo = null)
    {
        List<ReservaPendiente> reservasPendientes = new List<ReservaPendiente>();

        try
        {
            using (var connection = new MySqlConnection(connectionString))
            {
                // Llamamos al procedimiento almacenado 'Mostrar_Solicitudes'
                using (var command = new MySqlCommand("Mostrar_Solicitudes", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    // Pasamos el parámetro 'Correo' al procedimiento almacenado.
                    // Si 'correo' es null, se pasará DBNull.Value, de acuerdo con el comportamiento esperado en el procedimiento
                    command.Parameters.AddWithValue("CorreoSp", (object)correo ?? DBNull.Value);

                    connection.Open();

                    // Ejecutamos el procedimiento y leemos los resultados
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var reserva = new ReservaPendiente
                            {
                                IdReservaPendiente = Convert.ToInt32(reader["IdReservaPendiente"]),
                                Nombre = reader["Nombre"].ToString(),
                                Apellido = reader["Apellido"].ToString(),
                                Correo = reader["Correo"].ToString(),
                                Cancha = reader["Cancha"].ToString(),
                                FechaSolicitud = Convert.ToDateTime(reader["FechaSolicitud"]),
                                FechaSolicitada = Convert.ToDateTime(reader["FechaSolicitada"]),
                                HoraSolicitada = reader.IsDBNull(reader.GetOrdinal("HoraSolicitada")) ? TimeSpan.Zero : reader.GetTimeSpan(reader.GetOrdinal("HoraSolicitada")),
                                HoraFinalizacion = reader.IsDBNull(reader.GetOrdinal("HoraFinalizacion")) ? TimeSpan.Zero : reader.GetTimeSpan(reader.GetOrdinal("HoraFinalizacion")),
                                Motivo = reader["Motivo"].ToString(),
                                Estado = reader["Estado"].ToString(),
                                IdUsuario = Convert.ToInt32(reader["IdUsuario"]),
                                IdCancha = Convert.ToInt32(reader["IdCancha"])
                            };

                            reservasPendientes.Add(reserva);
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
            return null;  // En caso de error, devolver null o manejarlo de otra manera
        }

        return reservasPendientes;  // Devolver la lista de reservas pendientes
    }
    public string InsertarSolicitud(string nombre, string apellido, string correo, string cancha, string fechaSolicitadaStr, string horaSolicitadaStr, string horaFinalizacionStr, string motivo, string estado, int idUsuario, int idCancha)
    {
        try
        {
            // Convertir la cadena de fecha a DateTime
            DateTime fechaSolicitada = DateTime.Parse(fechaSolicitadaStr);  // Asume que el formato es "yyyy-MM-dd"

            // Convertir las cadenas de hora a TimeSpan
            TimeSpan horaSolicitada = TimeSpan.Parse(horaSolicitadaStr);  // Asume que el formato es "HH:mm:ss"
            TimeSpan horaFinalizacion = TimeSpan.Parse(horaFinalizacionStr);  // Asume que el formato es "HH:mm:ss"

            using (var connection = new MySqlConnection(connectionString))
            {
                // Configurar el comando para ejecutar el procedimiento almacenado
                using (var command = new MySqlCommand("Insertar_Solicitud", connection))
                {
                    command.CommandType = System.Data.CommandType.StoredProcedure;

                    // Agregar los parámetros al procedimiento almacenado
                    command.Parameters.AddWithValue("p_Nombre", nombre);
                    command.Parameters.AddWithValue("p_Apellido", apellido);
                    command.Parameters.AddWithValue("p_Correo", correo);
                    command.Parameters.AddWithValue("p_IdCancha", idCancha);
                    command.Parameters.AddWithValue("p_Cancha", cancha);
                    command.Parameters.AddWithValue("p_FechaSolicitada", fechaSolicitada);
                    command.Parameters.AddWithValue("p_HoraSolicitada", horaSolicitada);
                    command.Parameters.AddWithValue("p_HoraFinalizacion", horaFinalizacion);
                    command.Parameters.AddWithValue("p_Motivo", motivo);
                    command.Parameters.AddWithValue("p_Estado", estado);
                    command.Parameters.AddWithValue("p_IdUsuario", idUsuario);

                    // Abrir la conexión
                    connection.Open();

                    // Ejecutar el procedimiento almacenado y verificar si la operación fue exitosa
                    int rowsAffected = command.ExecuteNonQuery();

                    // Si rowsAffected es mayor que 0, significa que la inserción fue exitosa
                    if (rowsAffected > 0)
                    {
                        return "Solicitud insertada exitosamente.";
                    }
                    else
                    {
                        return "No se pudo insertar la solicitud.";
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Aquí puedes loguear el error para saber qué fue lo que falló
            // LogError(ex); // Por ejemplo, llamar a una función para registrar el error

            return "Error: " + ex.Message;
        }
    }
    public string ActualizarSolicitud(int idReservaPendiente, string nombre, string apellido, string correo,
    string cancha, string fechaSolicitadaStr, string horaSolicitadaStr, string horaFinalizacionStr,
    string motivo, string estado, int idUsuario, int idCancha)
    {
        try
        {
            // Convertir la cadena de fecha a DateTime
            DateTime fechaSolicitada = DateTime.Parse(fechaSolicitadaStr);  // Asume que el formato es "yyyy-MM-dd"

            // Convertir las cadenas de hora a TimeSpan
            TimeSpan horaSolicitada = TimeSpan.Parse(horaSolicitadaStr);  // Asume que el formato es "HH:mm:ss"
            TimeSpan horaFinalizacion = TimeSpan.Parse(horaFinalizacionStr);  // Asume que el formato es "HH:mm:ss"

            using (var connection = new MySqlConnection(connectionString))
            {
                // Configuramos el comando para ejecutar el procedimiento almacenado
                using (var command = new MySqlCommand("Actualizar_Solicitud", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    // Agregamos los parámetros al procedimiento almacenado
                    command.Parameters.AddWithValue("p_IdReservaPendiente", idReservaPendiente);
                    command.Parameters.AddWithValue("p_Nombre", nombre);
                    command.Parameters.AddWithValue("p_Apellido", apellido);
                    command.Parameters.AddWithValue("p_Correo", correo);
                    command.Parameters.AddWithValue("p_Cancha", cancha);
                    command.Parameters.AddWithValue("p_FechaSolicitada", fechaSolicitada);
                    command.Parameters.AddWithValue("p_HoraSolicitada", horaSolicitada);
                    command.Parameters.AddWithValue("p_HoraFinalizacion", horaFinalizacion);
                    command.Parameters.AddWithValue("p_Motivo", motivo);
                    command.Parameters.AddWithValue("p_Estado", estado);
                    command.Parameters.AddWithValue("p_IdUsuario", idUsuario);
                    command.Parameters.AddWithValue("p_IdCancha", idCancha);

                    // Abrir la conexión
                    connection.Open();

                    // Ejecutar el procedimiento almacenado y verificar si la operación fue exitosa
                    int rowsAffected = command.ExecuteNonQuery();

                    // Si rowsAffected es mayor que 0, significa que la actualización fue exitosa
                    if (rowsAffected > 0)
                    {
                        return "Solicitud actualizada exitosamente.";
                    }
                    else
                    {
                        return "No se pudo actualizar la solicitud.";
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Aquí puedes loguear el error para saber qué fue lo que falló
            return "Error: " + ex.Message;
        }
    }
    public string EliminarSolicitud(int idReservaPendiente)
    {
        try
        {
            using (var connection = new MySqlConnection(connectionString))
            {
                // Configuramos el comando para ejecutar el procedimiento almacenado
                using (var command = new MySqlCommand("Eliminar_Solicitud", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    // Agregamos el parámetro al procedimiento almacenado
                    command.Parameters.AddWithValue("p_IdReservaPendiente", idReservaPendiente);

                    // Abrir la conexión
                    connection.Open();

                    // Ejecutar el procedimiento almacenado y verificar si la operación fue exitosa
                    int rowsAffected = command.ExecuteNonQuery();

                    // Si rowsAffected es mayor que 0, significa que la eliminación fue exitosa
                    if (rowsAffected > 0)
                    {
                        return "Solicitud eliminada exitosamente.";
                    }
                    else
                    {
                        return "No se pudo eliminar la solicitud.";
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Manejar errores
            return "Error: " + ex.Message;
        }
    }
    public string InsertarHorario(int idCancha, string cancha, string fechaStr, string horaInicialStr, string horaFinalStr)
    {
        try
        {
            // Convertir la cadena de fecha a DateTime
            DateTime fecha = DateTime.Parse(fechaStr);  // Formato "yyyy-MM-dd"

            // Convertir las cadenas de hora a TimeSpan
            TimeSpan horaInicial = TimeSpan.Parse(horaInicialStr);  // Formato "HH:mm:ss"
            TimeSpan horaFinal = TimeSpan.Parse(horaFinalStr);      // Formato "HH:mm:ss"

            using (var connection = new MySqlConnection(connectionString))
            {
                // Configurar el comando para ejecutar el procedimiento almacenado
                using (var command = new MySqlCommand("Insertar_Horario", connection))
                {
                    command.CommandType = System.Data.CommandType.StoredProcedure;

                    // Agregar los parámetros al procedimiento almacenado
                    command.Parameters.AddWithValue("p_IdCancha", idCancha);
                    command.Parameters.AddWithValue("p_Cancha", cancha);
                    command.Parameters.AddWithValue("p_Dia", fecha);  // Fecha como DateTime
                    command.Parameters.AddWithValue("p_HoraInicial", horaInicial);  // Hora como TimeSpan
                    command.Parameters.AddWithValue("p_HoraFinal", horaFinal);      // Hora como TimeSpan

                    // Abrir la conexión
                    connection.Open();

                    // Ejecutar el procedimiento almacenado y verificar si la operación fue exitosa
                    int rowsAffected = command.ExecuteNonQuery();

                    // Si rowsAffected es mayor que 0, significa que la inserción fue exitosa
                    if (rowsAffected > 0)
                    {
                        return "Horario insertado exitosamente.";
                    }
                    else
                    {
                        return "No se pudo insertar el horario.";
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Aquí puedes loguear el error para saber qué fue lo que falló
            // LogError(ex); // Por ejemplo, llamar a una función para registrar el error

            return "Error: " + ex.Message;
        }
    }
    public List<Horario> MostrarHorarios(string dia = null, string cancha = null, string horaInicial = null, string horaFinal = null)
    {
        List<Horario> horarios = new List<Horario>();

        try
        {
            using (var connection = new MySqlConnection(connectionString))
            {
                // Llamamos al procedimiento almacenado 'Mostrar_Horarios'
                using (var command = new MySqlCommand("Mostrar_Horarios", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    // Pasar los parámetros al procedimiento almacenado
                    command.Parameters.AddWithValue("p_Dia", (object)dia ?? DBNull.Value);
                    command.Parameters.AddWithValue("p_Cancha", (object)cancha ?? DBNull.Value);
                    command.Parameters.AddWithValue("p_HoraInicial", string.IsNullOrEmpty(horaInicial) ? DBNull.Value : (object)Convert.ToDateTime(horaInicial).TimeOfDay);
                    command.Parameters.AddWithValue("p_HoraFinal", string.IsNullOrEmpty(horaFinal) ? DBNull.Value : (object)Convert.ToDateTime(horaFinal).TimeOfDay);

                    connection.Open();

                    // Ejecutamos el procedimiento y leemos los resultados
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            // Crear un objeto de tipo Horario
                            var horario = new Horario
                            {
                                IdHorario = Convert.ToInt32(reader["IdHorario"]),
                                IdCancha = Convert.ToInt32(reader["IdCancha"]),
                                Cancha = reader["Cancha"].ToString(),
                                Dia = Convert.ToDateTime(reader["Dia"]),
                                HoraInicial = reader.IsDBNull(reader.GetOrdinal("HoraInicial")) ? (TimeSpan?)null : reader.GetTimeSpan(reader.GetOrdinal("HoraInicial")),
                                HoraFinal = reader.IsDBNull(reader.GetOrdinal("HoraFinal")) ? (TimeSpan?)null : reader.GetTimeSpan(reader.GetOrdinal("HoraFinal"))
                            };

                            // Agregar el horario a la lista
                            horarios.Add(horario);
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
            return null;  // En caso de error, devolver null o manejarlo de otra manera
        }

        return horarios;  // Devolver la lista de horarios
    }
    public string ActualizarHorario(int idHorario, int idCancha, string cancha, string diaStr, string horaInicialStr, string horaFinalStr)
    {
        try
        {
            // Convertir la cadena de fecha a DateTime
            DateTime dia = DateTime.Parse(diaStr);  // Asume que el formato es "yyyy-MM-dd"

            // Convertir las cadenas de hora a TimeSpan
            TimeSpan horaInicial = TimeSpan.Parse(horaInicialStr);  // Asume que el formato es "HH:mm:ss"
            TimeSpan horaFinal = TimeSpan.Parse(horaFinalStr);  // Asume que el formato es "HH:mm:ss"

            using (var connection = new MySqlConnection(connectionString))
            {
                // Configuramos el comando para ejecutar el procedimiento almacenado
                using (var command = new MySqlCommand("Actualizar_Horario", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    // Agregamos los parámetros al procedimiento almacenado
                    command.Parameters.AddWithValue("p_IdHorario", idHorario);
                    command.Parameters.AddWithValue("p_IdCancha", idCancha);
                    command.Parameters.AddWithValue("p_Cancha", cancha);
                    command.Parameters.AddWithValue("p_Dia", dia);
                    command.Parameters.AddWithValue("p_HoraInicial", horaInicial);
                    command.Parameters.AddWithValue("p_HoraFinal", horaFinal);

                    // Abrir la conexión
                    connection.Open();

                    // Ejecutar el procedimiento almacenado y verificar si la operación fue exitosa
                    int rowsAffected = command.ExecuteNonQuery();

                    // Si rowsAffected es mayor que 0, significa que la actualización fue exitosa
                    if (rowsAffected > 0)
                    {
                        return "Horario actualizado exitosamente.";
                    }
                    else
                    {
                        return "No se pudo actualizar el horario.";
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Manejar errores
            return "Error: " + ex.Message;
        }
    }
    public string EliminarHorario(int idHorario)
    {
        try
        {
            using (var connection = new MySqlConnection(connectionString))
            {
                // Configuramos el comando para ejecutar el procedimiento almacenado
                using (var command = new MySqlCommand("Eliminar_Horario", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    // Agregamos el parámetro al procedimiento almacenado
                    command.Parameters.AddWithValue("p_IdHorario", idHorario);

                    // Abrir la conexión
                    connection.Open();

                    // Ejecutar el procedimiento almacenado y verificar si la operación fue exitosa
                    int rowsAffected = command.ExecuteNonQuery();

                    // Si rowsAffected es mayor que 0, significa que la eliminación fue exitosa
                    if (rowsAffected > 0)
                    {
                        return "Horario eliminado exitosamente.";
                    }
                    else
                    {
                        return "No se pudo eliminar el horario.";
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Manejar errores
            return "Error: " + ex.Message;
        }
    }
    public List<Reserva> MostrarReservas()
    {
        List<Reserva> reservas = new List<Reserva>();

        try
        {
            using (var connection = new MySqlConnection(connectionString))
            {
                // Llamamos al procedimiento almacenado 'Mostrar_reservas'
                using (var command = new MySqlCommand("Mostrar_reservas", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    connection.Open();

                    // Ejecutamos el procedimiento y leemos los resultados
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var reserva = new Reserva
                            {
                                IdReserva = Convert.ToInt32(reader["IdReserva"]),
                                Nombre = reader["Nombre"].ToString(),
                                Apellido = reader["Apellido"].ToString(),
                                Correo = reader["Correo"].ToString(),
                                Cancha = reader["Cancha"].ToString(),
                                FechaReserva = Convert.ToDateTime(reader["FechaReserva"]),
                                FechaSolicitada = Convert.ToDateTime(reader["FechaSolicitada"]),
                                IdReservaPendiente = Convert.ToInt32(reader["IdReservaPendiente"]),
                                IdCancha = Convert.ToInt32(reader["IdCancha"]),
                                IdUsuario = Convert.ToInt32(reader["IdUsuarios"]),

                                // Asignar la Hora si existe en la base de datos (como TimeSpan)
                                Hora = reader["Hora"] != DBNull.Value ? (TimeSpan?)reader["Hora"] : null
                            };

                            reservas.Add(reserva);
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
            return null;  // En caso de error, devolver null o manejarlo de otra manera
        }

        return reservas;  // Devolver la lista de reservas
    }
    public List<HistorialReserva> MostrarHistorialReservas(string estadoReserva = null)
    {
        List<HistorialReserva> historialReservas = new List<HistorialReserva>();

        try
        {
            using (var connection = new MySqlConnection(connectionString))
            {
                // Llamamos al procedimiento almacenado 'Mostrar_Historial_Reservas'
                using (var command = new MySqlCommand("Mostrar_Historial_Reservas", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    // Si se pasa un estado de reserva, lo asignamos al parámetro
                    if (!string.IsNullOrEmpty(estadoReserva))
                    {
                        command.Parameters.AddWithValue("@p_EstadoReserva", estadoReserva);
                    }
                    else
                    {
                        command.Parameters.AddWithValue("@p_EstadoReserva", DBNull.Value);
                    }

                    connection.Open();

                    // Ejecutamos el procedimiento y leemos los resultados
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var historialReserva = new HistorialReserva
                            {
                                IdHistorialReserva = Convert.ToInt32(reader["IdHistorialReserva"]),
                                Nombre = reader["Nombre"].ToString(),
                                Apellido = reader["Apellido"].ToString(),
                                Correo = reader["Correo"].ToString(),
                                Cancha = reader["Cancha"].ToString(),
                                FechaReserva = Convert.ToDateTime(reader["FechaSolicitada"]),
                                Hora = reader["Hora"] != DBNull.Value ? (TimeSpan?)reader["Hora"] : null,
                                EstadoReserva = reader["EstadoReserva"].ToString(),
                                IdReservaPendiente = Convert.ToInt32(reader["IdReservaPendiente"]),
                                IdUsuario = Convert.ToInt32(reader["IdUsuario"]),
                                IdCancha = Convert.ToInt32(reader["IdCancha"])
                            };

                            historialReservas.Add(historialReserva);
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
            return null;  // En caso de error, devolver null o manejarlo de otra manera
        }

        return historialReservas;  // Devolver la lista de historial de reservas
    }
    public string ActualizarTipo(int id, string nombre)
    {
        try
        {
            using (var connection = new MySqlConnection(connectionString))
            {
                // Llamamos al procedimiento almacenado 'Actualizar_Tipo'
                using (var command = new MySqlCommand("Actualizar_Tipo", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("IDSP", id);
                    command.Parameters.AddWithValue("NombreSP", nombre);

                    connection.Open();

                    // Ejecutar el procedimiento
                    int rowsAffected = command.ExecuteNonQuery();
                    return rowsAffected > 0 ? "Tipo actualizado correctamente" : "Error: No se pudo actualizar el tipo.";
                }
            }
        }
        catch (Exception ex)
        {
            return "Error: " + ex.Message;  // Devolvemos el mensaje de error si ocurre una excepción
        }
    }
    public string EliminarTipo(int id)
    {
        try
        {
            using (var connection = new MySqlConnection(connectionString))
            {
                // Llamamos al procedimiento almacenado 'Eliminar_Tipo'
                using (var command = new MySqlCommand("Eliminar_Tipo", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("IDSP", id);

                    connection.Open();

                    // Ejecutar el procedimiento
                    int rowsAffected = command.ExecuteNonQuery();
                    return rowsAffected > 0 ? "Tipo eliminado correctamente" : "Error: No se pudo eliminar el tipo.";
                }
            }
        }
        catch (Exception ex)
        {
            return "Error: " + ex.Message;  // Devolvemos el mensaje de error si ocurre una excepción
        }
    }
    public string InsertarTipo(string nombre)
    {
        try
        {
            using (var connection = new MySqlConnection(connectionString))
            {
                // Llamamos al procedimiento almacenado 'Insertar_Tipo'
                using (var command = new MySqlCommand("Insertar_Tipo", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("tiposp", nombre);

                    connection.Open();

                    // Ejecutar el procedimiento
                    int rowsAffected = command.ExecuteNonQuery();
                    return rowsAffected > 0 ? "Tipo insertado correctamente" : "Error: No se pudo insertar el tipo.";
                }
            }
        }
        catch (Exception ex)
        {
            return "Error: " + ex.Message;  // Devolvemos el mensaje de error si ocurre una excepción
        }
    }
    public List<Tipo> MostrarTipos()
    {
        List<Tipo> tipos = new List<Tipo>();

        try
        {
            using (var connection = new MySqlConnection(connectionString))
            {
                // Ejecutamos el procedimiento almacenado
                using (var command = new MySqlCommand("Mostrar_Tipo", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    connection.Open();

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            // Llenamos la lista con los datos del resultado
                            var tipo = new Tipo
                            {
                                ID = Convert.ToInt32(reader["ID"]),
                                Nombre = reader["Nombre"].ToString()
                            };

                            tipos.Add(tipo);
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
            return null;  // En caso de error, puedes devolver null o manejarlo de otra manera
        }

        return tipos; // Devolvemos la lista de tipos
    }
    public string ActualizarContrasena(string login, string email, string newPassword)
    {
        try
        {
            using (var connection = new MySqlConnection(connectionString))
            {
                // Llamamos al procedimiento almacenado 'Actualizar_Contraseña'
                using (var command = new MySqlCommand("Actualizar_Contraseña", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    // Añadimos los parámetros del procedimiento almacenado
                    command.Parameters.AddWithValue("p_Login", login);
                    command.Parameters.AddWithValue("p_Email", email);
                    command.Parameters.AddWithValue("p_NewPassword", newPassword);

                    connection.Open();

                    // Ejecutar el procedimiento almacenado
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())  // Leemos el primer resultado (debería ser un solo mensaje)
                        {
                            return reader["Message"].ToString();  // Devolvemos el mensaje
                        }
                        else
                        {
                            return "Error: No se pudo actualizar la contraseña.";
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            return "Error: " + ex.Message;  // En caso de error, devolvemos el mensaje de error
        }
    }
    public string GetData(int value)
    {
        return string.Format("You entered: {0}", value);
    }
    public CompositeType GetDataUsingDataContract(CompositeType composite)
    {
        if (composite == null)
        {
            throw new ArgumentNullException("composite");
        }
        if (composite.BoolValue)
        {
            composite.StringValue += "Suffix";
        }
        return composite;
    }

}