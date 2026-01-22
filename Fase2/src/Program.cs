using Gtk;
using System;
using Frontend.Login;

class Program

{
        private static int restartAttempts = 0;
    private const int maxRestartAttempts = 3;
    public static void Main(string[] args)

    {
         while (restartAttempts < maxRestartAttempts)
        {
            try
            {
                restartAttempts++;
                Console.WriteLine($"Iniciando aplicación (Intento {restartAttempts}/{maxRestartAttempts})");
        GLib.ExceptionManager.UnhandledException += (GLib.UnhandledExceptionArgs args) => {
    Exception e = (Exception)args.ExceptionObject;
    Console.Error.WriteLine($"Excepción no controlada: {e.Message}\n{e.StackTrace}");
    // Considera Application.Quit() si es un error fatal
            };
            Application.Init();
            Backend.Utils.ReporteJSON.CrearJSON("registros");
            // Crear la ventana principal

            Frontend.Login.Login login = new Frontend.Login.Login();
            login.ShowAll();

            Application.Run();

            return;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error crítico: {ex}");
                CleanupBeforeRestart();
                
                if (restartAttempts >= maxRestartAttempts)
                {
                    Console.Error.WriteLine("Máximo número de reintentos alcanzado");
                    Environment.Exit(1);
                }
                
                Console.WriteLine("Reiniciando en 3 segundos...");
                Thread.Sleep(3000); // Espera antes de reiniciar
            }
    
    }
    }  

private static void OnGlibUnhandledException(GLib.UnhandledExceptionArgs args)
    {
        if (args.ExceptionObject is Exception ex)
        {
            Console.Error.WriteLine($"Error no controlado en GTK#: {ex.Message}\n{ex.StackTrace}");
        }
        
        // Forzar reinicio lanzando una excepción que será capturada en el Main
        throw new ApplicationRestartException("Reiniciando por error GTK#");
    }

    private static void CleanupBeforeRestart()
    {
        // Limpiar recursos globales si es necesario
            GC.Collect();
            GC.WaitForPendingFinalizers();
    }
}

// Excepción personalizada para controlar reinicios
public class ApplicationRestartException : Exception
{
    public ApplicationRestartException(string message) : base(message) { }
}