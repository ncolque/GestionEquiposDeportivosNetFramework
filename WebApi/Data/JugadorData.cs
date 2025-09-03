using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using WebApi.Models;

namespace WebApi.Data
{
    public class JugadorData
    {
        public static List<Jugador> Listar()
        {
            List<Jugador> listaJugadores = new List<Jugador>();
            using (SqlConnection sqlConexion = new SqlConnection(ConexionBD.rutaConexion))
            {
                SqlCommand sqlCommand = new SqlCommand("SP_Jugadores_Listar", sqlConexion);
                sqlCommand.CommandType = CommandType.StoredProcedure;
                try
                {
                    sqlConexion.Open();
                    sqlCommand.ExecuteNonQuery();

                    using (SqlDataReader sqlDataReader = sqlCommand.ExecuteReader())
                    {
                        while (sqlDataReader.Read())
                        {
                            listaJugadores.Add(new Jugador
                            {
                                IdJugador = Convert.ToInt64(sqlDataReader["IdJugador"]),
                                Nombre = sqlDataReader["Nombre"].ToString(),
                                Posicion = sqlDataReader["Posicion"].ToString(),
                                FechaRegistro = Convert.ToDateTime(sqlDataReader["FechaRegistro"].ToString())
                            });
                        }
                    }
                    return listaJugadores;
                }
                catch (Exception ex)
                {
                    return listaJugadores;
                }
            }
        }
    }
}