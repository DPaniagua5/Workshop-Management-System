using Gtk;
using Frontend.Reportes;

public class IngresarUsuarios : Window
{
    private Entry entryId;
    private Entry entryNombres;
    private Entry entryApellidos;
    private Entry entryCorreo;
    private Entry entryContrasenia;

    public IngresarUsuarios() : base("AutoGest Pro - Ingresar Usuarios")
    {
        SetDefaultSize(500, 500);
        SetPosition(WindowPosition.Center);

        VBox vbox = new VBox(false, 15);
        vbox.BorderWidth = 20;

        // Título
        var title = new Label("INGRESAR USUARIOS");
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

        var Nombres = new Label("Nombres:");
        Nombres.ModifyFont(Pango.FontDescription.FromString("Sans 12"));
        Nombres.ModifyFg(StateType.Normal, new Gdk.Color(255, 255, 255));
        vbox.PackStart(Nombres, false, false, 0);
        entryNombres = new Entry();
        vbox.PackStart(entryNombres, false, false, 0);

        var Apellidos = new Label("Apellidos:");
        Apellidos.ModifyFont(Pango.FontDescription.FromString("Sans 12"));
        Apellidos.ModifyFg(StateType.Normal, new Gdk.Color(255, 255, 255));
        vbox.PackStart(Apellidos, false, false, 0);
        entryApellidos = new Entry();
        vbox.PackStart(entryApellidos, false, false, 0);

        var Correo = new Label("Correo:");
        Correo.ModifyFont(Pango.FontDescription.FromString("Sans 12"));
        Correo.ModifyFg(StateType.Normal, new Gdk.Color(255, 255, 255));
        vbox.PackStart(Correo, false, false, 0);
        entryCorreo = new Entry();
        vbox.PackStart(entryCorreo, false, false, 0);

        var Contrasenia = new Label("Contraseña:");
        Contrasenia.ModifyFont(Pango.FontDescription.FromString("Sans 12"));
        Contrasenia.ModifyFg(StateType.Normal, new Gdk.Color(255, 255, 255));
        vbox.PackStart(Contrasenia, false, false, 0);
        entryContrasenia = new Entry();
        entryContrasenia.Visibility = false;
        vbox.PackStart(entryContrasenia, false, false, 0);

        // Botones
        Button Guardar = new Button("Guardar");
        Guardar.Clicked += OnGuardarClicked;
        vbox.PackStart(Guardar, false, false, 0);

        Button VerUsuarios = new Button("Ver usuarios");
        VerUsuarios.Clicked += OnVerUsuariosClicked;
        vbox.PackStart(VerUsuarios, false, false, 0);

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
        if (entryId.Text == "" || entryNombres.Text == "" || entryApellidos.Text == "" || entryCorreo.Text == "" || entryContrasenia.Text == "")
        {
            MessageDialog md = new MessageDialog(this, DialogFlags.DestroyWithParent, MessageType.Error, ButtonsType.Close, "Por favor, llene todos los campos");
            md.Run();
            md.Destroy();
            return;
        }
        else
        {
            Backend.Gestores.Estructuras.ListaSimple.Insertar(Convert.ToInt32(entryId.Text), entryNombres.Text, entryApellidos.Text, entryCorreo.Text, entryContrasenia.Text);
            entryId.Text = "";
            entryNombres.Text = "";
            entryApellidos.Text = "";
            entryCorreo.Text = "";
            entryContrasenia.Text = "";
            MessageDialog md = new MessageDialog(this, DialogFlags.DestroyWithParent, MessageType.Info, ButtonsType.Close, "Usuario guardado con éxito");
            md.Run();
            md.Destroy();
        }
    }

    private void OnVerUsuariosClicked(object sender, EventArgs e)
    {
        string CodigoDot = Backend.Gestores.Estructuras.ListaSimple.GenerarGraphviz();
        Frontend.Reportes.UtilidadesReportes.GenerarArchivoDot("ListaSimple",CodigoDot);
        Frontend.Reportes.UtilidadesReportes.ConvertirDotAImagen("ListaSimple.dot");
        new Frontend.Reportes.VerReporte("ListaSimple.png");
    }
    private void OnAtrasClicked(object sender, EventArgs e)
    {
        IngresoIndividual ingreso = new IngresoIndividual();
        ingreso.ShowAll();
        this.Hide();
    }
}