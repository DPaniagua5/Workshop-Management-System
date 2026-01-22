using Gtk;

public class GestionUsuarios : Window
{
    private Entry entryId;
        private Entry entryNombre;
        private Entry entryApellido;
        private Entry entryV1;
        private Entry entryV2;
        private Entry entryV3;
    
        private Entry entryCorreo;
        private Entry entryContra;
    public GestionUsuarios() : base("AutoGest Pro - Gestion de Usuarios")
    {
        
        SetDefaultSize(500, 500);
        SetPosition(WindowPosition.Center);

        VBox vbox = new VBox(false, 15);
        vbox.BorderWidth = 10;

        // Título
        var title = new Label("GESTIÓN DE USUARIOS");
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

        var lblNombre = new Label("Nombres:");
        lblNombre.ModifyFont(Pango.FontDescription.FromString("Sans 14"));
        lblNombre.ModifyFg(StateType.Normal, new Gdk.Color(255, 255, 255));
        tablaCampos.Attach(lblNombre, 0, 2, 1, 2, AttachOptions.Fill, AttachOptions.Fill, 5, 5);
        

        var lblApellido = new Label("Apellidos:");
        lblApellido.ModifyFont(Pango.FontDescription.FromString("Sans 14"));
        lblApellido.ModifyFg(StateType.Normal, new Gdk.Color(255, 255, 255));
        tablaCampos.Attach(lblApellido, 0, 2, 2, 3, AttachOptions.Fill, AttachOptions.Fill, 5, 5);
        
        var lblVehiculos = new Label("Vehiculos:");
        lblVehiculos.ModifyFont(Pango.FontDescription.FromString("Sans 14"));
        lblVehiculos.ModifyFg(StateType.Normal, new Gdk.Color(255, 255, 255));
        tablaCampos.Attach(lblVehiculos, 0, 2, 3, 4, AttachOptions.Fill, AttachOptions.Fill, 5, 5);
    
        var lblCorreo = new Label("Correo:");
        lblCorreo.ModifyFont(Pango.FontDescription.FromString("Sans 14"));
        lblCorreo.ModifyFg(StateType.Normal, new Gdk.Color(255, 255, 255));
        tablaCampos.Attach(lblCorreo, 0, 2, 6, 7, AttachOptions.Fill, AttachOptions.Fill, 5, 5);
        
        var lblContra = new Label("Contraseña:");
        lblContra.ModifyFont(Pango.FontDescription.FromString("Sans 14"));
        lblContra.ModifyFg(StateType.Normal, new Gdk.Color(255, 255, 255));
        tablaCampos.Attach(lblContra, 0, 2, 7, 8, AttachOptions.Fill, AttachOptions.Fill, 5, 5);
       

        // Campos de entrada
        entryId = new Entry();
        tablaCampos.Attach(entryId, 2, 4, 0, 1, AttachOptions.Fill, AttachOptions.Fill, 5, 5);
            
        entryNombre = new Entry();
        entryNombre.Sensitive = false;
        tablaCampos.Attach(entryNombre, 2, 4, 1, 2, AttachOptions.Fill, AttachOptions.Fill, 5, 5);
            
        entryApellido = new Entry();
        entryApellido.Sensitive = false;
        tablaCampos.Attach(entryApellido, 2, 4, 2, 3, AttachOptions.Fill, AttachOptions.Fill, 5, 5);
        
        entryV1 = new Entry();
        entryV1.Sensitive = false;
        tablaCampos.Attach(entryV1, 2, 4, 3, 4, AttachOptions.Fill, AttachOptions.Fill, 5, 5);
        
        entryV2 = new Entry();
        entryV2.Sensitive = false;
        tablaCampos.Attach(entryV2, 2, 4, 4, 5, AttachOptions.Fill, AttachOptions.Fill, 5, 5);

        entryV3 = new Entry();
        entryV3.Sensitive = false;
        tablaCampos.Attach(entryV3, 2, 4, 5, 6, AttachOptions.Fill, AttachOptions.Fill, 5, 5);

        entryCorreo = new Entry();
        entryCorreo.Sensitive = false;
        tablaCampos.Attach(entryCorreo, 2, 4, 6, 7, AttachOptions.Fill, AttachOptions.Fill, 5, 5);
        
        entryContra = new Entry();
        entryContra.Sensitive = false;
        tablaCampos.Attach(entryContra, 2, 4, 7, 8, AttachOptions.Fill, AttachOptions.Fill, 5, 5);
        

        // Botones
        Button mostrar = new Button("Mostrar");
        mostrar.Clicked += OnMostrarClicked;
        mostrar.WidthRequest = 50;
        //vbox.PackStart(mostrar, false, false, 0);
        tablaCampos.Attach(mostrar, 1, 2, 9, 10, AttachOptions.Fill, AttachOptions.Fill, 5, 5);
        
        Button editar = new Button("Editar");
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
    // Eventos
    private void OnMostrarClicked(object sender, EventArgs e)
    {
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
            string resp = Backend.Gestores.Estructuras.ListaSimple.MostrarId(txtId);
            if (resp == "No")
            {
                MessageDialog md = new MessageDialog(this, DialogFlags.DestroyWithParent, MessageType.Error, ButtonsType.Close, "No se encontró el ID");
                md.Run();
                md.Destroy();
                return;
            }
            else
            {
                string NumV = Backend.Gestores.Estructuras.ListaDoble.TotalC(int.Parse(txtId));
                Console.WriteLine(Backend.Gestores.Estructuras.ListaDoble.TotalC(int.Parse(txtId)));
                int numv = int.Parse(NumV);
                Console.WriteLine(numv);
                if(numv <= 3)
                {
                    string respV = Backend.Gestores.Estructuras.ListaDoble.VehiculosId(int.Parse(txtId));    

                    string[] data = respV.Split('\n');
                    entryV1.Text = data[0];
                    entryV2.Text = data[1];
                    entryV3.Text = data[2];
                    entryV1.Sensitive = true;
                    entryV2.Sensitive = true;
                    entryV3.Sensitive = true;

                    }
                else
                {
                    string respV = Backend.Gestores.Estructuras.ListaDoble.VehiculosId(int.Parse(txtId));    

                    string[] data = respV.Split('\n');
                    entryV1.Text = data[0];
                    entryV2.Text = data[1];
                    entryV3.Text = data[2];
                    string respVE = "";
                    for (int i = 3; i < numv; i++)
                    {
                        respVE += data[i] + "\n";
                    }
                    MessageDialog md = new MessageDialog(this, DialogFlags.DestroyWithParent, MessageType.Error, ButtonsType.Close, "Vehiculos no mostrados:\n" + respVE);
                }
                
                string[] datos = resp.Split(',');
                entryNombre.Text = datos[1];
                entryApellido.Text = datos[2];

                entryCorreo.Text = datos[3];
                entryContra.Text = datos[4];

                entryNombre.Sensitive = true;
                entryApellido.Sensitive = true;
                entryCorreo.Sensitive = true;
                entryContra.Sensitive = true;

            }
        }
    }

