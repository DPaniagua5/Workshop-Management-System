using Gtk;
using Backend.Estructuras.ArbolB;

namespace Frontend.Users
{
public class PFacturas : Window
{
        private Entry entryId;
        private Entry entryOrden;
        private Entry entryTotal;
    public PFacturas() : base("AutoGest Pro - Pagar Factura")
    {
        
        SetDefaultSize(500, 500);
        SetPosition(WindowPosition.Center);

        VBox vbox = new VBox(false, 15);
        vbox.BorderWidth = 10;

        // Título
        var title = new Label("PAGAR FACTURA");
        title.ModifyFont(Pango.FontDescription.FromString("Sans Bold 18"));
        title.ModifyFg(StateType.Normal, new Gdk.Color(236, 240, 241)); // Color claro para el texto
        vbox.PackStart(title, false, false, 0);

        // Etiquetas alineadas a la izquierda    
        Table tablaCampos = new Table(3, 4, true);
        vbox.PackStart(tablaCampos, false, false, 0);
        
        var lblId = new Label("Id:");
        lblId.ModifyFont(Pango.FontDescription.FromString("Sans 14"));
        lblId.ModifyFg(StateType.Normal, new Gdk.Color(255, 255, 255));
        tablaCampos.Attach(lblId, 0, 2, 0, 1, AttachOptions.Fill, AttachOptions.Fill, 5, 5);     

        var lblApellido = new Label("Orden:");
        lblApellido.ModifyFont(Pango.FontDescription.FromString("Sans 14"));
        lblApellido.ModifyFg(StateType.Normal, new Gdk.Color(255, 255, 255));
        tablaCampos.Attach(lblApellido, 0, 2, 1, 2, AttachOptions.Fill, AttachOptions.Fill, 5, 5);
        
        var lblVehiculos = new Label("Total:");
        lblVehiculos.ModifyFont(Pango.FontDescription.FromString("Sans 14"));
        lblVehiculos.ModifyFg(StateType.Normal, new Gdk.Color(255, 255, 255));
        tablaCampos.Attach(lblVehiculos, 0, 2, 2, 3, AttachOptions.Fill, AttachOptions.Fill, 5, 5);
    
        entryId = new Entry();
        tablaCampos.Attach(entryId, 2, 4, 0, 1, AttachOptions.Fill, AttachOptions.Fill, 5, 5);
            
        entryOrden = new Entry();
        tablaCampos.Attach(entryOrden, 2, 4, 1, 2, AttachOptions.Fill, AttachOptions.Fill, 5, 5);
        
        entryTotal = new Entry();
        tablaCampos.Attach(entryTotal, 2, 4, 2, 3, AttachOptions.Fill, AttachOptions.Fill, 5, 5);


        //Botones
        Button btnBuscar = new Button("Buscar");
        btnBuscar.Clicked += OnBuscarClicked;
        vbox.PackStart(btnBuscar, false, false, 0);

        Button btnPagar = new Button("Pagar");
        btnPagar.Clicked += OnPagarClicked;
        vbox.PackStart(btnPagar, false, false, 0);

        Button btnAtras = new Button("Atrás");
        btnAtras.Clicked += OnAtrasClicked;
        vbox.PackStart(btnAtras, false, false, 0);
        
        Add(vbox);
        ModifyBg(StateType.Normal, new Gdk.Color(0, 120, 0 )); // Color de fondo para la ventana
        
        // Evento para cerrar la ventana
        DeleteEvent += delegate { Application.Quit(); };
        
    }
private void OnBuscarClicked(object sender, EventArgs e)
    {
        try{
        if (int.TryParse(entryId.Text, out int id))
            {
                Factura factura = Backend.Gestores.Estructuras.arbolFacturas.Buscar(id);
                
                if (factura != null)
                {
                    int idUsuario = Backend.Gestores.Estructuras.idUsuario;
                    List<int> List_Ids_vehiculos = Backend.Gestores.Estructuras.ListaDoble.ListarVehiculos_Usuario(idUsuario);
                    List<int> Lista_Ids_Servicios = Backend.Gestores.Estructuras.arbolServicios.Servicios_Vehiculos(List_Ids_vehiculos);
                    List<Factura> Lista_Facturas_Usuario = Backend.Gestores.Estructuras.arbolFacturas.ObtenerFacturasPorServicios(Lista_Ids_Servicios);
                    List<int> Ids_Facturas_Usuario = Lista_Facturas_Usuario.Select(f => f.Id).ToList();

                    if (Ids_Facturas_Usuario.Contains(id))
                    {
                        entryOrden.Text = factura.Id_Servicio.ToString();
                        entryTotal.Text = factura.Total.ToString();
                        //infoLabel.Text = $"ID: {factura.Id}, Servicio: {factura.Id_Servicio}, Total: {factura.Total}";
                        
                    }
                    else
                    {
                        MessageDialog md = new MessageDialog(this, DialogFlags.DestroyWithParent, MessageType.Error, ButtonsType.Ok, "No tienes acceso a esta factura.");
                        md.Run();
                        md.Destroy();

                    }
                }
                else
                {
                    MessageDialog md = new MessageDialog(this, DialogFlags.DestroyWithParent, MessageType.Error, ButtonsType.Ok, "Factura no encontrada.");
                    md.Run();
                    md.Destroy();
                }
            }
            else
            {
                MessageDialog md = new MessageDialog(this, DialogFlags.DestroyWithParent, MessageType.Error, ButtonsType.Ok, "ID inválido.");
                md.Run();
                md.Destroy();
            }

        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
            MessageDialog md = new MessageDialog(this, DialogFlags.DestroyWithParent, MessageType.Error, ButtonsType.Ok, "Error al buscar la factura.");
            md.Run();
            md.Destroy();
        }
    }
private void OnPagarClicked(object sender, EventArgs e)
    {
        try{
        
        if (int.TryParse(entryId.Text, out int id))
            {
                int idUsuario = Backend.Gestores.Estructuras.idUsuario;
                List<int> List_Ids_vehiculos = Backend.Gestores.Estructuras.ListaDoble.ListarVehiculos_Usuario(idUsuario);
                List<int> Lista_Ids_Servicios = Backend.Gestores.Estructuras.arbolServicios.Servicios_Vehiculos(List_Ids_vehiculos);
                List<Factura> Lista_Facturas_Usuario = Backend.Gestores.Estructuras.arbolFacturas.ObtenerFacturasPorServicios(Lista_Ids_Servicios);
                
                List<int> Ids_Facturas_Usuario = Lista_Facturas_Usuario.Select(f => f.Id).ToList();

                if (Ids_Facturas_Usuario.Contains(id))
                {
                    Backend.Gestores.Estructuras.arbolFacturas.Eliminar(id);

                    MessageDialog md = new MessageDialog(this, DialogFlags.DestroyWithParent, MessageType.Info, ButtonsType.Ok, "Factura pagada con éxito.");
                    md.Run();
                    md.Destroy();

                    entryId.Text = "";
                    entryOrden.Text = "";
                    entryTotal.Text = "";
                }
                else
                {
                    MessageDialog md = new MessageDialog(this, DialogFlags.DestroyWithParent, MessageType.Error, ButtonsType.Ok, "No tienes acceso a esta factura.");
                    md.Run();
                    md.Destroy();
                }
            }
            else
            {
                MessageDialog md = new MessageDialog(this, DialogFlags.DestroyWithParent, MessageType.Error, ButtonsType.Ok, "ID inválido.");
                md.Run();
                md.Destroy();
            }

        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
            MessageDialog md = new MessageDialog(this, DialogFlags.DestroyWithParent, MessageType.Error, ButtonsType.Ok, "Error al pagar la factura.");
            md.Run();
            md.Destroy();
        }
    }

   private void OnAtrasClicked(object sender, EventArgs e)
    {
        try{
        UMenu menu = new UMenu();
        menu.ShowAll();
        this.Destroy();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);

        }
    }
}
}