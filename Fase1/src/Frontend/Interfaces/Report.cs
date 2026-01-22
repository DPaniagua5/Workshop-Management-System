using Gtk;

public class Report : Window
{
    public Report() : base("AutoGest Pro - Reportes")
    {
        SetDefaultSize(500, 500);
        SetPosition(WindowPosition.Center);

        VBox vbox = new VBox(false, 15);
        vbox.BorderWidth = 20;

        // Título
        var title = new Label("REPORTES");
        title.ModifyFont(Pango.FontDescription.FromString("Sans Bold 18"));
        title.ModifyFg(StateType.Normal, new Gdk.Color(236, 240, 241)); // Color claro para el texto
        vbox.PackStart(title, false, false, 10);
        
        // Botones
        Button VerPila = new Button("Ver Facturas");
        VerPila.Clicked += OnVerPilaClicked;
        vbox.PackStart(VerPila, false, false, 0);

        Button VerRepuestos = new Button("Ver Repuestos");
        VerRepuestos.Clicked += OnVerRepuestosClicked;
        vbox.PackStart(VerRepuestos, false, false, 0);

        Button VerServicios = new Button("Ver Servicios");
        VerServicios.Clicked += OnVerServiciosClicked;
        vbox.PackStart(VerServicios, false, false, 0);

        Button VerUsuarios = new Button("Ver Usuarios");
        VerUsuarios.Clicked += OnVerUsuariosClicked;
        vbox.PackStart(VerUsuarios, false, false, 0);

        Button VerVehiculos = new Button("Ver Vehiculos");
        VerVehiculos.Clicked += OnVerVehiculosClicked;
        vbox.PackStart(VerVehiculos, false, false, 0);

        Button VerBitacora = new Button("Ver Bitácora");
        VerBitacora.Clicked += OnVerBitacoraClicked;
        vbox.PackStart(VerBitacora, false, false, 0);
        
        /*
        Button top5S = new Button("Ver Top 5 con más servicios");
        top5S.Clicked += OnTop5SClicked;
        vbox.PackStart(top5S, false, false, 0);
        */
        Button top5A = new Button("Ver Top 5 Vehículos más antiguos");
        top5A.Clicked += OnTop5AClicked;
        vbox.PackStart(top5A, false, false, 0);


        Button btnAtras = new Button("Atrás");
        btnAtras.Clicked += OnAtrasClicked;
        vbox.PackStart(btnAtras, false, false, 0);
        
        Add(vbox);
        ModifyBg(StateType.Normal, new Gdk.Color(3, 11, 89 )); // Color de fondo para la ventana
        
        // Evento para cerrar la ventana
        DeleteEvent += delegate { Application.Quit(); };
        
    }
    // Eventos
    private void OnVerVehiculosClicked(object sender, EventArgs e)
    {
        string CodigoDot = Backend.Gestores.Estructuras.ListaDoble.GenerarGraphviz();
        Frontend.Reportes.UtilidadesReportes.GenerarArchivoDot("ListaDoble",CodigoDot);
        Frontend.Reportes.UtilidadesReportes.ConvertirDotAImagen("ListaDoble.dot");
        new Frontend.Reportes.VerReporte("ListaDoble.png");
    }
    private void OnVerUsuariosClicked(object sender, EventArgs e)
    {
        string CodigoDot = Backend.Gestores.Estructuras.ListaSimple.GenerarGraphviz();
        Frontend.Reportes.UtilidadesReportes.GenerarArchivoDot("ListaSimple",CodigoDot);
        Frontend.Reportes.UtilidadesReportes.ConvertirDotAImagen("ListaSimple.dot");
        new Frontend.Reportes.VerReporte("ListaSimple.png");
    }
    private void OnVerServiciosClicked(object sender, EventArgs e)
    {
        
        string CodigoDot = Backend.Gestores.Estructuras.Cola.GenerarGraphviz();
        Frontend.Reportes.UtilidadesReportes.GenerarArchivoDot("Cola",CodigoDot);
        Frontend.Reportes.UtilidadesReportes.ConvertirDotAImagen("Cola.dot");
        new Frontend.Reportes.VerReporte("Cola.png");
        
    }
    private void OnVerRepuestosClicked(object sender, EventArgs e)
    {
        Backend.Gestores.Estructuras.ListaCircular.Mostrar();
        string CodigoDot = Backend.Gestores.Estructuras.ListaCircular.GenerarGraphviz();
        Frontend.Reportes.UtilidadesReportes.GenerarArchivoDot("ListaCircular",CodigoDot);
        Frontend.Reportes.UtilidadesReportes.ConvertirDotAImagen("ListaCircular.dot");
        new Frontend.Reportes.VerReporte("ListaCircular.png");

    }
    private void OnVerPilaClicked(object sender, EventArgs e)
    {
        string CodigoDot = Backend.Gestores.Estructuras.Pila.GenerarGraphviz();
        Frontend.Reportes.UtilidadesReportes.GenerarArchivoDot("Pila",CodigoDot);
        Frontend.Reportes.UtilidadesReportes.ConvertirDotAImagen("Pila.dot");
        new Frontend.Reportes.VerReporte("Pila.png");
        
    }
    private void OnTop5AClicked(object sender, EventArgs e)
    {
        string CodigoDot = Backend.Gestores.Estructuras.ListaDoble.GraficarTop5();
        Frontend.Reportes.UtilidadesReportes.GenerarArchivoDot("Top5",CodigoDot);
        Frontend.Reportes.UtilidadesReportes.ConvertirDotAImagen("Top5.dot");
        new Frontend.Reportes.VerReporte("Top5.png");
    }
    private void OnVerBitacoraClicked(object sender, EventArgs e)
    {
        //Backend.Gestores.Estructuras.matriz.insert(3, 7, "1");
        Backend.Gestores.Estructuras.matriz.mostrar();
        //Backend.Gestores.Estructuras.ListaCircular.InsertarMatriz();
        //Backend.Gestores.Estructuras.encabezado.Mostrar();
        string CodigoDot = Backend.Gestores.Estructuras.matriz.GenerarGraphviz();
        Frontend.Reportes.UtilidadesReportes.GenerarArchivoDot("Bitacora",CodigoDot);
        Frontend.Reportes.UtilidadesReportes.ConvertirDotAImagen("Bitacora.dot");
        new Frontend.Reportes.VerReporte("Bitacora.png");

    }
    private void OnAtrasClicked(object sender, EventArgs e)
    {
        AMenu aMenu = new AMenu();
        aMenu.ShowAll();
        this.Hide();
    }
}