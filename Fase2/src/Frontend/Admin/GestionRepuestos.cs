using Gtk;
namespace Frontend.Admin
{
public class GestionRepuestos : Window
{
    private Entry entryId;
        private Entry entryRepuesto;
        private Entry entryDetalles;
        private Entry entryCosto;
    public GestionRepuestos() : base("AutoGest Pro - Actualizar Repuestos")
    {
        
        SetDefaultSize(500, 500);
        SetPosition(WindowPosition.Center);

        VBox vbox = new VBox(false, 15);
        vbox.BorderWidth = 10;

        // Título
        var title = new Label("ACTUALIZAR REPUESTOS");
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

        var lblNombre = new Label("Repuesto:");
        lblNombre.ModifyFont(Pango.FontDescription.FromString("Sans 14"));
        lblNombre.ModifyFg(StateType.Normal, new Gdk.Color(255, 255, 255));
        tablaCampos.Attach(lblNombre, 0, 2, 1, 2, AttachOptions.Fill, AttachOptions.Fill, 5, 5);
        

        var lblApellido = new Label("Detalles:");
        lblApellido.ModifyFont(Pango.FontDescription.FromString("Sans 14"));
        lblApellido.ModifyFg(StateType.Normal, new Gdk.Color(255, 255, 255));
        tablaCampos.Attach(lblApellido, 0, 2, 2, 3, AttachOptions.Fill, AttachOptions.Fill, 5, 5);
        
        var lblVehiculos = new Label("Costo:");
        lblVehiculos.ModifyFont(Pango.FontDescription.FromString("Sans 14"));
        lblVehiculos.ModifyFg(StateType.Normal, new Gdk.Color(255, 255, 255));
        tablaCampos.Attach(lblVehiculos, 0, 2, 3, 4, AttachOptions.Fill, AttachOptions.Fill, 5, 5);
    

        // Campos de entrada
        entryId = new Entry();
        tablaCampos.Attach(entryId, 2, 4, 0, 1, AttachOptions.Fill, AttachOptions.Fill, 5, 5);
            
        entryRepuesto = new Entry();
        entryRepuesto.Sensitive = false;
        tablaCampos.Attach(entryRepuesto, 2, 4, 1, 2, AttachOptions.Fill, AttachOptions.Fill, 5, 5);
            
        entryDetalles = new Entry();
        entryDetalles.Sensitive = false;
        tablaCampos.Attach(entryDetalles, 2, 4, 2, 3, AttachOptions.Fill, AttachOptions.Fill, 5, 5);
        
        entryCosto = new Entry();
        entryCosto.Sensitive = false;
        tablaCampos.Attach(entryCosto, 2, 4, 3, 4, AttachOptions.Fill, AttachOptions.Fill, 5, 5);
        
        // Botones
        Button buscar = new Button("Buscar");
        buscar.Clicked += OnBuscarClicked;
        buscar.WidthRequest = 50;
        tablaCampos.Attach(buscar, 0, 1, 7, 8, AttachOptions.Fill, AttachOptions.Fill, 5, 5);
        
        Button editar = new Button("Actualizar");
        editar.Clicked += OnEditarClicked;
        editar.WidthRequest = 50;
        tablaCampos.Attach(editar, 1, 2, 7, 8, AttachOptions.Fill, AttachOptions.Fill, 5, 5);


        Button mostrar = new Button("Ver reportes");
        mostrar.Clicked += OnMostrarClicked;
        mostrar.WidthRequest = 50;
        tablaCampos.Attach(mostrar, 2, 3, 7, 8, AttachOptions.Fill, AttachOptions.Fill, 5, 5);

        Button Tablas = new Button ("Ver Repuestos");
        Tablas.Clicked += OnVerRepuestosClicked;
        Tablas.WidthRequest = 50;
        tablaCampos.Attach(Tablas, 3, 4, 7, 8, AttachOptions.Fill, AttachOptions.Fill, 5, 5);


        Button btnAtras = new Button("Atrás");
        btnAtras.Clicked += OnAtrasClicked;
        vbox.PackStart(btnAtras, false, false, 0);
        
        Add(vbox);
        ModifyBg(StateType.Normal, new Gdk.Color(3, 11, 89 )); // Color de fondo para la ventana
        
        // Evento para cerrar la ventana
        DeleteEvent += delegate { Application.Quit(); };
        
    }

