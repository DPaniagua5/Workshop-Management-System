using Gtk;

public class IngresoIndividual : Window
{
    public IngresoIndividual() : base("AutoGest Pro - Ingreso Individual")
    {
        SetDefaultSize(500, 500);
        SetPosition(WindowPosition.Center);

        VBox vbox = new VBox(false, 15);
        vbox.BorderWidth = 20;

        // Título
        var title = new Label("INGRESO INDIVIDUAL");
        title.ModifyFont(Pango.FontDescription.FromString("Sans Bold 18"));
        title.ModifyFg(StateType.Normal, new Gdk.Color(236, 240, 241)); // Color claro para el texto
        vbox.PackStart(title, false, false, 10);
        
        // Botones
        Button btnUsuarios = new Button("Ingresar Usuarios");
        btnUsuarios.Clicked += OnUsuariosClicked;
        vbox.PackStart(btnUsuarios, false, false, 0);

        Button btnRepuestos = new Button("Ingresar Repuestos");
        btnRepuestos.Clicked += OnRepuestosClicked;
        vbox.PackStart(btnRepuestos, false, false, 0);

        Button btnVehiculos = new Button("Ingresar Vehiculos");
        btnVehiculos.Clicked += OnVehiculosClicked;
        vbox.PackStart(btnVehiculos, false, false, 0);
        
        Button btnServicios = new Button("Ingresar Servicios");
        btnServicios.Clicked += OnServiciosClicked;
        vbox.PackStart(btnServicios, false, false, 0);

        Button btnAtras = new Button("Atrás");
        btnAtras.Clicked += OnAtrasClicked;
        vbox.PackStart(btnAtras, false, false, 0);

        Add(vbox);
        ModifyBg(StateType.Normal, new Gdk.Color(3, 11, 89 )); // Color de fondo para la ventana
        // Evento para cerrar la ventana
        DeleteEvent += delegate { Application.Quit(); };
        
    }
    // Eventos
    private void OnUsuariosClicked(object sender, EventArgs e)
    {
        IngresarUsuarios frame = new IngresarUsuarios();
        frame.ShowAll();
        this.Hide();
    }
    private void OnVehiculosClicked(object sender, EventArgs e)
    {
        IngresarVehiculos frame = new IngresarVehiculos();
        frame.ShowAll();
        this.Hide();
    }
    private void OnRepuestosClicked(object sender, EventArgs e)
    {
        IngresarRepuestos frame = new IngresarRepuestos();
        frame.ShowAll();
        this.Hide();
    }
    private void OnServiciosClicked(object sender, EventArgs e)
    {
        IngresarServicios frame = new IngresarServicios();
        frame.ShowAll();
        this.Hide();
    }
    private void OnAtrasClicked(object sender, EventArgs e)
    {
        AMenu aMenu = new AMenu();
        aMenu.ShowAll();
        this.Hide();
    }
}