    private void OnEliminarClicked(object sender, EventArgs e)
    {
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
            string resp = Backend.Gestores.Estructuras.ListaSimple.MostrarId(txtId);
            if (resp == "No")
            {
                MessageDialog md = new MessageDialog(this, DialogFlags.DestroyWithParent, MessageType.Error, ButtonsType.Close, "No se encontró el ID");
                md.Run();
                md.Destroy();
                return;
            }
            else
            {
                Backend.Gestores.Estructuras.ListaSimple.Eliminar(txtId);
                Backend.Gestores.Estructuras.ListaDoble.Eliminar(txtId);
                MessageDialog md = new MessageDialog(this, DialogFlags.DestroyWithParent, MessageType.Info, ButtonsType.Close, "Usuario eliminado");
                md.Run();
                md.Destroy();
                Actualizar();
            }
        }
    }
    private void OnEditarClicked(object sender, EventArgs e)
    {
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
            string resp = Backend.Gestores.Estructuras.ListaSimple.MostrarId(txtId);
            if (resp == "No")
            {
                MessageDialog md = new MessageDialog(this, DialogFlags.DestroyWithParent, MessageType.Error, ButtonsType.Close, "No se encontró el ID");
                md.Run();
                md.Destroy();
                return;
            }
            else
            {
                Backend.Gestores.Estructuras.ListaSimple.Editar(txtId, entryNombre.Text, entryApellido.Text, entryCorreo.Text, entryContra.Text);
                MessageDialog md = new MessageDialog(this, DialogFlags.DestroyWithParent, MessageType.Info, ButtonsType.Close, "Usuario editado con éxito");
                md.Run();
                md.Destroy();
                OnMostrarClicked(sender, e);
            }
        }
    }


    private void Actualizar()
    {
        string nombre, apellidos, vehiculos, correo, contra;
        nombre = "";
        apellidos = "";
        vehiculos = "";
        correo = "";
        contra = "";

        entryNombre.Text = nombre;
        entryApellido.Text = apellidos;
        entryV1.Text = vehiculos;
        entryV2.Text = vehiculos;
        entryV3.Text = vehiculos;
        entryCorreo.Text = correo;
        entryContra.Text = contra;
    }
    private void OnAtrasClicked(object sender, EventArgs e)
    {
        AMenu menu = new AMenu();
        menu.ShowAll();
        this.Hide();
    }
}