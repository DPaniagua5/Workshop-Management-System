using Gtk;
using System;
using System.IO;
using System.Text.Json;
namespace Frontend.Admin
{
    
public class Control : Window
{
    private TextView textView;
    public Control() : base("AutoGest Pro - Control de Logueo")
    {
        
        SetDefaultSize(500, 500);
        SetPosition(WindowPosition.Center);

        VBox vbox = new VBox(false, 15);
        vbox.BorderWidth = 10;

        // Título
        var title = new Label("CONTROL DE LOGUEO");
        title.ModifyFont(Pango.FontDescription.FromString("Sans Bold 18"));
        title.ModifyFg(StateType.Normal, new Gdk.Color(236, 240, 241)); // Color claro para el texto
        vbox.PackStart(title, false, false, 0);

        // TextArea para ver el JSON
        textView = new TextView();
        
        //Crea un scrol para ver si es mas grande
        ScrolledWindow scrollWindow = new ScrolledWindow();
        scrollWindow.Add(textView);
        scrollWindow.SetSizeRequest(-1,300); 

        vbox.PackStart(scrollWindow, false, false, 0);

        // Configurar propiedades opcionales
        textView.Editable = false; // Permite la edición del texto
        textView.WrapMode = WrapMode.Word; // Ajusta las líneas al ancho del widget



        //Botones
        Button btnVer = new Button("Ver logueo");
        btnVer.Clicked += OnVerClicked;
        vbox.PackStart(btnVer, false, false, 0);

        Button btnAtras = new Button("Atrás");
        btnAtras.Clicked += OnAtrasClicked;
        vbox.PackStart(btnAtras, false, false, 0);
        
        Add(vbox);
        ModifyBg(StateType.Normal, new Gdk.Color(3, 11, 89 )); // Color de fondo para la ventana
        
        // Evento para cerrar la ventana
        DeleteEvent += delegate { Application.Quit(); };
        
    }

//Funciones

private void OnVerClicked(object sender, EventArgs e)
{
    try
    {
    // Cargar el archivo JSON
    string filePath = "/home/andres/Documents/Andres/EDD/lab/[EDD]1S2025_202004777/Fase2/src/Reportes/registros.json";
    string jsonString = File.ReadAllText(filePath);

    // Mostrar el contenido en el TextView
    textView.Buffer.Text = jsonString;

    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error al cargar el archivo JSON: {ex.Message}");
    }
}
   private void OnAtrasClicked(object sender, EventArgs e)
    {
        AMenu menu = new AMenu();
        menu.ShowAll();
        this.Destroy();
    }
}
}