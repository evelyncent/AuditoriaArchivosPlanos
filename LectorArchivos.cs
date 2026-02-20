using System;
using System.IO;

namespace AuditoriaUniversal
{
    public static class LectorArchivos
    {  //funcion para obtener el valor del archivo plano, con manejo de errores y logueo
        public static int ObtenerValorDeArchivo(string ruta, string sep, int col, string codLab, string rutaLog)
        {
            try 
            {
                string[] lineas = File.ReadAllLines(ruta);
                int valor = -1;
                bool encontrado = false;

                for (int i = 0; i < lineas.Length && !encontrado; i++)
                {
                    if (string.IsNullOrWhiteSpace(lineas[i])) continue;
                    string[] columnas = lineas[i].Split(sep);
                    
                    if (columnas.Length > col)
                    {
                        if (int.TryParse(columnas[col], out valor)) { encontrado = true; }
                        else 
                        { 
                            Logger.Registrar(rutaLog, $"[ERROR FORMATO] Lab {codLab}: El dato '{columnas[col]}' no es numérico.", true); 
                        }
                    }
                    else 
                    {
                        Logger.Registrar(rutaLog, $"[ERROR COLUMNA] Lab {codLab}: No existe la columna {col}.", true);
                    }
                }
                return encontrado ? valor : -1;
            }
            catch (Exception ex)
            {
                Logger.Registrar(rutaLog, $"[ERROR LECTURA] Lab {codLab}: {ex.Message}", true);
                return -1;
            }
        }
    }
}