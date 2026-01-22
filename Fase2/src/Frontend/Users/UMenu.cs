using Gtk;
using Backend.Estructuras.ArbolBinario;
using Backend.Estructuras.ArbolB;

namespace Frontend.Users
{
public class UMenu : Window
{
    public UMenu() : base("AutoGest Pro - Menu")
    {
        Backend.Gestores.Estructuras.entrada = Backend.Utils.TimeUtils.ObtenerHoraActual();
        SetDefaultSize(500, 500);
        SetPosition(WindowPosition.Center);

        VBox vbox = new VBox(false, 15);
        vbox.BorderWidth = 20;

        // Título
        var title = new Label("USUARIO-MENU PRINCIPAL");
        title.ModifyFont(Pango.FontDescription.FromString("Sans Bold 18"));
        title.ModifyFg(StateType.Normal, new Gdk.Color(236, 240, 241)); // Color claro para el texto
        vbox.PackStart(title, false, false, 10);

        //Botones
        Button insertar = new Button("Insertar Vehículo");
        insertar.Clicked += OnInsertarClicked;
        vbox.PackStart(insertar, false, false, 0);

        Button servicios = new Button("Visualización de Servicios");
        servicios.Clicked += OnServiciosClicked;
        vbox.PackStart(servicios, false, false, 0);

        Button facturas = new Button("Visualización de Facturas");
        facturas.Clicked += OnFacturasClicked;
        vbox.PackStart(facturas, false, false, 0);

        Button pfacturas = new Button("Cancelar Facturas");
        pfacturas.Clicked += OnPFacturasClicked;
        vbox.PackStart(pfacturas, false, false, 0);

        Button btnSalir = new Button("Cerrar sesión");
        btnSalir.Clicked += OnSalirClicked;
        vbox.PackStart(btnSalir, false, false, 0);

        ModifyBg(StateType.Normal, new Gdk.Color(0, 120, 0 )); // Color de fondo para la ventana        
        Add(vbox);
        // Evento para cerrar la ventana
        DeleteEvent += delegate { Application.Quit(); };
    }
    // Eventos para los botones

    private void OnInsertarClicked(object sender, EventArgs e)
    {
        try{ 
        IngresarVehiculo plantilla = new IngresarVehiculo();
        plantilla.ShowAll();
        this.Destroy();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
            MessageDialog md = new MessageDialog(this, DialogFlags.DestroyWithParent, MessageType.Error, ButtonsType.Ok, "Error al cargar la ventana de ingreso de vehiculos.");
            md.Run();
            md.Destroy();
        }
    }
    private void OnServiciosClicked(object sender, EventArgs e)
    {
        try{
        int idUsuario = Backend.Gestores.Estructuras.idUsuario;

            List<int> List_Ids_vehiculos = Backend.Gestores.Estructuras.ListaDoble.ListarVehiculos_Usuario(idUsuario);

            List<Nodo_Servicio> List_Servicios_Usuarios_InOrden = Backend.Gestores.Estructuras.arbolServicios.TablaInOrden_Vehiculos(List_Ids_vehiculos);
            List<Nodo_Servicio> List_Servicios_Usuarios_PreOrden = Backend.Gestores.Estructuras.arbolServicios.TablaPreOrden_Vehiculos(List_Ids_vehiculos);
            List<Nodo_Servicio> List_Servicios_Usuarios_PostOrden = Backend.Gestores.Estructuras.arbolServicios.TablaPostOrden_Vehiculos(List_Ids_vehiculos);

            VerServicios verServiciosWindow = new VerServicios(List_Servicios_Usuarios_InOrden, List_Servicios_Usuarios_PreOrden, List_Servicios_Usuarios_PostOrden);
            verServiciosWindow.ShowAll();
            this.Destroy();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
            MessageDialog md = new MessageDialog(this, DialogFlags.DestroyWithParent, MessageType.Error, ButtonsType.Ok, "Error al cargar los servicios.");
            md.Run();
            md.Destroy();
        }
    }
    private void OnFacturasClicked(object sender, EventArgs e)
    {
        try{     

            int idUsuario = Backend.Gestores.Estructuras.idUsuario;
            List<int> List_Ids_vehiculos = Backend.Gestores.Estructuras.ListaDoble.ListarVehiculos_Usuario(idUsuario);
            List<int> Lista_Ids_Servicios = Backend.Gestores.Estructuras.arbolServicios.Servicios_Vehiculos(List_Ids_vehiculos);
            List<Factura> Lista_Facturas_Usuario = Backend.Gestores.Estructuras.arbolFacturas.ObtenerFacturasPorServicios(Lista_Ids_Servicios);

            VerFacturas plantilla = new VerFacturas(Lista_Facturas_Usuario);
            plantilla.ShowAll();
            this.Destroy();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
            MessageDialog md = new MessageDialog(this, DialogFlags.DestroyWithParent, MessageType.Error, ButtonsType.Ok, "Error al cargar la ventana de visualización de repuestos.");
            md.Run();
            md.Destroy();
        }
    }

    private void OnPFacturasClicked(object sender, EventArgs e)
    {
        try{
        PFacturas plantilla = new PFacturas();
        plantilla.ShowAll();
        this.Destroy();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
            MessageDialog md = new MessageDialog(this, DialogFlags.DestroyWithParent, MessageType.Error, ButtonsType.Ok, "Error al cargar la ventana de cancelación de facturas.");
            md.Run();
            md.Destroy();
        }
    }

    private void OnSalirClicked(object sender, EventArgs e)
    {
        try{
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
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
            MessageDialog md = new MessageDialog(this, DialogFlags.DestroyWithParent, MessageType.Error, ButtonsType.Ok, "Error al cerrar sesión.");
            md.Run();
            md.Destroy();
        }
    }
}
}