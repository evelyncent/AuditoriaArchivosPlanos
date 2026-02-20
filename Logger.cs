using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;

namespace AuditoriaUniversal
{
    public static class Logger
    {
        public static void Registrar(string rutaFolder, string mensaje, bool esError = false)
        {
            // Configuración de color en consola
            if (esError) Console.ForegroundColor = ConsoleColor.Red;
            else if (mensaje.Contains("[OK]")) Console.ForegroundColor = ConsoleColor.Green;
            else Console.ForegroundColor = ConsoleColor.White;

            Console.WriteLine(mensaje);
            Console.ResetColor();

            try
            {
                string archivo = Path.Combine(rutaFolder, $"Log_Auditoria_{DateTime.Now:yyyy_MM}.txt");
                
                if (!Directory.Exists(rutaFolder)) 
                {
                    Directory.CreateDirectory(rutaFolder);
                }

                File.AppendAllText(archivo, $"{DateTime.Now:dd/MM/yyyy HH:mm:ss} | {mensaje}{Environment.NewLine}");
            }
            catch (Exception ex)
            {
                // Si falla el guardado del archivo, avisa por consola
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"[ADVERTENCIA LOGGER] No se pudo escribir en el archivo de Log: {ex.Message}");
                Console.ResetColor();
                
            }
        }

        public static void DibujarTablaExitosos(string rutaLog, List<(string Lab, int Valor)> lista)
        {
            if (!lista.Any()) return;

            Registrar(rutaLog, "\n" + new string('=', 40));
            Registrar(rutaLog, "       TABLA DE RESULTADOS EXITOSOS");
            Registrar(rutaLog, new string('=', 40));
            Registrar(rutaLog, string.Format("| {0,-15} | {1,-18} |", "LABORATORIO", "VALOR PROCESADO"));
            Registrar(rutaLog, new string('-', 40));
            
            foreach (var item in lista)
                Registrar(rutaLog, string.Format("| {0,-15} | {1,-18} |", item.Lab, item.Valor));
            
            Registrar(rutaLog, new string('=', 40));
        }

        public static void DibujarTablaErrores(string rutaLog, List<(string Lab, string Detalle)> lista)
        {
            if (!lista.Any()) return;

            Registrar(rutaLog, "\n" + new string('=', 75));
            Registrar(rutaLog, "              TABLA DE ERRORES / FALLOS DETECTADOS");
            Registrar(rutaLog, new string('=', 75));
            Registrar(rutaLog, string.Format("| {0,-15} | {1,-53} |", "LABORATORIO", "DETALLE DEL ERROR"));
            Registrar(rutaLog, new string('-', 75));
            
            foreach (var err in lista)
                Registrar(rutaLog, string.Format("| {0,-15} | {1,-53} |", err.Lab, err.Detalle), true);
            
            Registrar(rutaLog, new string('=', 75));
        }
    }
}