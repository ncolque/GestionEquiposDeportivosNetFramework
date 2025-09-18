using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Web.Http;
using WebApi.Models;

namespace WebApi.Data
{
    public class JugadorData
    {
        public async Task<List<Jugador>> Listar()
        {
            List<Jugador> listaJugadores = new List<Jugador>();

            using (var conn = new SqlConnection(ConexionBD.ConexionString))
            {
                await conn.OpenAsync();

                using (var cmd = new SqlCommand("SP_Jugadores_Listar", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            listaJugadores.Add(new Jugador
                            {
                                Id = Convert.ToInt64(reader["Id"]),
                                Nombre = reader["Nombre"].ToString(),
                                NivelHabilidad = Convert.ToInt32(reader["NivelHabilidad"]),
                                Posicion = reader["Posicion"].ToString(),
                                Cumpleano = Convert.ToDateTime(reader["Cumpleano"].ToString())
                            });
                        }

                    }
                }
            }
            return listaJugadores;
        }

        public async Task<Jugador> Obtener(long Id)
        {
            Jugador jugador = new Jugador();

            using (var conn = new SqlConnection(ConexionBD.ConexionString))
            {
                await conn.OpenAsync();

                using (var cmd = new SqlCommand("SP_Jugador_Obtener2", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Id", Id);

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            jugador = new Jugador
                            {
                                Id = Convert.ToInt64(reader["Id"]),
                                Nombre = reader["Nombre"].ToString(),
                                NivelHabilidad = Convert.ToInt32(reader["NivelHabilidad"]),
                                Posicion = reader["Posicion"].ToString(),
                                Cumpleano = Convert.ToDateTime(reader["Cumpleano"].ToString())
                            };
                        }
                    }
                }
            }
            return jugador;
        }

        public async Task<bool> Crear(Jugador jugador)
        {
            bool respuesta = true;

            using (var conn = new SqlConnection(ConexionBD.ConexionString))
            {
                await conn.OpenAsync();

                using (var cmd = new SqlCommand("SP_Jugador_Crear", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Nombre", jugador.Nombre);
                    cmd.Parameters.AddWithValue("@NivelHabilidad", jugador.NivelHabilidad);
                    cmd.Parameters.AddWithValue("@Posicion", jugador.Posicion);
                    cmd.Parameters.AddWithValue("@Cumpleano", jugador.Cumpleano);

                    respuesta = await cmd.ExecuteNonQueryAsync() > 0 ? true : false;
                }
            }
            return respuesta;
        }

        public async Task<bool> Editar(Jugador jugador)
        {
            bool respuesta = true;

            using (var conn = new SqlConnection(ConexionBD.ConexionString))
            {
                await conn.OpenAsync();

                using (var cmd = new SqlCommand("SP_Jugador_Editar", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Id", jugador.Id);
                    cmd.Parameters.AddWithValue("@Nombre", jugador.Nombre);
                    cmd.Parameters.AddWithValue("@NivelHabilidad", jugador.NivelHabilidad);
                    cmd.Parameters.AddWithValue("@Posicion", jugador.Posicion);
                    cmd.Parameters.AddWithValue("@Cumpleano", jugador.Cumpleano);

                    respuesta = await cmd.ExecuteNonQueryAsync() > 0 ? true : false;
                }
            }
            return respuesta;
        }

        public async Task<bool> Eliminar(long Id)
        {
            bool respuesta = true;

            using (var conn = new SqlConnection(ConexionBD.ConexionString))
            {
                await conn.OpenAsync();

                using (var cmd = new SqlCommand("SP_Jugador_Eliminar", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Id", Id);

                    respuesta = await cmd.ExecuteNonQueryAsync() > 0 ? true : false;
                }
            }
            return respuesta;
        }
    }
}