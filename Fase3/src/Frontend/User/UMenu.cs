using Gtk;
using Backend.Estructuras.ArbolBinario;
using Backend.Estructuras.ArbolMerkle;

namespace Frontend.User
{
public class UMenu : Window
{
    public UMenu() : base("AutoGest Pro - Menu Usuario")
    {
        Backend.Gestores.Estructuras.entrada = Backend.Utils.TimeUtils.ObtenerHoraActual();

        
        SetDefaultSize(500, 500);
        SetPosition(WindowPosition.Center);

        VBox vbox = new VBox(false, 15);
        vbox.BorderWidth = 10;

        // Título
        var title = new Label("MENU USUARIO");
        title.ModifyFont(Pango.FontDescription.FromString("Sans Bold 18"));
        title.ModifyFg(StateType.Normal, new Gdk.Color(236, 240, 241)); // Color claro para el texto
        vbox.PackStart(title, false, false, 0);

        //Botones
        Button btnVerServicios = new Button("Ver Servicios");
        btnVerServicios.Clicked += OnVerServiciosClicked;
        vbox.PackStart(btnVerServicios, false, false, 0);

        Button btnVehiculos = new Button("Ver Vehiculos");
        btnVehiculos.Clicked += OnVerVehiculosClicked;
        vbox.PackStart(btnVehiculos, false, false, 0);

        Button btnVerFacturas = new Button("Ver Facturas");
        btnVerFacturas.Clicked  += OnVerFacturasClicked;
        vbox.PackStart(btnVerFacturas, false, false, 0);

        Button btnAtras = new Button("Atrás");
        btnAtras.Clicked += OnAtrasClicked;
        vbox.PackStart(btnAtras, false, false, 0);
        
        Add(vbox);
        ModifyBg(StateType.Normal, new Gdk.Color(3, 11, 89)); // Color de fondo para la ventana
        
        // Evento para cerrar la ventana
        DeleteEvent += delegate { Application.Quit(); };
        
    }

private void OnVerServiciosClicked(object sender, EventArgs e)
    {
        int idUsuario = Backend.Gestores.Estructuras.idUsuario;

            List<int> List_Ids_vehiculos = Backend.Gestores.Estructuras.ListaVehiculos.ListarVehiculos_Usuario(idUsuario);

            List<Nodo_Servicio> List_Servicios_Usuarios_InOrden = Backend.Gestores.Estructuras.arbolServicios.TablaInOrden_Vehiculos(List_Ids_vehiculos);
            List<Nodo_Servicio> List_Servicios_Usuarios_PreOrden = Backend.Gestores.Estructuras.arbolServicios.TablaPreOrden_Vehiculos(List_Ids_vehiculos);
            List<Nodo_Servicio> List_Servicios_Usuarios_PostOrden = Backend.Gestores.Estructuras.arbolServicios.TablaPostOrden_Vehiculos(List_Ids_vehiculos);

            VerServicios verServiciosWindow = new VerServicios(List_Servicios_Usuarios_InOrden, List_Servicios_Usuarios_PreOrden, List_Servicios_Usuarios_PostOrden);
            verServiciosWindow.ShowAll();
            this.Destroy();
    }

    private void OnVerVehiculosClicked(object sender, EventArgs e)
    {
        VerVehiculos verVehiculosWindow = new VerVehiculos();
        verVehiculosWindow.ShowAll();
        this.Destroy();
    }
    private void OnVerFacturasClicked(object sender, EventArgs e)
    {
        VerFacturas verFacturasWindow = new VerFacturas();
        verFacturasWindow.ShowAll();
        this.Destroy();
    }



   private void OnAtrasClicked(object sender, EventArgs e)
    {
        //Hora de cierre de sesións
            Backend.Gestores.Estructuras.salida = Backend.Utils.TimeUtils.ObtenerHoraActual();

            //Obtener valores
            string json_usuario = Backend.Gestores.Estructuras.usuarioActual;
            string json_entrada = Backend.Gestores.Estructuras.entrada;
            string json_salida = Backend.Gestores.Estructuras.salida;

            //Guardar en archivo JSON
            Backend.Utils.ReporteJSON.InsertarRegistro("registros", json_usuario, json_entrada, json_salida);

        Frontend.Login.Login login = new Frontend.Login.Login();
        login.ShowAll();
        this.Destroy();
    }
}
}