using Gtk;
using System;
using System.IO;
using Newtonsoft.Json;  

public class CargasMasivas : Window

{
    private ComboBoxText comboBox;
    public CargasMasivas() : base("AutoGest Pro - Cargas Masivas")
    {
        SetDefaultSize(500, 500);
        SetPosition(WindowPosition.Center);

        VBox vbox = new VBox(false, 15);
        vbox.BorderWidth = 20;

        // Título
        var title = new Label("CARGAS MASIVAS");
        title.ModifyFont(Pango.FontDescription.FromString("Sans Bold 18"));
        title.ModifyFg(StateType.Normal, new Gdk.Color(236, 240, 241)); // Color claro para el texto
        vbox.PackStart(title, false, false, 10);

        // ComboBox
        comboBox = new ComboBoxText();

        // Agregar elementos a la lista
        comboBox.AppendText("Usuarios");
        comboBox.AppendText("Vehículos");
        comboBox.AppendText("Repuestos");

        vbox.PackStart(comboBox, false, false, 0);
        // Manejar la selección de elementos
        comboBox.Changed += OnComboBoxChanged;

       // Botones
        Button btnAtras = new Button("Atrás");
        btnAtras.Clicked += OnAtrasClicked;
        vbox.PackStart(btnAtras, false, false, 0);

        Add(vbox);
        ModifyBg(StateType.Normal, new Gdk.Color(3, 11, 89 )); // Color de fondo para la ventana
        // Evento para cerrar la ventana
        DeleteEvent += delegate { Application.Quit(); };
        
    }
    // Eventos
    private void OnAtrasClicked(object sender, EventArgs e)
    {
        AMenu aMenu = new AMenu();
        aMenu.ShowAll();
        this.Hide();
    }

    private void OnComboBoxChanged(object sender, EventArgs e)
    {
        string directorioInicial = @"/home/andres/Documents/Andres/EDD/lab/[EDD]1S2025_202004777/Fase1/ArchivosPrueba";
        // Obtener el elemento seleccionado
        string selectedItem = comboBox.ActiveText;

        if (!string.IsNullOrEmpty(selectedItem))
        {
            if (selectedItem == "Usuarios")
            {
                // Selector de archivos para seleccionar archivo de entrada
                FileChooserDialog fileChooser = new FileChooserDialog(
                "Seleccionar Archivo",
                this,
                FileChooserAction.Open,
                "Cancelar", ResponseType.Cancel,
                "Abrir", ResponseType.Accept);

                // Agregar filtros de extensión de archivos
                FileFilter filter = new FileFilter();
                filter.Name = "JavaScript Object Notation (*.json)";
                filter.AddPattern("*.json");
                fileChooser.AddFilter(filter);
                filter = new FileFilter();
                filter.Name = "Todos los archivos (*.*)";
                filter.AddPattern("*.*");
                fileChooser.AddFilter(filter);
                if (Directory.Exists(directorioInicial))
                {
                   fileChooser.SetCurrentFolder(directorioInicial);
                }
                    if (fileChooser.Run() == (int)ResponseType.Accept)
                    {
                    string filename = fileChooser.Filename;
                    // Leer el archivo seleccionado
                    //string contenido = System.IO.File.ReadAllText(filename);
                    //Console.WriteLine(contenido);
                    string filePath = fileChooser.Filename;
                    CargarJSON(filePath);
                    }

                    fileChooser.Destroy();
        }
        else if (selectedItem == "Vehículos")
        {
            // Selector de archivos para seleccionar archivo de entrada
                FileChooserDialog fileChooser = new FileChooserDialog(
                "Seleccionar Archivo",
                this,
                FileChooserAction.Open,
                "Cancelar", ResponseType.Cancel,
                "Abrir", ResponseType.Accept);

                // Agregar filtros de extensión de archivos
                FileFilter filter = new FileFilter();
                filter.Name = "JavaScript Object Notation (*.json)";
                filter.AddPattern("*.json");
                fileChooser.AddFilter(filter);
                filter = new FileFilter();
                filter.Name = "Todos los archivos (*.*)";
                filter.AddPattern("*.*");
                fileChooser.AddFilter(filter);
                if (Directory.Exists(directorioInicial))
                {
                   fileChooser.SetCurrentFolder(directorioInicial);
                }
                    if (fileChooser.Run() == (int)ResponseType.Accept)
                    {
                    string filename = fileChooser.Filename;
                    // Leer el archivo seleccionado
                    //string contenido = System.IO.File.ReadAllText(filename);
                    //Console.WriteLine(contenido);
                    string filePath = fileChooser.Filename;
                    CargarJSONV(filePath);
                    }

                    fileChooser.Destroy();            
        }
        else if (selectedItem == "Repuestos")
        {
            
            // Selector de archivos para seleccionar archivo de entrada
                FileChooserDialog fileChooser = new FileChooserDialog(
                "Seleccionar Archivo",
                this,
                FileChooserAction.Open,
                "Cancelar", ResponseType.Cancel,
                "Abrir", ResponseType.Accept);

                // Agregar filtros de extensión de archivos
                FileFilter filter = new FileFilter();
                filter.Name = "JavaScript Object Notation (*.json)";
                filter.AddPattern("*.json");
                fileChooser.AddFilter(filter);
                filter = new FileFilter();
                filter.Name = "Todos los archivos (*.*)";
                filter.AddPattern("*.*");
                fileChooser.AddFilter(filter);
                if (Directory.Exists(directorioInicial))
                {
                   fileChooser.SetCurrentFolder(directorioInicial);
                }
                    if (fileChooser.Run() == (int)ResponseType.Accept)
                    {
                    string filename = fileChooser.Filename;
                    // Leer el archivo seleccionado
                    //string contenido = System.IO.File.ReadAllText(filename);
                    //Console.WriteLine(contenido);
                    string filePath = fileChooser.Filename;
                    CargarJSONR(filePath);
                    }

                    fileChooser.Destroy();                   
        }
        }
    }


