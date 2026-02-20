using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Threading.Tasks;

namespace AuditoriaUniversal
{
    public static class BaseDatos
    {
        public static async Task<List<string>> ObtenerLaboratorios(string connString, string rutaLog)
        {
            List<string> lista = new List<string>();
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    await conn.OpenAsync();
                    using (SqlCommand cmd = new SqlCommand("SP_ObtenerLaboratoriosActivos", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync()) { lista.Add(reader[0].ToString()); }
                        }
                    }
                }
                return lista;
            }
            catch (SqlException ex)
            {
                Logger.Registrar(rutaLog, $"[CRÍTICO SQL {ex.Number}] Error al obtener lista inicial: {ex.Message}", true);
                throw; 
            }
        }

        public static async Task<int> ObtenerValorSQL(string codLab, string connString, string sp, string rutaLog)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    await conn.OpenAsync();
                    using (SqlCommand cmd = new SqlCommand(sp, conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@codlab", codLab));
                        var result = await cmd.ExecuteScalarAsync();
                        return (result != null && result != DBNull.Value) ? Convert.ToInt32(result) : 0;
                    }
                }
            }
            catch (SqlException ex)
            {
                Logger.Registrar(rutaLog, $"[ERROR SQL {ex.Number}] Lab {codLab}: {ex.Message}", true);
                throw; 
            }
        }

        // FUNCIÓN PARA INSERTAR EN TABLA DE AUDITORÍA
        public static async Task GuardarResultadoAuditoria(string connString, string lab, int valor, string estado, string detalle)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    await conn.OpenAsync();
                    string query = @"INSERT INTO Auditoria_Resultados (Laboratorio, ValorProcesado, Estado, Detalle) 
                                   VALUES (@lab, @valor, @estado, @detalle)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@lab", lab);
                        cmd.Parameters.AddWithValue("@valor", valor);
                        cmd.Parameters.AddWithValue("@estado", estado);
                        cmd.Parameters.AddWithValue("@detalle", detalle);

                        await cmd.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                // Informa el error de guardado pero no frena la auditoría
                Console.WriteLine($"[!] Error al persistir en tabla Auditoria_Resultados: {ex.Message}");
            }
        }
    }
}