    private void OnMostrarClicked(object sender, EventArgs e)
    {
        try{
        string CodigoDot = Backend.Gestores.Estructuras.arbolRepuestos.GraficarGraphviz();
        Backend.Utils.Reportes.UtilidadesReportes.GenerarArchivoDot("ArbolAVL",CodigoDot);
        Backend.Utils.Reportes.UtilidadesReportes.ConvertirDotAImagen("ArbolAVL.dot");
        new Frontend.Reportes.VerReporte("ArbolAVL.png");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
            MessageDialog md = new MessageDialog(this, DialogFlags.DestroyWithParent, MessageType.Error, ButtonsType.Ok, "Error al cargar la ventana de ver repuestos.");
            md.Run();
            md.Destroy();
        }
    }
    private void OnBuscarClicked(object sender, EventArgs e)
    {
        try{
        int Id = Convert.ToInt32(entryId.Text);
        string resp = Backend.Gestores.Estructuras.arbolRepuestos.Buscar(Id);
        if (resp == "0")
        {
            MessageDialog md = new MessageDialog(this, DialogFlags.DestroyWithParent, MessageType.Error, ButtonsType.Ok, "No se encontró el repuesto.");
            md.Run();
            md.Destroy();
            entryId.Text = "";
            entryRepuesto.Text = "";
            entryDetalles.Text = "";
            entryCosto.Text = "";
            entryRepuesto.Sensitive = false;
            entryDetalles.Sensitive = false;
            entryCosto.Sensitive = false;
            
        }
        else
        {
            string[] partes = resp.Split(',');
            entryRepuesto.Text = partes[1];
            entryDetalles.Text = partes[2];
            entryCosto.Text = partes[3];
            entryRepuesto.Sensitive = true;
            entryDetalles.Sensitive = true;
            entryCosto.Sensitive = true;
        }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
            MessageDialog md = new MessageDialog(this, DialogFlags.DestroyWithParent, MessageType.Error, ButtonsType.Ok, "Error al buscar el repuesto.");
            md.Run();
            md.Destroy();
        }

    }
    private void OnEditarClicked(object sender, EventArgs e)
    {
        try{
        int Id = Convert.ToInt32(entryId.Text);
        string Nombre = entryRepuesto.Text;
        string Detalles = entryDetalles.Text;
        double Costo = Convert.ToDouble(entryCosto.Text);
        string resp = Backend.Gestores.Estructuras.arbolRepuestos.Editar(Id, Nombre, Detalles, Costo);
        if(resp == "1")
        {
            MessageDialog md = new MessageDialog(this, DialogFlags.DestroyWithParent, MessageType.Error, ButtonsType.Ok, "Repuesto actualizado con éxito.");
            md.Run();
            md.Destroy();
            entryId.Text = "";
            entryRepuesto.Text = "";
            entryDetalles.Text = "";
            entryCosto.Text = "";
            entryRepuesto.Sensitive = false;
            entryDetalles.Sensitive = false;
            entryCosto.Sensitive = false;

        }
        else
        {
            MessageDialog md = new MessageDialog(this, DialogFlags.DestroyWithParent, MessageType.Error, ButtonsType.Ok, "No se encontró el repuesto.");
            md.Run();
            md.Destroy();
        }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
            MessageDialog md = new MessageDialog(this, DialogFlags.DestroyWithParent, MessageType.Error, ButtonsType.Ok, "Error al actualizar el repuesto.");
            md.Run();
            md.Destroy();
        }
    }
    private void OnVerRepuestosClicked(object sender, EventArgs e)
    {
        try{
        VerRepuestos ver = new VerRepuestos();
        ver.ShowAll();
        this.Hide();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
            MessageDialog md = new MessageDialog(this, DialogFlags.DestroyWithParent, MessageType.Error, ButtonsType.Ok, "Error al cargar la ventana de ver repuestos.");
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
            MessageDialog md = new MessageDialog(this, DialogFlags.DestroyWithParent, MessageType.Error, ButtonsType.Ok, "Error al cargar la ventana de menú.");
            md.Run();
            md.Destroy();
        }
    }
}
}