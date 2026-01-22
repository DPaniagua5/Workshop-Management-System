using Gtk;
namespace Frontend.Admin
{
public class AgregarServicios : Window
{
    private ComboBoxText comboBox;

    private Entry EntryId;
    private Entry EntryIdRepuesto;
    private Entry EntryIdVehiculo;
    private Entry EntryDetalles;
    private Entry EntryCosto;

    public AgregarServicios() : base("AutoGest Pro - Crear Servicio")
    {
        
        SetDefaultSize(500, 500);
        SetPosition(WindowPosition.Center);

        VBox vbox = new VBox(false, 15);
        vbox.BorderWidth = 10;

        // Título
        var title = new Label("CREAR SERVICIO");
        title.ModifyFont(Pango.FontDescription.FromString("Sans Bold 18"));
        title.ModifyFg(StateType.Normal, new Gdk.Color(236, 240, 241)); // Color claro para el texto
        vbox.PackStart(title, false, false, 0);

        
        var Id = new Label("ID:");
        Id.ModifyFont(Pango.FontDescription.FromString("Sans 12"));
        Id.ModifyFg(StateType.Normal, new Gdk.Color(255, 255, 255));
        vbox.PackStart(Id, false, false, 0);
        EntryId = new Entry();
        vbox.PackStart(EntryId, false, false, 0);

        var IdRep = new Label("Id Repuesto:");
        IdRep.ModifyFont(Pango.FontDescription.FromString("Sans 12"));
        IdRep.ModifyFg(StateType.Normal, new Gdk.Color(255, 255, 255));
        vbox.PackStart(IdRep, false, false, 0);
        EntryIdRepuesto = new Entry();
        vbox.PackStart(EntryIdRepuesto, false, false, 0);
        
        var IdV = new Label("Id Vehiculo:");
        IdV.ModifyFont(Pango.FontDescription.FromString("Sans 12"));
        IdV.ModifyFg(StateType.Normal, new Gdk.Color(255, 255, 255));
        vbox.PackStart(IdV, false, false, 0);
        EntryIdVehiculo = new Entry();
        vbox.PackStart(EntryIdVehiculo, false, false, 0);

        var detalles = new Label("Detalles:");
        detalles.ModifyFont(Pango.FontDescription.FromString("Sans 12"));
        detalles.ModifyFg(StateType.Normal, new Gdk.Color(255, 255, 255));
        vbox.PackStart(detalles, false, false, 0);
        EntryDetalles = new Entry();
        vbox.PackStart(EntryDetalles, false, false, 0);

        var costo = new Label("Costo:");
        costo.ModifyFont(Pango.FontDescription.FromString("Sans 12"));
        costo.ModifyFg(StateType.Normal, new Gdk.Color(255, 255, 255));
        vbox.PackStart(costo, false, false, 0);
        EntryCosto = new Entry();
        vbox.PackStart(EntryCosto, false, false, 0);

        var pago = new Label("Tipo de pago:");
        pago.ModifyFont(Pango.FontDescription.FromString("Sans 12"));
        pago.ModifyFg(StateType.Normal, new Gdk.Color(255, 255, 255));
        vbox.PackStart(pago, false, false, 0);
        
         // ComboBox
        comboBox = new ComboBoxText();

        // Agregar elementos a la lista
        comboBox.AppendText("Transferencia");
        comboBox.AppendText("Efectivo");
        comboBox.AppendText("Tarjeta");

        vbox.PackStart(comboBox, false, false, 0);

        //Botones
        Button btnAgregar = new Button("Agregar Servicio");
        btnAgregar.Clicked += OnAServicioClicked;
        vbox.PackStart(btnAgregar, false, false, 0);

        Button btnAtras = new Button("Atrás");
        btnAtras.Clicked += OnAtrasClicked;
        vbox.PackStart(btnAtras, false, false, 0);
        
        Add(vbox);
        ModifyBg(StateType.Normal, new Gdk.Color(0, 120, 0 )); // Color de fondo para la ventana
        
        // Evento para cerrar la ventana
        DeleteEvent += delegate { Application.Quit(); };
        
    }

    private void OnAServicioClicked(object sender, EventArgs e)
    {
        string id = EntryId.Text;
        string idRepuesto = EntryIdRepuesto.Text;
        string idVehiculo = EntryIdVehiculo.Text;
        string detalles = EntryDetalles.Text;
        string costo = EntryCosto.Text;
        string selectedItem = comboBox.ActiveText;

        if (id == "" || idRepuesto == "" || idVehiculo == "" || detalles == "" || costo == "" )
        {
            MessageDialog dialog = new MessageDialog(this, DialogFlags.Modal, MessageType.Error, ButtonsType.Ok, "Por favor complete todos los campos.");
            dialog.Run();
            dialog.Destroy();
            return;
        }
        else{
            string respS = Backend.Gestores.Estructuras.arbolServicios.Buscar(Convert.ToInt32(id));
            bool respV = Backend.Gestores.Estructuras.ListaVehiculos.ExisteVehiculo(Convert.ToInt32(idVehiculo));
            string respR = Backend.Gestores.Estructuras.arbolRepuestos.Buscar(Convert.ToInt32(idRepuesto));
            if(respS == "true")
            {
                MessageDialog dialog = new MessageDialog(this, DialogFlags.Modal, MessageType.Error, ButtonsType.Ok, $"El servicio con ID: {id} ya existe.");
                dialog.Run();
                dialog.Destroy();
                return;
            }
            else if(respV == false)
            {
                MessageDialog dialog = new MessageDialog(this, DialogFlags.Modal, MessageType.Error, ButtonsType.Ok, $"El vehiculo con ID: {idVehiculo} no existe.");
                dialog.Run();
                dialog.Destroy();
                return;
            }
            else if(respR == "0")
            {
                MessageDialog dialog = new MessageDialog(this, DialogFlags.Modal, MessageType.Error, ButtonsType.Ok, $"El repuesto con ID: {idRepuesto} no existe.");
                dialog.Run();
                dialog.Destroy();
                return;
            }
            else{
            Backend.Gestores.Estructuras.arbolServicios.Insertar(Convert.ToInt32(id), Convert.ToInt32(idRepuesto), Convert.ToInt32(idVehiculo), detalles, Convert.ToDouble(costo));
            //GRAFO NO DIRIGiDO
            Backend.Gestores.Estructuras.grafo.Insertar("V"+idVehiculo.ToString(), "R"+idRepuesto.ToString());
            // FACTURAS
            double total = Backend.Gestores.Estructuras.arbolRepuestos.BuscarCosto(Convert.ToInt32(idRepuesto)) + Convert.ToDouble(costo);
        
            Backend.Gestores.Estructuras.arbolFacturas.Insert(Convert.ToInt32(id), Convert.ToInt32(id), total, DateTime.Now.ToString("dd-MM-yyyy"), selectedItem);
                        

            // Mensaje de éxito
            MessageDialog dialog = new MessageDialog(this, DialogFlags.Modal, MessageType.Info, ButtonsType.Ok, "Servicio agregado exitosamente.");
            dialog.Run();
            dialog.Destroy();

            EntryId.Text = "";
            EntryIdRepuesto.Text = "";
            EntryIdVehiculo.Text = "";
            EntryDetalles.Text = "";
            EntryCosto.Text = "";
            }
        }
    }
   private void OnAtrasClicked(object sender, EventArgs e)
    {
        AMenu menu = new AMenu();
        menu.ShowAll();
        this.Destroy();
    }
}
}