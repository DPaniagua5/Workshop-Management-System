using Gtk;

public class CancelarFactura : Window
{
    private Entry IDFEntry;
    private Entry IDOEntry;
    private Entry TEntry;
    public CancelarFactura() : base("AutoGest Pro - Cancelar Factura")
    {
        SetDefaultSize(500, 500);
        SetPosition(WindowPosition.Center);

        VBox vbox = new VBox(false, 10);
        vbox.BorderWidth = 20;

        // Título
        var title = new Label("FACTURACIÓN");
        title.ModifyFont(Pango.FontDescription.FromString("Sans Bold 18"));
        title.ModifyFg(StateType.Normal, new Gdk.Color(236, 240, 241)); // Color claro para el texto
        vbox.PackStart(title, false, false, 5);


        // Campos
        var IdFactura = new Label("Id de la Factura: ");
        IdFactura.ModifyFont(Pango.FontDescription.FromString("Sans 14"));
        IdFactura.ModifyFg(StateType.Normal, new Gdk.Color(255, 255, 255)); // Color claro para el texto
        vbox.PackStart(IdFactura, false, false, 5);

        IDFEntry = new Entry();
        IDFEntry.Sensitive = false;
        IDFEntry.Text = (string)Backend.Gestores.Estructuras.Pila.ObtenerIdF();
        IDFEntry.Alignment = 0.5f;
        IDFEntry.ModifyFont(Pango.FontDescription.FromString("Sans 14"));
        vbox.PackStart(IDFEntry, false, false, 5);


        var IdOrden= new Label("Id Orden: ");
        IdOrden.ModifyFont(Pango.FontDescription.FromString("Sans 14"));
        IdOrden.ModifyFg(StateType.Normal, new Gdk.Color(255, 255, 255)); // Color claro para el texto
        vbox.PackStart(IdOrden, false, false, 10);

        IDOEntry = new Entry();
        IDOEntry.Sensitive = false;
        IDOEntry.Text = (string)Backend.Gestores.Estructuras.Pila.ObtenerIdO();
        IDOEntry.Alignment = 0.5f;
        IDOEntry.ModifyFont(Pango.FontDescription.FromString("Sans 14"));
        vbox.PackStart(IDOEntry, false, false, 5);


        var Total  = new Label("Total: ");
        Total.ModifyFont(Pango.FontDescription.FromString("Sans 14"));
        Total.ModifyFg(StateType.Normal, new Gdk.Color(255, 255, 255)); // Color claro para el texto
        vbox.PackStart(Total, false, false, 10);


        TEntry = new Entry();
        TEntry.Sensitive = false;
        TEntry.Text = (string)Backend.Gestores.Estructuras.Pila.ObtenerTotal();
        TEntry.Alignment = 0.5f;
        TEntry.ModifyFont(Pango.FontDescription.FromString("Sans 14"));
        vbox.PackStart(TEntry, false, false, 5);

        // Botones
        Button Pagar = new Button("Pagar");
        Pagar.Clicked += OnPagarClicked;
        vbox.PackStart(Pagar, false, false, 0);

        Button VerPila = new Button("Ver Facturas");
        VerPila.Clicked += OnVerPilaClicked;
        vbox.PackStart(VerPila, false, false, 0);

        Button btnAtras = new Button("Atrás");
        btnAtras.Clicked += OnAtrasClicked;
        vbox.PackStart(btnAtras, false, false, 0);


        Add(vbox);
        ModifyBg(StateType.Normal, new Gdk.Color(3, 11, 89 )); // Color de fondo para la ventana
        // Evento para cerrar la ventana
        DeleteEvent += delegate { Application.Quit(); };
        
    }
 
   // Eventos
    private void OnPagarClicked(object sender, EventArgs e)
    {
        int resp = Backend.Gestores.Estructuras.Pila.Desapilar();
        if (resp == 0)
        {
            MessageDialog md = new MessageDialog(null, DialogFlags.Modal, MessageType.Error, ButtonsType.Ok, "No hay facturas por pagar");
            md.Run();
            md.Destroy();

        }
        else
        {
            MessageDialog md = new MessageDialog(null, DialogFlags.Modal, MessageType.Info, ButtonsType.Ok, "Factura pagada");
            md.Run();
            md.Destroy();
            Actualizar();
        }
    }
    private void Actualizar()
    {
        IDFEntry.Text = (string)Backend.Gestores.Estructuras.Pila.ObtenerIdF();
        IDOEntry.Text = (string)Backend.Gestores.Estructuras.Pila.ObtenerIdO();
        TEntry.Text = (string)Backend.Gestores.Estructuras.Pila.ObtenerTotal();
    }

    private void OnVerPilaClicked(object sender, EventArgs e)
    {
        string CodigoDot = Backend.Gestores.Estructuras.Pila.GenerarGraphviz();
        Frontend.Reportes.UtilidadesReportes.GenerarArchivoDot("Pila",CodigoDot);
        Frontend.Reportes.UtilidadesReportes.ConvertirDotAImagen("Pila.dot");
        new Frontend.Reportes.VerReporte("Pila.png");
        
    }
    private void OnAtrasClicked(object sender, EventArgs e)
    {
        AMenu aMenu = new AMenu();
        aMenu.ShowAll();
        this.Hide();
    }
}