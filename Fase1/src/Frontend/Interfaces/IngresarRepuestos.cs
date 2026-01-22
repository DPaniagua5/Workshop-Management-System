 using Gtk;

public class IngresarRepuestos : Window
{
    private Entry entryId;
    private Entry entryRepuesto;
    private Entry entryDetalles;
    private Entry entryCosto;

    public IngresarRepuestos() : base("AutoGest Pro - Ingresar Repuesto")
    {
        SetDefaultSize(500, 500);
        SetPosition(WindowPosition.Center);

        VBox vbox = new VBox(false, 15);
        vbox.BorderWidth = 20;

        // Título
        var title = new Label("INGRESAR REPUESTO");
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
        
        var Repuesto = new Label("Repuesto:");
        Repuesto.ModifyFont(Pango.FontDescription.FromString("Sans 12"));
        Repuesto.ModifyFg(StateType.Normal, new Gdk.Color(255, 255, 255));
        vbox.PackStart(Repuesto, false, false, 0);
        entryRepuesto = new Entry();
        vbox.PackStart(entryRepuesto, false, false, 0);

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

        Button VerRepuestos = new Button("Ver Repuestos");
        VerRepuestos.Clicked += OnVerRepuestosClicked;
        vbox.PackStart(VerRepuestos, false, false, 0);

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
        float costo;
        float.TryParse(entryCosto.Text, out costo);
        if (entryCosto.Text == "" || entryDetalles.Text == "" || entryId.Text == "" || entryRepuesto.Text == "")
        {
            MessageDialog md = new MessageDialog(this, DialogFlags.DestroyWithParent, MessageType.Error, ButtonsType.Close, "Debe llenar todos los campos");
            md.Run();
            md.Destroy();
            return;
        }
        else
        {
            Backend.Gestores.Estructuras.ListaCircular.Insertar(Convert.ToInt32(entryId.Text), entryRepuesto.Text, entryDetalles.Text, costo);
            entryCosto.Text = "";
            entryDetalles.Text = "";
            entryId.Text = "";
            entryRepuesto.Text = "";
        MessageDialog md = new MessageDialog(this, DialogFlags.DestroyWithParent, MessageType.Info, ButtonsType.Close, "Usuario guardado con éxito");
        md.Run();
        md.Destroy();
        }
    }
    private void OnVerRepuestosClicked(object sender, EventArgs e)
    {
        Backend.Gestores.Estructuras.ListaCircular.Mostrar();
        string CodigoDot = Backend.Gestores.Estructuras.ListaCircular.GenerarGraphviz();
        Frontend.Reportes.UtilidadesReportes.GenerarArchivoDot("ListaCircular",CodigoDot);
        Frontend.Reportes.UtilidadesReportes.ConvertirDotAImagen("ListaCircular.dot");
        new Frontend.Reportes.VerReporte("ListaCircular.png");

    }
    private void OnAtrasClicked(object sender, EventArgs e)
    {
        IngresoIndividual ingreso = new IngresoIndividual();
        ingreso.ShowAll();
        this.Hide();
    }
}       