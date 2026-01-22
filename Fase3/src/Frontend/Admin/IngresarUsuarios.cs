using Gtk;
using Frontend.Reportes;

namespace Frontend.Admin
{
public class IngresarUsuarios : Window
{
    private Entry entryId;
    private Entry entryNombres;
    private Entry entryApellidos;
    private Entry entryCorreo;
    private Entry entryEdad;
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

        var Edad = new Label("Edad:");
        Edad.ModifyFont(Pango.FontDescription.FromString("Sans 12"));
        Edad.ModifyFg(StateType.Normal, new Gdk.Color(255, 255, 255));
        vbox.PackStart(Edad, false, false, 0);
        entryEdad = new Entry();
        vbox.PackStart(entryEdad, false, false, 0);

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

        Button btnAtras = new Button("Atrás");
        btnAtras.Clicked += OnAtrasClicked;
        vbox.PackStart(btnAtras, false, false, 0);


        Add(vbox);
        ModifyBg(StateType.Normal, new Gdk.Color(0, 120, 0)); // Color de fondo para la ventana
        // Evento para cerrar la ventana
        DeleteEvent += delegate { Application.Quit(); };
        
    }
 
    // Eventos
    private void OnGuardarClicked(object sender, EventArgs e)
    {
        if (entryId.Text == "" || entryNombres.Text == "" || entryApellidos.Text == "" || entryCorreo.Text == "" || entryEdad.Text ==""|| entryContrasenia.Text == "")
        {
            MessageDialog md = new MessageDialog(this, DialogFlags.DestroyWithParent, MessageType.Error, ButtonsType.Close, "Por favor, llene todos los campos");
            md.Run();
            md.Destroy();
            return;
        }
        else
        {
            if(Backend.Gestores.Estructuras.BlockChain.ValidarID(Convert.ToInt32(entryId.Text)) == false)
            {
            Backend.Gestores.Estructuras.BlockChain.AddBlock(Convert.ToInt32(entryId.Text),entryNombres.Text, entryApellidos.Text, entryCorreo.Text, Convert.ToInt32(entryEdad.Text), entryContrasenia.Text);
                            
            //(Convert.ToInt32(entryId.Text), entryNombres.Text, entryApellidos.Text, entryCorreo.Text, entryContrasenia.Text);
            entryId.Text = "";
            entryNombres.Text = "";
            entryApellidos.Text = "";
            entryCorreo.Text = "";
            entryContrasenia.Text = "";
            entryEdad.Text = "";
            MessageDialog md = new MessageDialog(this, DialogFlags.DestroyWithParent, MessageType.Info, ButtonsType.Close, "Usuario guardado con éxito");
            md.Run();
            md.Destroy();
            }
            else
            {
                MessageDialog md = new MessageDialog(this, DialogFlags.DestroyWithParent, MessageType.Error, ButtonsType.Close, "El ID ya existe");
                md.Run();
                md.Destroy();
            }
        }
    }

    private void OnAtrasClicked(object sender, EventArgs e)
    {
        AMenu ingreso = new AMenu();
        ingreso.ShowAll();
        this.Hide();
    }
}
}