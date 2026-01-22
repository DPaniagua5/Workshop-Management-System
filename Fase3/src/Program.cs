using Gtk;

class Program
{
    public static void Main(string[] args)
    {
     Application.Init();

        // Crear la ventana principal
        Frontend.Login.Login login = new Frontend.Login.Login();
        login.ShowAll();


        Application.Run();
    }
}