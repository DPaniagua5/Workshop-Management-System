using Gtk;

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

        Button btn2 = new Button("Ingreso individual");
        btn2.Clicked += OnIngresoIndividualClicked;
        vbox.PackStart(btn2, false, false, 0);

        Button btn3 = new Button("Gestión de usuarios");
        btn3.Clicked += OnGestionUClicked;
        vbox.PackStart(btn3, false, false, 0);

        Button btn4 = new Button("Generar servicio");
        btn4.Clicked += OnServiciosClicked;
        vbox.PackStart(btn4, false, false, 0);

        Button btn5 = new Button("Cancelar factura");
        btn5.Clicked += OnCancelarFacturaClicked;
        vbox.PackStart(btn5, false, false, 0);

        Button btn6  = new Button("Reportes");
        btn6.Clicked += OnReportesClicked;
        vbox.PackStart(btn6, false, false, 0);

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
        CargasMasivas cargasMasivas = new CargasMasivas();
        cargasMasivas.ShowAll();
        this.Hide();
    }

    private void OnIngresoIndividualClicked(object sender, EventArgs e)
    {
        IngresoIndividual ingresoIndividual = new IngresoIndividual();
        ingresoIndividual.ShowAll();
        this.Hide();
    }

    private void OnGestionUClicked(object sender, EventArgs e)
    {
        GestionUsuarios gestionUsuarios = new GestionUsuarios();
        gestionUsuarios.ShowAll();
        this.Hide();
    }

    private void OnServiciosClicked(object sender, EventArgs e)
    {
        IngresarServicios frame = new IngresarServicios();
        frame.ShowAll();
        this.Hide();
    }

    private void OnCancelarFacturaClicked(object sender, EventArgs e)
    {
        CancelarFactura cancelarFactura = new CancelarFactura();
        cancelarFactura.ShowAll();
        this.Hide();
    }

    private void OnReportesClicked(object sender, EventArgs e)
    {
        Report report = new Report();
        report.ShowAll();
        this.Hide();
    }

    private void OnSalirClicked(object sender, EventArgs e)
    {
        Login login = new Login();
        login.ShowAll();
        this.Hide();
    }
}