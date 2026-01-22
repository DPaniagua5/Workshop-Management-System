using System;
using Gtk;

namespace Frontend.Login
{
class Login : Window
{
    private string txtPHU = "Ingrese su nombre de usuario";
    private string txtOU = "";
    private Entry usuarioEntry;
    private Entry contraEntry;
    private string txtPHC = "contraseña";
    private string txtOC = "";
    private Button loginButton;

    public Login() : base("AutoGest Pro - Login")
    {
        SetDefaultSize(400, 300);
        SetPosition(WindowPosition.Center);

        var vbox = new VBox(false, 10);
        vbox.BorderWidth = 20;

        // Título
        var title = new Label("BIENVENIDO A AUTOGEST PRO");
        title.ModifyFont(Pango.FontDescription.FromString("Sans Bold 18"));
        title.ModifyFg(StateType.Normal, new Gdk.Color(236, 240, 241)); // Color claro para el texto
        vbox.PackStart(title, false, false, 10);

        // Campo de usuario
        var userBox = new HBox(false, 5);
        var userIcon = new Label("👤");
        usuarioEntry = new Entry();
        usuarioEntry.WidthChars = 25;
        usuarioEntry.Text = txtPHU;
        //Eventos para el placeholder
        usuarioEntry.FocusInEvent += OnUsuarioFocusIn;
        usuarioEntry.FocusOutEvent += OnUsuarioFocusOut;

        userBox.PackStart(userIcon, false, false, 0);
        userBox.PackStart(usuarioEntry, true, true, 0);
        vbox.PackStart(userBox, false, false, 0);

        // Campo de contraseña
        var passBox = new HBox(false, 5);
        var passIcon = new Label("🔐");
        contraEntry = new Entry();
        contraEntry.WidthChars = 25;
        contraEntry.Text = txtPHC;
        contraEntry.Visibility = false;
        // Eventos para el placeholder
        contraEntry.FocusInEvent += OnContraFocusIn;
        contraEntry.FocusOutEvent += OnContraFocusOut;

        passBox.PackStart(passIcon, false, false, 0);
        passBox.PackStart(contraEntry, true, true, 0);
        vbox.PackStart(passBox, false, false, 0);

        // Botón de inicio de sesión
        loginButton = new Button("Iniciar Sesión ");
        loginButton.WidthRequest = 10;
        loginButton.ModifyBg(StateType.Normal, new Gdk.Color(255, 255, 255)); // Color de fondo rojo
        loginButton.ModifyFg(StateType.Normal, new Gdk.Color(0, 0, 0)); // Color de texto blanco
        loginButton.Clicked += OnLoginClicked;
        vbox.PackStart(loginButton, false, false, 10);

        // Establecer el color de fondo de la ventana
        ModifyBg(StateType.Normal, new Gdk.Color(64, 64, 64)); // Color de fondo para la ventana

        Add(vbox);

        // Eventos
        // Evento para cerrar la aplicación
        DeleteEvent += delegate { Application.Quit(); };
    }
private void OnLoginClicked(object sender, EventArgs e)
    {

        string usuario = usuarioEntry.Text;
        string contra = contraEntry.Text;
        string contraE = Backend.Estructuras.Blockchain.Encriptado.GenerarHashSHA256(contra);
        
        if((usuario == "admin@usac.com" ) && (contra == "admin123"))    
        //if((usuario == "a") && (contra == "a"))
        {
            MessageDialog dialog = new MessageDialog(this, DialogFlags.Modal, MessageType.Info, ButtonsType.Ok, "Bienvenido a AutoGest Pro");
            dialog.Run();
            dialog.Destroy();
            //Backend.Gestores.Estructuras.usuarioActual = usuario;
            Frontend.Admin.AMenu menu = new Frontend.Admin.AMenu();
            menu.ShowAll();
            this.Destroy();

        }else if(Backend.Gestores.Estructuras.BlockChain.InicioSesion(Convert.ToInt32(usuario), contraE) == true)
        {
            
            Backend.Gestores.Estructuras.usuarioActual = usuario;
            Backend.Gestores.Estructuras.idUsuario = Convert.ToInt32(usuario);

            MessageDialog dialog = new MessageDialog(this, DialogFlags.Modal, MessageType.Error, ButtonsType.Ok, "Bienvenido a AutoGest Pro \n", usuario);
            dialog.Run();
            dialog.Destroy();
            Frontend.User.UMenu menu = new Frontend.User.UMenu();
            menu.ShowAll();
            this.Destroy();
           
        }
        else
        {
            MessageDialog dialog = new MessageDialog(this, DialogFlags.Modal, MessageType.Error, ButtonsType.Ok, "Usuario o contraseña incorrectos");
            dialog.Run();
            dialog.Destroy();
        }
    }
    //PLACEHOLDER USUARIO
     private void OnUsuarioFocusIn(object sender, FocusInEventArgs args)
    {
        if (usuarioEntry.Text == txtPHU)
        {
            usuarioEntry.Text = "";
        }
    }

    private void OnUsuarioFocusOut(object sender, FocusOutEventArgs args)
    {
        if (string.IsNullOrEmpty(usuarioEntry.Text))
        {
            usuarioEntry.Text = txtPHU;
        }
    }
    //PLACEHOLDER CONTRASEÑA
    private void OnContraFocusIn(object sender, FocusInEventArgs args)
    {
        if (contraEntry.Text == txtPHC)
        {
            contraEntry.Text = "";
        }
    }
    private void OnContraFocusOut(object sender, FocusOutEventArgs args)
    {
        if (string.IsNullOrEmpty(contraEntry.Text))
        {
            contraEntry.Text = txtPHC;
        }
    }
    }
}