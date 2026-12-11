using System;
using System.IO;

namespace RefugioAnimal.Infrastructure.Logging
{
    public static class Logger
    {
        private static readonly object _lock = new object();

        public static void Error(string ruta, Exception excepcion)
        {
            try
            {
                lock (_lock)
                {
                    Directory.CreateDirectory(ruta);

                    var archivo = Path.Combine(ruta, "errores.txt");

                    var mensaje =
                        "[" + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + "]" +
                        " [ERROR]" +
                        Environment.NewLine +
                        excepcion.ToString() +
                        Environment.NewLine +
                        "----------------------------------------" +
                        Environment.NewLine;

                    File.AppendAllText(archivo, mensaje);
                }
            }
            catch (Exception)
            {
            }
        }
    }
}