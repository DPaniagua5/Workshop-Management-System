using Gtk;
using Frontend.Reportes;

namespace Frontend.Admin
{
public class VerUsuarios : Window
{
    private Entry entryId;
    private Entry entryNombres;
    private Entry entryApellidos;
    private Entry entryCorreo;
    private Entry entryEdad;
    private Entry entryContrasenia;

    public VerUsuarios() : base("AutoGest Pro - Visualizar Usuarios")
    {
        SetDefaultSize(500, 500);
        SetPosition(WindowPosition.Center);

        VBox vbox = new VBox(false, 15);
        vbox.BorderWidth = 20;

        // Título
        var title = new Label("VISUALIZAR USUARIOS");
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
        entryNombres.IsEditable=false;
        vbox.PackStart(entryNombres, false, false, 0);

        var Apellidos = new Label("Apellidos:");
        Apellidos.ModifyFont(Pango.FontDescription.FromString("Sans 12"));
        Apellidos.ModifyFg(StateType.Normal, new Gdk.Color(255, 255, 255));
        vbox.PackStart(Apellidos, false, false, 0);
        entryApellidos = new Entry();
        entryApellidos.IsEditable=false;
        vbox.PackStart(entryApellidos, false, false, 0);

        var Correo = new Label("Correo:");
        Correo.ModifyFont(Pango.FontDescription.FromString("Sans 12"));
        Correo.ModifyFg(StateType.Normal, new Gdk.Color(255, 255, 255));
        vbox.PackStart(Correo, false, false, 0);
        entryCorreo = new Entry();
        entryCorreo.IsEditable = false; 
        vbox.PackStart(entryCorreo, false, false, 0);

        var Edad = new Label("Edad:");
        Edad.ModifyFont(Pango.FontDescription.FromString("Sans 12"));
        Edad.ModifyFg(StateType.Normal, new Gdk.Color(255, 255, 255));
        vbox.PackStart(Edad, false, false, 0);
        entryEdad = new Entry();
        entryEdad.IsEditable = false;
        vbox.PackStart(entryEdad, false, false, 0);

        var Contrasenia = new Label("Contraseña:");
        Contrasenia.ModifyFont(Pango.FontDescription.FromString("Sans 12"));
        Contrasenia.ModifyFg(StateType.Normal, new Gdk.Color(255, 255, 255));
        vbox.PackStart(Contrasenia, false, false, 0);
        entryContrasenia = new Entry();
        entryContrasenia.IsEditable = false;
        vbox.PackStart(entryContrasenia, false, false, 0);

        // Botones
        Button Buscar = new Button("Buscar");
        Buscar.Clicked += OnBuscarClicked;
        vbox.PackStart(Buscar, false, false, 0);

        Button btnAtras = new Button("Atrás");
        btnAtras.Clicked += OnAtrasClicked;
        vbox.PackStart(btnAtras, false, false, 0);


        Add(vbox);
        ModifyBg(StateType.Normal, new Gdk.Color(0, 120, 0)); // Color de fondo para la ventana
        // Evento para cerrar la ventana
        DeleteEvent += delegate { Application.Quit(); };
        
    }
 
    // Eventos
    private void OnBuscarClicked(object sender, EventArgs e)
    {

        string id = entryId.Text;
        if(entryId.Text == "")
        {
                MessageDialog md = new MessageDialog(this, DialogFlags.DestroyWithParent, MessageType.Error, ButtonsType.Close, "Ingrese un Id");
                md.Run();
                md.Destroy();
                entryNombres.Text = "";
                entryApellidos.Text = "";
                entryCorreo.Text = "";
                entryEdad.Text = "";
                entryContrasenia.Text = "";
        }
        else
        {
        string resp = Backend.Gestores.Estructuras.BlockChain.Buscar(Convert.ToInt32(id));
        string[] userData = resp.Split(',');
            if(userData.Length == 6)
            {
                entryNombres.Text = userData[1];
                entryApellidos.Text = userData[2];
                entryCorreo.Text = userData[3];
                entryEdad.Text = userData[4];
                entryContrasenia.Text = userData[5];
            }
            else
            {
                entryNombres.Text = "";
                entryApellidos.Text = "";
                entryCorreo.Text = "";
                entryEdad.Text = "";
                entryContrasenia.Text = "";
                
                MessageDialog md = new MessageDialog(this, DialogFlags.DestroyWithParent, MessageType.Error, ButtonsType.Close, "Usuario no encontrado");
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