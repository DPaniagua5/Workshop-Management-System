using Gtk;

namespace Frontend.Admin
{
public class AMenu : Window
{
    public AMenu() : base("AutoGest Pro - Menu")
    {
        SetDefaultSize(500, 500);
        SetPosition(WindowPosition.Center);

        VBox vbox = new VBox(false, 15);
        vbox.BorderWidth = 20;

        // Título
        var title = new Label("ADMINISTRADOR-MENU PRINCIPAL");
        title.ModifyFont(Pango.FontDescription.FromString("Sans Bold 18"));
        title.ModifyFg(StateType.Normal, new Gdk.Color(236, 240, 241)); // Color claro para el texto
        vbox.PackStart(title, false, false, 10);

        //Botones
        Button btn1 = new Button("Cargas masivas");
        btn1.Clicked += OnCargasMasivasClicked;
        vbox.PackStart(btn1, false, false, 0);
        
        Button btn2 = new Button("Gestión de usuarios");
        btn2.Clicked += OnGestionUClicked;
        vbox.PackStart(btn2, false, false, 0);
        
        Button btn3 = new Button("Gestión de vehículos");
        btn3.Clicked += OnGestionVClicked;
        vbox.PackStart(btn3, false, false, 0);
        

        Button btn4 = new Button("Gestión de repuestos");
        btn4.Clicked += OnGestionRClicked;
        vbox.PackStart(btn4, false, false, 0);

        
        Button btn5 = new Button("Generar servicio");
        btn5.Clicked += OnServiciosClicked;
        vbox.PackStart(btn5, false, false, 0);

        
        Button btn6 = new Button("Control de Logueo");
        btn6.Clicked += OnControlClicked;
        vbox.PackStart(btn6, false, false, 0);

        
        Button btn7 = new Button("Ver Reportes");
        btn7.Clicked += OnReportesClicked;
        vbox.PackStart(btn7, false, false, 0);

        Button btnSalir = new Button("Cerrar sesión");
        btnSalir.Clicked += OnSalirClicked;
        vbox.PackStart(btnSalir, false, false, 0);

        ModifyBg(StateType.Normal, new Gdk.Color(3, 11, 89 )); // Color de fondo para la ventana        
        Add(vbox);
        // Evento para cerrar la ventana
        DeleteEvent += delegate { Application.Quit(); };
    }
    // Eventos para los botones
    private void OnCargasMasivasClicked(object sender, EventArgs e)
    {
        try {
        CargasMasivas cargasMasivas = new CargasMasivas();
        cargasMasivas.ShowAll();
        this.Destroy();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
            MessageDialog md = new MessageDialog(this, DialogFlags.DestroyWithParent, MessageType.Error, ButtonsType.Ok, "Error al cargar la ventana de cargas masivas.");
            md.Run();
            md.Destroy();
        }
    }
    
    private void OnGestionUClicked(object sender, EventArgs e)
    {
        try {
        GestionUsuarios gestionUsuarios = new GestionUsuarios();
        gestionUsuarios.ShowAll();
        this.Destroy();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
            MessageDialog md = new MessageDialog(this, DialogFlags.DestroyWithParent, MessageType.Error, ButtonsType.Ok, "Error al cargar la ventana de gestión de usuarios.");
            md.Run();
            md.Destroy();
        }
    }
    private void OnGestionVClicked(object sender, EventArgs e)
    {
        try {
        GestionVehiculos gestionVehiculos = new GestionVehiculos();
        gestionVehiculos.ShowAll();
        this.Destroy();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
            MessageDialog md = new MessageDialog(this, DialogFlags.DestroyWithParent, MessageType.Error, ButtonsType.Ok, "Error al cargar la ventana de gestión de vehículos.");
            md.Run();
            md.Destroy();
        }
    }

    private void OnGestionRClicked(object sender, EventArgs e)
    {
        try {
        GestionRepuestos repuestos = new GestionRepuestos();
        repuestos.ShowAll();
        this.Destroy();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
            MessageDialog md = new MessageDialog(this, DialogFlags.DestroyWithParent, MessageType.Error, ButtonsType.Ok, "Error al cargar la ventana de gestión de repuestos.");
            md.Run();
            md.Destroy();
        }
    } 
    private void OnServiciosClicked(object sender, EventArgs e)
    {
        try {
        IngresarServicios frame = new IngresarServicios();
        frame.ShowAll();
        this.Destroy();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
            MessageDialog md = new MessageDialog(this, DialogFlags.DestroyWithParent, MessageType.Error, ButtonsType.Ok, "Error al cargar la ventana de gestión de servicios.");
            md.Run();
            md.Destroy();
        }
    }

    private void OnControlClicked(object sender, EventArgs e)
    {
        try {
        Control control = new Control();
        control.ShowAll();
        this.Destroy();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
            MessageDialog md = new MessageDialog(this, DialogFlags.DestroyWithParent, MessageType.Error, ButtonsType.Ok, "Error al cargar la ventana de control de logueo.");
            md.Run();
            md.Destroy();
        }
    }

    private void OnReportesClicked(object sender, EventArgs e)
    {
        try{
        Report report = new Report();
        report.ShowAll();
        this.Destroy();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
            MessageDialog md = new MessageDialog(this, DialogFlags.DestroyWithParent, MessageType.Error, ButtonsType.Ok, "Error al cargar la ventana de reportes.");
            md.Run();
            md.Destroy();
        }
    }

    private void OnSalirClicked(object sender, EventArgs e)
    {
        try {
        Frontend.Login.Login login = new Frontend.Login.Login();
        login.ShowAll();
        this.Destroy();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
            MessageDialog md = new MessageDialog(this, DialogFlags.DestroyWithParent, MessageType.Error, ButtonsType.Ok, "Error al cargar la ventana de inicio de sesión.");
            md.Run();
            md.Destroy();
        }
    }
}
}