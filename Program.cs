using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace AuditoriaUniversal
{
    class Program
    {
        static async Task Main(string[] args)
        {
            if (args.Length < 6)
            {
                Console.WriteLine("Uso: dotnet run [RutaArchivos] [Conexion] [RutaLog] [SP] [Sep] [Col]");
                return;
            }

            string rutaTxt = args[0];
            string conn    = args[1];
            string rutaLog = args[2];
            string sp      = args[3];
            string sep     = args[4];
            int col        = int.Parse(args[5]);

            var exitosos = new List<(string Lab, int Valor)>();
            var errores  = new List<(string Lab, string Detalle)>();

            try
            {
                Logger.Registrar(rutaLog, ">>> INICIANDO PROCESO DE AUDITORÍA...");

                // 1. Obtener laboratorios
                List<string> labs = await BaseDatos.ObtenerLaboratorios(conn, rutaLog);

                // 2. Procesar
                foreach (string lab in labs)
                {
                    string[] archivos = Directory.GetFiles(rutaTxt, $"{lab}_*.*");

                    if (archivos.Length > 0)
                    {
                        int valorTxt = LectorArchivos.ObtenerValorDeArchivo(archivos[0], sep, col, lab, rutaLog);
                        
                        if (valorTxt != -1)
                        {
                            int valorDb = await BaseDatos.ObtenerValorSQL(lab, conn, sp, rutaLog);

                            if (valorTxt == valorDb)
                            {
                                exitosos.Add((lab, valorTxt));
                                Logger.Registrar(rutaLog, $"[OK] Lab {lab}: Coincide.");
                                await BaseDatos.GuardarResultadoAuditoria(conn, lab, valorTxt, "OK", "Exitosa");
                            }
                            else
                            {
                                string det = $"Diferencia: TXT({valorTxt}) vs DB({valorDb})";
                                errores.Add((lab, det));
                                Logger.Registrar(rutaLog, $"[FALLO] Lab {lab}: {det}", true);
                                await BaseDatos.GuardarResultadoAuditoria(conn, lab, valorTxt, "FALLO", det);
                            }
                        }
                        else
                        {
                            errores.Add((lab, "Error de formato en archivo plano"));
                            await BaseDatos.GuardarResultadoAuditoria(conn, lab, 0, "ERROR", "Formato TXT Inválido");
                        }
                    }
                    else
                    {
                        errores.Add((lab, "Archivo no encontrado"));
                        await BaseDatos.GuardarResultadoAuditoria(conn, lab, 0, "INFO", "No se halló archivo");
                    }
                }

                // 3. Reportes Finales
                Logger.DibujarTablaExitosos(rutaLog, exitosos);
                Logger.DibujarTablaErrores(rutaLog, errores);

                Logger.Registrar(rutaLog, "\n>>> AUDITORÍA FINALIZADA.");
            }
            catch (Exception ex)
            {
                // se captura cualquier error que haya subido por 'throw'
                Console.WriteLine("\n***************************************************");
                Console.WriteLine(" LA AUDITORÍA SE DETUVO POR UN ERROR CRÍTICO.");
                Console.WriteLine($" DETALLE: {ex.Message}");
                Console.WriteLine("***************************************************");
            }
        }
    }
}