 private void CargarJSON(string filePath)
    {
        try
        {
            // Leer el contenido del archivo JSON
            string jsonContent = File.ReadAllText(filePath);

            // Deserializar el JSON a una lista de objetos
            var Users = JsonConvert.DeserializeObject<Usuarios[]>(jsonContent);
           
           Backend.Gestores.Estructuras.ListaSimple.LiberarMemoria();
            foreach (var usuarios in Users)
            {
                if (usuarios != null && !string.IsNullOrEmpty(usuarios.Nombres))
                        {                            
                            Backend.Gestores.Estructuras.ListaSimple.Insertar(usuarios.ID, usuarios.Nombres, usuarios.Apellidos, usuarios.Correo, usuarios.Contrasenia);
                        }
                        else
                        {
                            // Mostrar mensaje de error si algo falla
                            MessageDialog errorDialog = new MessageDialog(
                            this,
                            DialogFlags.Modal,
                            MessageType.Error,
                            ButtonsType.Ok,
                            $"El archivo JSON posee un formato incorrecto");
                            errorDialog.Run();
                            errorDialog.Destroy();
                        }
                }

            // Mostrar mensaje de éxito
            MessageDialog successDialog = new MessageDialog(
                this,
                DialogFlags.Modal,
                MessageType.Info,
                ButtonsType.Ok,
                "Archivo JSON cargado correctamente.");
            successDialog.Run();
            successDialog.Destroy();
        }
        catch (Exception ex)
        {
            // Mostrar mensaje de error si algo falla
            MessageDialog errorDialog = new MessageDialog(
                this,
                DialogFlags.Modal,
                MessageType.Error,
                ButtonsType.Ok,
                $"Error al cargar el archivo JSON: {ex.Message}");
            errorDialog.Run();
            errorDialog.Destroy();
        }
    }   
   
