using Gtk;
namespace Frontend.Admin
{
public class GestionVehiculos : Window
{   
    private Entry entryId;
        private Entry entryIdUsuario;
        private Entry entryMarca;
        private Entry entryModelo;
        private Entry entryPlaca;
    public GestionVehiculos() : base("AutoGest Pro - Gestion de Vehiculos")
    {
        
        SetDefaultSize(500, 500);
        SetPosition(WindowPosition.Center);

        VBox vbox = new VBox(false, 15);
        vbox.BorderWidth = 10;

        // Título
        var title = new Label("GESTIÓN DE VEHICULOS");
        title.ModifyFont(Pango.FontDescription.FromString("Sans Bold 18"));
        title.ModifyFg(StateType.Normal, new Gdk.Color(236, 240, 241)); // Color claro para el texto
        vbox.PackStart(title, false, false, 0);

        Table tablaCampos = new Table(10, 4, true);
        vbox.PackStart(tablaCampos, false, false, 0);

        // Etiquetas alineadas a la izquierda    
        var lblId = new Label("Id:");
        lblId.ModifyFont(Pango.FontDescription.FromString("Sans 14"));
        lblId.ModifyFg(StateType.Normal, new Gdk.Color(255, 255, 255));
        tablaCampos.Attach(lblId, 0, 2, 0, 1, AttachOptions.Fill, AttachOptions.Fill, 5, 5);

        var lblNombre = new Label("Id Usuario:");
        lblNombre.ModifyFont(Pango.FontDescription.FromString("Sans 14"));
        lblNombre.ModifyFg(StateType.Normal, new Gdk.Color(255, 255, 255));
        tablaCampos.Attach(lblNombre, 0, 2, 1, 2, AttachOptions.Fill, AttachOptions.Fill, 5, 5);
        

        var lblApellido = new Label("Marca:");
        lblApellido.ModifyFont(Pango.FontDescription.FromString("Sans 14"));
        lblApellido.ModifyFg(StateType.Normal, new Gdk.Color(255, 255, 255));
        tablaCampos.Attach(lblApellido, 0, 2, 2, 3, AttachOptions.Fill, AttachOptions.Fill, 5, 5);
        
        var lblVehiculos = new Label("Modelo:");
        lblVehiculos.ModifyFont(Pango.FontDescription.FromString("Sans 14"));
        lblVehiculos.ModifyFg(StateType.Normal, new Gdk.Color(255, 255, 255));
        tablaCampos.Attach(lblVehiculos, 0, 2, 3, 4, AttachOptions.Fill, AttachOptions.Fill, 5, 5);
    
        var lblPlaca = new Label("Placa:");
        lblPlaca.ModifyFont(Pango.FontDescription.FromString("Sans 14"));
        lblPlaca.ModifyFg(StateType.Normal, new Gdk.Color(255, 255, 255));
        tablaCampos.Attach(lblPlaca, 0, 2, 4, 5, AttachOptions.Fill, AttachOptions.Fill, 5, 5);
    
        // Campos de entrada
        entryId = new Entry();
        tablaCampos.Attach(entryId, 2, 4, 0, 1, AttachOptions.Fill, AttachOptions.Fill, 5, 5);
            
        entryIdUsuario = new Entry();
        entryIdUsuario.Sensitive = false;
        tablaCampos.Attach(entryIdUsuario, 2, 4, 1, 2, AttachOptions.Fill, AttachOptions.Fill, 5, 5);
            
        entryMarca = new Entry();
        entryMarca.Sensitive = false;
        tablaCampos.Attach(entryMarca, 2, 4, 2, 3, AttachOptions.Fill, AttachOptions.Fill, 5, 5);
        
        entryModelo = new Entry();
        entryModelo.Sensitive = false;
        tablaCampos.Attach(entryModelo, 2, 4, 3, 4, AttachOptions.Fill, AttachOptions.Fill, 5, 5);
        
        entryPlaca = new Entry();
        entryPlaca.Sensitive = false;
        tablaCampos.Attach(entryPlaca, 2, 4, 4, 5, AttachOptions.Fill, AttachOptions.Fill, 5, 5);

       
        // Botones
        Button mostrar = new Button("Mostrar");
        mostrar.Clicked += OnMostrarClicked;
        mostrar.WidthRequest = 50;
        tablaCampos.Attach(mostrar, 1, 2, 9, 10, AttachOptions.Fill, AttachOptions.Fill, 5, 5);
        
        Button editar = new Button("Ver Vehiculos");
        editar.Clicked += OnEditarClicked;
        editar.WidthRequest = 50;
        tablaCampos.Attach(editar, 2, 3, 9, 10, AttachOptions.Fill, AttachOptions.Fill, 5, 5);

        Button eliminar = new Button("Eliminar");
        eliminar.Clicked += OnEliminarClicked;
        eliminar.WidthRequest = 50;
        tablaCampos.Attach(eliminar, 3, 4, 9, 10, AttachOptions.Fill, AttachOptions.Fill, 5, 5);

        
        Button btnAtras = new Button("Atrás");
        btnAtras.Clicked += OnAtrasClicked;
        vbox.PackStart(btnAtras, false, false, 0);
        
        Add(vbox);
        ModifyBg(StateType.Normal, new Gdk.Color(3, 11, 89 )); // Color de fondo para la ventana
        
        // Evento para cerrar la ventana
        DeleteEvent += delegate { Application.Quit(); };
        
    }
    //Eventos
    private void OnMostrarClicked(object sender, EventArgs e)
    {
        try{
        string txtId = entryId.Text;

        if (txtId == "")
        {
            MessageDialog md = new MessageDialog(this, DialogFlags.DestroyWithParent, MessageType.Error, ButtonsType.Close, "Debe ingresar un ID");
            md.Run();
            md.Destroy();
            return;
        }
        else
        {
            string resp = Backend.Gestores.Estructuras.ListaDoble.VehiculosId(Convert.ToInt32(txtId));
            if (resp == "")
            {
                MessageDialog md = new MessageDialog(this, DialogFlags.DestroyWithParent, MessageType.Error, ButtonsType.Close, "No se encontró el ID");
                md.Run();
                md.Destroy();
                return;
            }
            else
            {
                    string respV = Backend.Gestores.Estructuras.ListaDoble.VehiculosId(int.Parse(txtId));    
                    string[] data = respV.Split(',');
                    
                    entryIdUsuario.Text = data[0];
                    entryMarca.Text = data[1];
                    entryModelo.Text = data[2];
                    string placa = data[3].Substring(0, data[3].Length - 1);
                    entryPlaca.Text = placa;
                    
                    entryIdUsuario.Sensitive = true;
                    entryMarca.Sensitive = true;
                    entryModelo.Sensitive = true;
                    entryPlaca.Sensitive = true;
                    }
        }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
            MessageDialog md = new MessageDialog(this, DialogFlags.DestroyWithParent, MessageType.Error, ButtonsType.Close, "Error al mostrar el vehículo");
            md.Run();
            md.Destroy();
        }
    }
    private void OnEditarClicked(object sender, EventArgs e)
    {
        try{
        string CodigoDot = Backend.Gestores.Estructuras.ListaDoble.GenerarGraphviz();
        Backend.Utils.Reportes.UtilidadesReportes.GenerarArchivoDot("ListaDoble",CodigoDot);
        Backend.Utils.Reportes.UtilidadesReportes.ConvertirDotAImagen("ListaDoble.dot");
        new Frontend.Reportes.VerReporte("ListaDoble.png");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
            MessageDialog md = new MessageDialog(this, DialogFlags.DestroyWithParent, MessageType.Error, ButtonsType.Ok, "Error al cargar la ventana de ingreso de vehiculos.");
            md.Run();
            md.Destroy();
        }

    }


private void OnEliminarClicked(object sender, EventArgs e)
    {
        try{
        string txtId = entryId.Text;

        if (txtId == "")
        {
            MessageDialog md = new MessageDialog(this, DialogFlags.DestroyWithParent, MessageType.Error, ButtonsType.Close, "Debe ingresar un ID");
            md.Run();
            md.Destroy();
            return;
        }
        else
        {
            int resp = Backend.Gestores.Estructuras.ListaDoble.BuscarId(Convert.ToInt32(txtId));
            if (resp == 0)
            {
                MessageDialog md = new MessageDialog(this, DialogFlags.DestroyWithParent, MessageType.Error, ButtonsType.Close, "No se encontró el ID");
                md.Run();
                md.Destroy();
                return;
            }
            else if (resp == 1)
            {
                Backend.Gestores.Estructuras.ListaDoble.Eliminar(Convert.ToInt32(txtId));
                MessageDialog md = new MessageDialog(this, DialogFlags.DestroyWithParent, MessageType.Info, ButtonsType.Close, "Vehiculo eliminado");
                md.Run();
                md.Destroy();
                Actualizar();
            }
        }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
            MessageDialog md = new MessageDialog(this, DialogFlags.DestroyWithParent, MessageType.Error, ButtonsType.Close, "Error al eliminar el vehículo");
            md.Run();
            md.Destroy();
        }
    }
    private void Actualizar()
    {
        try { 
        string id, idU, marca, modelo, placa;
        id = "";
        idU ="";
        marca = "";
        modelo = "";
        placa = "";

        entryId.Text = id;
        entryIdUsuario.Text = idU;
        entryMarca.Text = marca;
        entryModelo.Text = modelo;
        entryPlaca.Text = placa;

        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
            MessageDialog md = new MessageDialog(this, DialogFlags.DestroyWithParent, MessageType.Error, ButtonsType.Close, "Error al actualizar los campos");
            md.Run();
            md.Destroy();
        }    
    }
    private void OnAtrasClicked(object sender, EventArgs e)
    {
        try{
        AMenu menu = new AMenu();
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