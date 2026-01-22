using Gtk;

public class GenerarServicio : Window
{
    public GenerarServicio() : base("AutoGest Pro - Generar Servicio")
    {
        SetDefaultSize(500, 500);
        SetPosition(WindowPosition.Center);

        VBox vbox = new VBox(false, 15);
        vbox.BorderWidth = 20;

        // Título
        var title = new Label("GENERAR SERVICIO");
        title.ModifyFont(Pango.FontDescription.FromString("Sans Bold 18"));
        title.ModifyFg(StateType.Normal, new Gdk.Color(236, 240, 241)); // Color claro para el texto
        vbox.PackStart(title, false, false, 10);

        // Botones
        Button btnAtras = new Button("Atrás");
        btnAtras.Clicked += OnAtrasClicked;
        vbox.PackStart(btnAtras, false, false, 0);

        Add(vbox);
        ModifyBg(StateType.Normal, new Gdk.Color(3, 11, 89 )); // Color de fondo para la ventana
        // Evento para cerrar la ventana
        DeleteEvent += delegate { Application.Quit(); };
        
    }
    // Eventos
    private void OnAtrasClicked(object sender, EventArgs e)
    {
        AMenu aMenu = new AMenu();
        aMenu.ShowAll();
        this.Hide();
    }
    
}