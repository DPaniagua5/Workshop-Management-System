using Gtk;

public class IngresarVehiculos : Window
{
    private Entry entryId;
    private Entry entryIdU;
    private Entry entryMarca;
    private Entry entryModelo;
    private Entry entryPlaca;

    public IngresarVehiculos() : base("AutoGest Pro - Ingresar Vehiculos")
    {
        SetDefaultSize(500, 500);
        SetPosition(WindowPosition.Center);

        VBox vbox = new VBox(false, 15);
        vbox.BorderWidth = 20;

        // Título
        var title = new Label("INGRESAR VEHICULOS");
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

        var IdUsuario = new Label("Id del Usuario:");
        IdUsuario.ModifyFont(Pango.FontDescription.FromString("Sans 12"));
        IdUsuario.ModifyFg(StateType.Normal, new Gdk.Color(255, 255, 255));
        vbox.PackStart(IdUsuario, false, false, 0);
        entryIdU = new Entry();
        vbox.PackStart(entryIdU, false, false, 0);

        var Marca = new Label("Marca:");
        Marca.ModifyFont(Pango.FontDescription.FromString("Sans 12"));
        Marca.ModifyFg(StateType.Normal, new Gdk.Color(255, 255, 255));
        vbox.PackStart(Marca, false, false, 0);
        entryMarca = new Entry();
        vbox.PackStart(entryMarca, false, false, 0);

        var Modelo = new Label("Modelo:");
        Modelo.ModifyFont(Pango.FontDescription.FromString("Sans 12"));
        Modelo.ModifyFg(StateType.Normal, new Gdk.Color(255, 255, 255));
        vbox.PackStart(Modelo, false, false, 0);
        entryModelo = new Entry();
        vbox.PackStart(entryModelo, false, false, 0);

        var Placa = new Label("Placa:");
        Placa.ModifyFont(Pango.FontDescription.FromString("Sans 12"));
        Placa.ModifyFg(StateType.Normal, new Gdk.Color(255, 255, 255));
        vbox.PackStart(Placa, false, false, 0);
        entryPlaca = new Entry();
        vbox.PackStart(entryPlaca, false, false, 0);

        // Botones
        Button Guardar = new Button("Guardar");
        Guardar.Clicked += OnGuardarClicked;
        vbox.PackStart(Guardar, false, false, 0);

        Button VerVehiculos = new Button("Ver Vehiculos");
        VerVehiculos.Clicked += OnVerVehiculosClicked;
        vbox.PackStart(VerVehiculos, false, false, 0);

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
        if (entryId.Text == "" || entryIdU.Text == "" || entryMarca.Text == "" || entryModelo.Text == "" || entryPlaca.Text == "")
        {
            MessageDialog md = new MessageDialog(this, DialogFlags.DestroyWithParent, MessageType.Error, ButtonsType.Close, "Todos los campos son requeridos");
            md.Run();
            md.Destroy();
            return;
        }
        else
        {
            Backend.Gestores.Estructuras.ListaDoble.Insertar(Convert.ToInt32(entryId.Text), Convert.ToInt32(entryIdU.Text), entryMarca.Text, entryModelo.Text, entryPlaca.Text);
            entryId.Text = "";
            entryIdU.Text = "";
            entryMarca.Text = "";
            entryModelo.Text = "";
            entryPlaca.Text = "";
        MessageDialog md = new MessageDialog(this, DialogFlags.DestroyWithParent, MessageType.Info, ButtonsType.Close, "Usuario guardado con éxito");
        md.Run();
        md.Destroy();
        }
    }

    private void OnVerVehiculosClicked(object sender, EventArgs e)
    {
        string CodigoDot = Backend.Gestores.Estructuras.ListaDoble.GenerarGraphviz();
        Frontend.Reportes.UtilidadesReportes.GenerarArchivoDot("ListaDoble",CodigoDot);
        Frontend.Reportes.UtilidadesReportes.ConvertirDotAImagen("ListaDoble.dot");
        new Frontend.Reportes.VerReporte("ListaDoble.png");
    }
    private void OnAtrasClicked(object sender, EventArgs e)
    {
        IngresoIndividual ingreso = new IngresoIndividual();
        ingreso.ShowAll();
        this.Hide();
    }
}