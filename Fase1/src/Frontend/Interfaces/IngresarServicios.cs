using Gtk;

public class IngresarServicios : Window
{
    private Entry entryId;
    private Entry entryIdRep;
    private Entry entryIdVehi;
    private Entry entryDetalles;
    private Entry entryCosto;

    public IngresarServicios() : base("AutoGest Pro - Ingresar Servicios")
    {
        SetDefaultSize(500, 500);
        SetPosition(WindowPosition.Center);

        VBox vbox = new VBox(false, 15);
        vbox.BorderWidth = 20;

        // Título
        var title = new Label("INGRESAR SERVICIOS");
        title.ModifyFont(Pango.FontDescription.FromString("Sans Bold 18"));
        title.ModifyFg(StateType.Normal, new Gdk.Color(236, 240, 241)); // Color claro para el texto
        vbox.PackStart(title, false, false, 10);

        // Campos
        var Id = new Label("Id:");
        Id.ModifyFont(Pango.FontDescription.FromString("Sans 12"));
        Id.ModifyFg(StateType.Normal, new Gdk.Color(255, 255, 255));
        vbox.PackStart(Id, false, false, 0);
        entryId = new Entry();
        vbox.PackStart(entryId, false, false, 0);
        
        var IdRep = new Label("Id del repuesto:");
        IdRep.ModifyFont(Pango.FontDescription.FromString("Sans 12"));
        IdRep.ModifyFg(StateType.Normal, new Gdk.Color(255, 255, 255));
        vbox.PackStart(IdRep, false, false, 0);
        entryIdRep = new Entry();
        vbox.PackStart(entryIdRep, false, false, 0);

        var IdVehi = new Label("Id del vehiculo:");
        IdVehi.ModifyFont(Pango.FontDescription.FromString("Sans 12"));
        IdVehi.ModifyFg(StateType.Normal, new Gdk.Color(255, 255, 255));
        vbox.PackStart(IdVehi, false, false, 0);
        entryIdVehi = new Entry();
        vbox.PackStart(entryIdVehi, false, false, 0);

        var Detalles = new Label("Detalles:");
        Detalles.ModifyFont(Pango.FontDescription.FromString("Sans 12"));
        Detalles.ModifyFg(StateType.Normal, new Gdk.Color(255, 255, 255));
        vbox.PackStart(Detalles, false, false, 0);
        entryDetalles = new Entry();
        vbox.PackStart(entryDetalles, false, false, 0);

        var Costo = new Label("Costo:");
        Costo.ModifyFont(Pango.FontDescription.FromString("Sans 12"));
        Costo.ModifyFg(StateType.Normal, new Gdk.Color(255, 255, 255));
        vbox.PackStart(Costo, false, false, 0);
        entryCosto = new Entry();
        vbox.PackStart(entryCosto, false, false, 0);

        // Botones
        Button Guardar = new Button("Guardar");
        Guardar.Clicked += OnGuardarClicked;
        vbox.PackStart(Guardar, false, false, 0);

        Button VerServicios = new Button("Ver Servicios");
        VerServicios.Clicked += OnVerServiciosClicked;
        vbox.PackStart(VerServicios, false, false, 0);

        Button btnAtras = new Button("Atrás");
        btnAtras.Clicked += OnAtrasClicked;
        vbox.PackStart(btnAtras, false, false, 0);


        Add(vbox);
        ModifyBg(StateType.Normal, new Gdk.Color(3, 11, 89 )); // Color de fondo para la ventana
        // Evento para cerrar la ventana
        DeleteEvent += delegate { Application.Quit(); };
        
    }
 
    // Eventos
    private void OnGuardarClicked(object sender, EventArgs e)
    {
        if (entryCosto.Text == "" || entryDetalles.Text == "" || entryId.Text == "" || entryIdRep.Text == "" || entryIdVehi.Text == "")
        {
            MessageDialog md = new MessageDialog(this, DialogFlags.DestroyWithParent, MessageType.Error, ButtonsType.Close, "Por favor, llene todos los campos");
            md.Run();
            md.Destroy();
            return;
        }
        else
        {
            
        int IdVehicle = Convert.ToInt32(entryIdVehi.Text);
        int respV = Backend.Gestores.Estructuras.ListaDoble.BuscarId(IdVehicle);
        
        int IdRepuest = Convert.ToInt32(entryIdRep.Text);
        int respR = Backend.Gestores.Estructuras.ListaCircular.BuscarId(IdRepuest);
        if(respV == 1 && respR == 1) 
        {
            Backend.Gestores.Estructuras.Cola.Encolar(Convert.ToInt32(entryId.Text), Convert.ToInt32(entryIdRep.Text), Convert.ToInt32(entryIdVehi.Text), entryDetalles.Text, float.Parse(entryCosto.Text));
            
            Backend.Gestores.Estructuras.matriz.insert(IdVehicle,IdRepuest,entryDetalles.Text);
            
            //Backend.Gestores.Estructuras.matriz.insert(IdVehicle,IdRepuest,entryDetalles.Text );
            MessageDialog md = new MessageDialog(this, DialogFlags.DestroyWithParent, MessageType.Info, ButtonsType.Close, "Servicio guardado con éxito");
            md.Run();
            md.Destroy();

            int n = 0;

            float Total;
            float CostoR = Backend.Gestores.Estructuras.ListaCircular.BuscarCostoId(IdRepuest);
            float Costo = float.Parse(entryCosto.Text);
            Total = Costo + CostoR;

            Backend.Gestores.Estructuras.Pila.Apilar((entryId.Text), n, Total);
            
            entryCosto.Text = "";
            entryDetalles.Text = "";
            entryId.Text = "";
            entryIdRep.Text = "";
            entryIdVehi.Text = "";
        }
        else if(respV == 0 || respR == 0) 
        {
            MessageDialog md = new MessageDialog(this, DialogFlags.DestroyWithParent, MessageType.Error, ButtonsType.Close, "El vehiculo o repuesto no existe. Verifique su entrada.");
            md.Run();
            md.Destroy();
        }
        }
    }

    private void OnVerServiciosClicked(object sender, EventArgs e)
    {
        
        string CodigoDot = Backend.Gestores.Estructuras.Cola.GenerarGraphviz();
        Frontend.Reportes.UtilidadesReportes.GenerarArchivoDot("Cola",CodigoDot);
        Frontend.Reportes.UtilidadesReportes.ConvertirDotAImagen("Cola.dot");
        new Frontend.Reportes.VerReporte("Cola.png");
        
    }
    private void OnAtrasClicked(object sender, EventArgs e)
    {
        AMenu menu = new AMenu();
        menu.ShowAll();
        this.Hide();
    }
}