   private void CargarJSONV(string filePath)
   {
        try
        {
            // Leer el contenido del archivo JSON
            string jsonContent = File.ReadAllText(filePath);

            // Deserializar el JSON a una lista de objetos
            var Vehicle = JsonConvert.DeserializeObject<Vehiculos[]>(jsonContent);
           
            //Backend.Gestores.Estructuras.ListaDoble.LiberarMemoria();
            foreach (var vehiculos in Vehicle)
            {
                if (vehiculos != null && !string.IsNullOrEmpty(vehiculos.Marca))
                        {
                            
                            Backend.Gestores.Estructuras.ListaDoble.Insertar(vehiculos.ID, vehiculos.ID_Usuario, vehiculos.Marca, vehiculos.Modelo,vehiculos.Placa);      
                        }
                        else
                        {
                            // Mostrar mensaje de error si algo falla
                            MessageDialog errorDialog = new MessageDialog(
                            this,
                            DialogFlags.Modal,
                            MessageType.Error,
                            ButtonsType.Ok,
                            $"El archivo JSON posee un formato incorrecto");
                            errorDialog.Run();
                            errorDialog.Destroy();
                        }
                }

            // Mostrar mensaje de éxito
            MessageDialog successDialog = new MessageDialog(
                this,
                DialogFlags.Modal,
                MessageType.Info,
                ButtonsType.Ok,
                "Archivo JSON cargado correctamente.");
            successDialog.Run();
            successDialog.Destroy();
        }
        catch (Exception ex)
        {
            // Mostrar mensaje de error si algo falla
            MessageDialog errorDialog = new MessageDialog(
                this,
                DialogFlags.Modal,
                MessageType.Error,
                ButtonsType.Ok,
                $"Error al cargar el archivo JSON: {ex.Message}");
            errorDialog.Run();
            errorDialog.Destroy();
        }
    } 

     private void CargarJSONR(string filePath)
   {
        try
        {
            // Leer el contenido del archivo JSON
            string jsonContent = File.ReadAllText(filePath);

            // Deserializar el JSON a una lista de objetos
            var Rep = JsonConvert.DeserializeObject<Repuestos[]>(jsonContent);
           
            //Backend.Gestores.Estructuras.ListaDoble.LiberarMemoria();
            foreach (var repuestos in Rep)
            {
                if (repuestos != null && !string.IsNullOrEmpty(repuestos.Repuesto))
                        {
                            
                            Backend.Gestores.Estructuras.ListaCircular.Insertar(repuestos.ID, repuestos.Repuesto,repuestos.Detalles,repuestos.Costo);  
                               
                        }
                        else
                        {
                            // Mostrar mensaje de error si algo falla
                            MessageDialog errorDialog = new MessageDialog(
                            this,
                            DialogFlags.Modal,
                            MessageType.Error,
                            ButtonsType.Ok,
                            $"El archivo JSON posee un formato incorrecto");
                            errorDialog.Run();
                            errorDialog.Destroy();
                        }
                }

            // Mostrar mensaje de éxito
            MessageDialog successDialog = new MessageDialog(
                this,
                DialogFlags.Modal,
                MessageType.Info,
                ButtonsType.Ok,
                "Archivo JSON cargado correctamente.");
            successDialog.Run();
            successDialog.Destroy();
        }
        catch (Exception ex)
        {
            // Mostrar mensaje de error si algo falla
            MessageDialog errorDialog = new MessageDialog(
                this,
                DialogFlags.Modal,
                MessageType.Error,
                ButtonsType.Ok,
                $"Error al cargar el archivo JSON: {ex.Message}");
            errorDialog.Run();
            errorDialog.Destroy();
        }
    } 

    public class Usuarios
    {
        public int ID { get; set; }
        public string Nombres { get; set; }
        public string Apellidos { get; set; }
        public string Correo { get; set; }
        public string Contrasenia { get; set; }
    }
    
    public class Vehiculos
    {
        public int ID { get; set; }
        public int ID_Usuario { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public string Placa { get; set; }
    }

    public class Repuestos
    {
        public int ID { get; set; }
        public string Repuesto { get; set; }
        public string Detalles { get; set; }
        public float Costo { get; set; }
    }
}
