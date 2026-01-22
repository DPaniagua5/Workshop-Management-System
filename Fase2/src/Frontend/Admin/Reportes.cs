using Gtk;

namespace Frontend.Admin
{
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
        Button VerUsuarios = new Button("Ver Usuarios");
        VerUsuarios.Clicked += OnVerUsuariosClicked;
        vbox.PackStart(VerUsuarios, false, false, 0);

        Button VerVehiculos = new Button("Ver Vehiculos");
        VerVehiculos.Clicked += OnVerVehiculosClicked;
        vbox.PackStart(VerVehiculos, false, false, 0);

        Button VerRepuestos = new Button("Ver Repuestos");
        VerRepuestos.Clicked += OnVerRepuestosClicked;
        vbox.PackStart(VerRepuestos, false, false, 0);
        
        Button VerServicios = new Button("Ver Servicios");
        VerServicios.Clicked += OnVerServiciosClicked;
        vbox.PackStart(VerServicios, false, false, 0);

        Button VerPila = new Button("Ver Facturas");
        VerPila.Clicked += OnVerPilaClicked;
        vbox.PackStart(VerPila, false, false, 0);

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
        Backend.Utils.Reportes.UtilidadesReportes.GenerarArchivoDot("ListaDoble",CodigoDot);
        Backend.Utils.Reportes.UtilidadesReportes.ConvertirDotAImagen("ListaDoble.dot");
        new Frontend.Reportes.VerReporte("ListaDoble.png");
    }
    private void OnVerUsuariosClicked(object sender, EventArgs e)
    {
        string CodigoDot = Backend.Gestores.Estructuras.ListaSimple.GenerarGraphviz();
        Backend.Utils.Reportes.UtilidadesReportes.GenerarArchivoDot("ListaSimple",CodigoDot);
        Backend.Utils.Reportes.UtilidadesReportes.ConvertirDotAImagen("ListaSimple.dot");
        new Frontend.Reportes.VerReporte("ListaSimple.png");
    }
    private void OnVerServiciosClicked(object sender, EventArgs e)
    {
        
        string CodigoDot = Backend.Gestores.Estructuras.arbolServicios.GraficarGraphviz();
        Backend.Utils.Reportes.UtilidadesReportes.GenerarArchivoDot("ArbolBinario",CodigoDot);
        Backend.Utils.Reportes.UtilidadesReportes.ConvertirDotAImagen("ArbolBinario.dot");
        new Frontend.Reportes.VerReporte("ArbolBinario.png");
        
    }
    private void OnVerRepuestosClicked(object sender, EventArgs e)
    {
        string CodigoDot = Backend.Gestores.Estructuras.arbolRepuestos.GraficarGraphviz();
        Backend.Utils.Reportes.UtilidadesReportes.GenerarArchivoDot("ArbolAVL",CodigoDot);
        Backend.Utils.Reportes.UtilidadesReportes.ConvertirDotAImagen("ArbolAVL.dot");
        new Frontend.Reportes.VerReporte("ArbolAVL.png");

    }
    private void OnVerPilaClicked(object sender, EventArgs e)
    {
        string CodigoDot1 = Backend.Gestores.Estructuras.arbolFacturas.GraficarGraphviz();
        Backend.Utils.Reportes.UtilidadesReportes.GenerarArchivoDot("ArbolB",CodigoDot1);
        Backend.Utils.Reportes.UtilidadesReportes.ConvertirDotAImagen("ArbolB.dot");
        new Frontend.Reportes.VerReporte("ArbolB.png");
        
    }

    private void OnAtrasClicked(object sender, EventArgs e)
    {
        AMenu aMenu = new AMenu();
        aMenu.ShowAll();
        this.Destroy();
    }
}
}