using Gtk;
namespace Frontend.Users
{
public class IngresarVehiculo : Window
{
        private Entry entryId;
        private Entry entryMarca;
        private Entry entryModelo;
        private Entry entryPlaca;

    public IngresarVehiculo() : base("AutoGest Pro - Registrar Vehículo")
    {
        
        SetDefaultSize(500, 500);
        SetPosition(WindowPosition.Center);

        VBox vbox = new VBox(false, 15);
        vbox.BorderWidth = 10;

       
        // Título
        var title = new Label("REGISTRAR VEHÍCULO");
        title.ModifyFont(Pango.FontDescription.FromString("Sans Bold 18"));
        title.ModifyFg(StateType.Normal, new Gdk.Color(236, 240, 241)); // Color claro para el texto
        vbox.PackStart(title, false, false, 0);
        
        // Etiquetas alineadas a la izquierda    
        Table tablaCampos = new Table(5, 4, true);
        vbox.PackStart(tablaCampos, false, false, 0);
        
        var lblId = new Label("Id:");
        lblId.ModifyFont(Pango.FontDescription.FromString("Sans 14"));
        lblId.ModifyFg(StateType.Normal, new Gdk.Color(255, 255, 255));
        tablaCampos.Attach(lblId, 0, 2, 0, 1, AttachOptions.Fill, AttachOptions.Fill, 5, 5);     

        var lblApellido = new Label("Marca:");
        lblApellido.ModifyFont(Pango.FontDescription.FromString("Sans 14"));
        lblApellido.ModifyFg(StateType.Normal, new Gdk.Color(255, 255, 255));
        tablaCampos.Attach(lblApellido, 0, 2, 1, 2, AttachOptions.Fill, AttachOptions.Fill, 5, 5);
        
        var lblVehiculos = new Label("Modelo:");
        lblVehiculos.ModifyFont(Pango.FontDescription.FromString("Sans 14"));
        lblVehiculos.ModifyFg(StateType.Normal, new Gdk.Color(255, 255, 255));
        tablaCampos.Attach(lblVehiculos, 0, 2, 2, 3, AttachOptions.Fill, AttachOptions.Fill, 5, 5);
    
        var lblPlaca = new Label("Placa:");
        lblPlaca.ModifyFont(Pango.FontDescription.FromString("Sans 14"));
        lblPlaca.ModifyFg(StateType.Normal, new Gdk.Color(255, 255, 255));
        tablaCampos.Attach(lblPlaca, 0, 2, 3, 4, AttachOptions.Fill, AttachOptions.Fill, 5, 5);
    
        // Campos de entrada
        entryId = new Entry();
        tablaCampos.Attach(entryId, 2, 4, 0, 1, AttachOptions.Fill, AttachOptions.Fill, 5, 5);
            
        entryMarca = new Entry();
        tablaCampos.Attach(entryMarca, 2, 4, 1, 2, AttachOptions.Fill, AttachOptions.Fill, 5, 5);
        
        entryModelo = new Entry();
        tablaCampos.Attach(entryModelo, 2, 4, 2, 3, AttachOptions.Fill, AttachOptions.Fill, 5, 5);
        
        entryPlaca = new Entry();
        tablaCampos.Attach(entryPlaca, 2, 4, 3, 4, AttachOptions.Fill, AttachOptions.Fill, 5, 5);

       
        // Botones
        Button guardar = new Button("Guardar");
        guardar.Clicked += OnGuardarClicked;
        guardar.WidthRequest = 50;
        tablaCampos.Attach(guardar, 0, 2, 6, 7, AttachOptions.Fill, AttachOptions.Fill, 5, 5);
        
        Button btnAtras = new Button("Atrás");
        btnAtras.Clicked += OnAtrasClicked;
        tablaCampos.Attach(btnAtras,2, 4, 6, 7, AttachOptions.Fill, AttachOptions.Fill, 5, 5);
        
        Add(vbox);
        ModifyBg(StateType.Normal, new Gdk.Color(0, 120, 0 )); // Color de fondo para la ventana
        
        // Evento para cerrar la ventana
        DeleteEvent += delegate { Application.Quit(); };
        
    }

    private void OnGuardarClicked(object sender, EventArgs e)
    {
        try{
        if (entryId.Text == "" || entryMarca.Text == "" || entryModelo.Text == "" || entryPlaca.Text == "")
        {
            MessageDialog md = new MessageDialog(this, DialogFlags.DestroyWithParent, MessageType.Error, ButtonsType.Close, "Todos los campos son requeridos");
            md.Run();
            md.Destroy();
            return;
        }
        else
        {
            int idCarro = Backend.Gestores.Estructuras.ListaDoble.BuscarId(Convert.ToInt32(entryId.Text));
            int idU = Backend.Gestores.Estructuras.idUsuario;
            if(idCarro == 1)
            {
                MessageDialog md = new MessageDialog(this, DialogFlags.DestroyWithParent, MessageType.Error, ButtonsType.Close, "Ingrese otro ID, ya existe un vehículo con ese ID");
                md.Run();
                md.Destroy();
                return;
            }
            else
            {

            Backend.Gestores.Estructuras.ListaDoble.Insertar(Convert.ToInt32(entryId.Text),  idU, entryMarca.Text, entryModelo.Text, entryPlaca.Text);
            entryId.Text = "";
            entryMarca.Text = "";
            entryModelo.Text = "";
            entryPlaca.Text = "";
            MessageDialog md = new MessageDialog(this, DialogFlags.DestroyWithParent, MessageType.Info, ButtonsType.Close, "Vehiculo guardado con éxito");
            md.Run();
            md.Destroy();
        }
    }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
            MessageDialog md = new MessageDialog(this, DialogFlags.DestroyWithParent, MessageType.Error, ButtonsType.Close, "Error al guardar el vehículo");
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
            MessageDialog md = new MessageDialog(this, DialogFlags.DestroyWithParent, MessageType.Error, ButtonsType.Close, "Error al cargar la ventana de menú");
            md.Run();
            md.Destroy();
        }
    }
}
}