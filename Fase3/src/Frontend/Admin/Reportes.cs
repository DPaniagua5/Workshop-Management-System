using Gtk;
namespace Frontend.Admin
{
public class Reportes : Window
{
    public Reportes() : base("AutoGest Pro - Visualización de Reportes")
    {
        
        SetDefaultSize(500, 500);
        SetPosition(WindowPosition.Center);

        VBox vbox = new VBox(false, 15);
        vbox.BorderWidth = 10;

        // Título
        var title = new Label("VISUALIZACIÓN DE REPORTES");
        title.ModifyFont(Pango.FontDescription.FromString("Sans Bold 18"));
        title.ModifyFg(StateType.Normal, new Gdk.Color(236, 240, 241)); // Color claro para el texto
        vbox.PackStart(title, false, false, 0);

        //Botones
        Button BtnUsuarios = new Button("Ver Usuarios");
        BtnUsuarios.Clicked += delegate
        {
            string CodigoDot = Backend.Gestores.Estructuras.BlockChain.GenerateDot();
            Backend.Utils.Reportes.UtilidadesReportes.GenerarArchivoDot("Blockchain",CodigoDot);
            Backend.Utils.Reportes.UtilidadesReportes.ConvertirDotAImagen("Blockchain.dot");
            new Frontend.Reportes.VerReporte("Blockchain.png");
        };
        vbox.PackStart(BtnUsuarios, false, false, 0);


        Button btnVehiculos = new Button("Ver Vehículos");
        btnVehiculos.Clicked += delegate
        {
            string CodigoDot = Backend.Gestores.Estructuras.ListaVehiculos.GraficarGraphviz();
            Backend.Utils.Reportes.UtilidadesReportes.GenerarArchivoDot("ListaDoble",CodigoDot);
            Backend.Utils.Reportes.UtilidadesReportes.ConvertirDotAImagen("ListaDoble.dot");
            new Frontend.Reportes.VerReporte("ListaDoble.png");
        };
        vbox.PackStart(btnVehiculos, false, false, 0);

        Button btnRepuestos = new Button("Ver Repuestos");
        btnRepuestos.Clicked += delegate
        {
            string CodigoDot = Backend.Gestores.Estructuras.arbolRepuestos.GraficarGraphviz();
            Backend.Utils.Reportes.UtilidadesReportes.GenerarArchivoDot("ArbolAVL",CodigoDot);
            Backend.Utils.Reportes.UtilidadesReportes.ConvertirDotAImagen("ArbolAVL.dot");
            new Frontend.Reportes.VerReporte("ArbolAVL.png");
        };
        vbox.PackStart(btnRepuestos, false, false, 0);
        
        Button btnServicios = new Button("Ver Servicios");
        btnServicios.Clicked += delegate
        {
            string CodigoDot = Backend.Gestores.Estructuras.arbolServicios.GraficarGraphviz();
            Backend.Utils.Reportes.UtilidadesReportes.GenerarArchivoDot("ArbolBinario",CodigoDot);
            Backend.Utils.Reportes.UtilidadesReportes.ConvertirDotAImagen("ArbolBinario.dot");
            new Frontend.Reportes.VerReporte("ArbolBinario.png");
        };
        vbox.PackStart(btnServicios, false, false, 0);

        Button btnFacturas = new Button("Ver Facturas");
        btnFacturas.Clicked += delegate
        {
            string CodigoDot = Backend.Gestores.Estructuras.arbolFacturas.GenerateDot();
            Backend.Utils.Reportes.UtilidadesReportes.GenerarArchivoDot("ArbolMerkle",CodigoDot);
            Backend.Utils.Reportes.UtilidadesReportes.ConvertirDotAImagen("ArbolMerkle.dot");
            new Frontend.Reportes.VerReporte("ArbolMerkle.png");
        };
        vbox.PackStart(btnFacturas, false, false, 0);

        Button btnGrafo = new Button("Ver Relaciones Repuestos-Vehículos");
        btnGrafo.Clicked += delegate
        {
            string CodigoDot = Backend.Gestores.Estructuras.grafo.GenerarDot();
            Backend.Utils.Reportes.UtilidadesReportes.GenerarArchivoDot("GrafoNoDirigido",CodigoDot);
            Backend.Utils.Reportes.UtilidadesReportes.ConvertirDotAImagen("GrafoNoDirigido.dot");
            new Frontend.Reportes.VerReporte("GrafoNoDirigido.png");
        };
        vbox.PackStart(btnGrafo, false, false, 0);

        Button btnAtras = new Button("Atrás");
        btnAtras.Clicked += OnAtrasClicked;
        vbox.PackStart(btnAtras, false, false, 0);
        
        Add(vbox);
        ModifyBg(StateType.Normal, new Gdk.Color(0, 120, 0 )); // Color de fondo para la ventana
        
        // Evento para cerrar la ventana
        DeleteEvent += delegate { Application.Quit(); };
        
    }


   private void OnAtrasClicked(object sender, EventArgs e)
    {
        AMenu menu = new AMenu();
        menu.ShowAll();
        this.Destroy();
    }
}
}