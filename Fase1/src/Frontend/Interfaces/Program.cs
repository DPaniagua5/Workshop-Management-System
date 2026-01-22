﻿using Gtk;

class Program
{
    public static void Main(string[] args)
    {
     Application.Init();

        // Crear la ventana principal
        Login login = new Login();
        login.ShowAll();


        Application.Run();
    }
}