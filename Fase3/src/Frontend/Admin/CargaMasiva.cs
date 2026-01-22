using Gtk;
using System;
using System.IO;
using Newtonsoft.Json;

namespace Frontend.Admin
{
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
        comboBox.AppendText("Servicios");

        vbox.PackStart(comboBox, false, false, 0);
        // Manejar la selección de elementos
        comboBox.Changed += OnComboBoxChanged;

       // Botones
        Button btnAtras = new Button("Atras");
        btnAtras.Clicked += OnSalirClicked;
        vbox.PackStart(btnAtras, false, false, 0);

        Add(vbox);
        ModifyBg(StateType.Normal, new Gdk.Color(0, 120, 0 )); // Color de fondo para la ventana
        // Evento para cerrar la ventana
        DeleteEvent += delegate { Application.Quit(); };
        
    }
    // Eventos
    private void OnSalirClicked(object sender, EventArgs e)
    {   
        AMenu salir = new AMenu();
        salir.ShowAll();
        this.Destroy();
    }

    private void OnComboBoxChanged(object sender, EventArgs e)
    {
        string directorioInicial = @"/home/andres/Documents/Andres/EDD/lab/[EDD]1S2025_202004777/Fase3/ArchivosPrueba";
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
                    string filePath = fileChooser.Filename;
                    CargarJSONR(filePath);
                    }

                    fileChooser.Destroy();                   
        }
        else if (selectedItem == "Servicios")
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
                    string filePath = fileChooser.Filename;
                    CargarJSONS(filePath);
                    }

                    fileChooser.Destroy();            
        }
        }
        else
        {
            // Mostrar mensaje de error si algo falla
            MessageDialog errorDialog = new MessageDialog(
                this,
                DialogFlags.Modal,
                MessageType.Error,
                ButtonsType.Ok,
                "Seleccione un archivo JSON");
            errorDialog.Run();
            errorDialog.Destroy();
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
           
            foreach (var usuarios in Users)
            {
                if (usuarios != null && !string.IsNullOrEmpty(usuarios.Nombres))
                        { 
                            if(Backend.Gestores.Estructuras.BlockChain.ValidarID(usuarios.ID) == false)
                            {
                            Backend.Gestores.Estructuras.BlockChain.AddBlock(usuarios.ID, usuarios.Nombres, usuarios.Apellidos, usuarios.Correo, usuarios.Edad, usuarios.Contrasenia);
                            }
                            else
                            {
                                // Mostrar mensaje de error si algo falla
                                MessageDialog errorDialog = new MessageDialog(
                                this,
                                DialogFlags.Modal,
                                MessageType.Error,
                                ButtonsType.Ok,
                                $"Usuario con ID: {usuarios.ID} no se agregó por tener ID repetido");
                                errorDialog.Run();
                                errorDialog.Destroy();
                            }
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
                "Archivo JSON procesado correctamente.");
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
                        if(Backend.Gestores.Estructuras.ListaVehiculos.ExisteVehiculo(vehiculos.ID) == false && Backend.Gestores.Estructuras.BlockChain.ValidarID(vehiculos.ID_Usuario) == true)
                        {   
                            Backend.Gestores.Estructuras.ListaVehiculos.Insertar(vehiculos.ID, vehiculos.ID_Usuario, vehiculos.Marca, Convert.ToInt32(vehiculos.Modelo),vehiculos.Placa);      
                        } 
                        else if(Backend.Gestores.Estructuras.ListaVehiculos.ExisteVehiculo(vehiculos.ID) == true)
                        {   
                        MessageDialog errorDialog = new MessageDialog(
                            this,
                            DialogFlags.Modal,
                            MessageType.Error,
                            ButtonsType.Ok,
                            $"Vehículo con ID: {vehiculos.ID} no se agregó por tener ID repetido");
                            errorDialog.Run();
                            errorDialog.Destroy();
                        }
                        else if(Backend.Gestores.Estructuras.BlockChain.ValidarID(vehiculos.ID_Usuario) == false)
                        {
                            MessageDialog errorDialog = new MessageDialog(
                            this,
                            DialogFlags.Modal,
                            MessageType.Error,
                            ButtonsType.Ok,
                            $"Vehículo con ID: {vehiculos.ID} no se agregó por tener ID de usuario inexistente");
                            errorDialog.Run();
                            errorDialog.Destroy();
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
            }
            // Mostrar mensaje de éxito
            MessageDialog successDialog = new MessageDialog(
                this,
                DialogFlags.Modal,
                MessageType.Info,
                ButtonsType.Ok,
                "Archivo JSON procesado correctamente.");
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

    private void CargarJSONS(string filePath)
   {
        try
        {
            // Leer el contenido del archivo JSON
            string jsonContent = File.ReadAllText(filePath);

            // Deserializar el JSON a una lista de objetos
            var service = JsonConvert.DeserializeObject<Servicios[]>(jsonContent);
           
            //Backend.Gestores.Estructuras.ListaDoble.LiberarMemoria();
            foreach (var servicios in service)
            {
                if (servicios != null && !string.IsNullOrEmpty(servicios.Detalles))
                        {
        //Console.WriteLine($"ID: {servicios.ID} Repuesto: {servicios.Id_Repuesto} Vehi: {servicios.Id_Vehiculo} Detalle {servicios.Detalles} Costo: {servicios.Costo}");
                            
                    
                        if(Backend.Gestores.Estructuras.ListaVehiculos.ExisteVehiculo(servicios.Id_Vehiculo) == true 
                                    && Backend.Gestores.Estructuras.arbolRepuestos.Buscar(servicios.Id_Repuesto) != "0") 
                                    //&& Backend.Gestores.Estructuras.arbolServicios.Buscar(servicios.ID) = false)
                        {   
                            Backend.Gestores.Estructuras.arbolServicios.Insertar(servicios.ID, servicios.Id_Repuesto, servicios.Id_Vehiculo, servicios.Detalles, servicios.Costo);      
                            double total = Backend.Gestores.Estructuras.arbolRepuestos.BuscarCosto(servicios.Id_Repuesto) + servicios.Costo;
                            Backend.Gestores.Estructuras.arbolFacturas.Insert(servicios.ID, servicios.ID, total, DateTime.Now.ToString("dd-MM-yyyy"), "Efectivo");
                        
                        //GRAFO NO DIRIGiDO
                            Backend.Gestores.Estructuras.grafo.Insertar("V"+servicios.Id_Vehiculo.ToString(), "R"+servicios.Id_Repuesto.ToString());
                        } 
                        else if(Backend.Gestores.Estructuras.ListaVehiculos.ExisteVehiculo(servicios.Id_Vehiculo) == false)
                        {   
                        MessageDialog errorDialog = new MessageDialog(
                            this,
                            DialogFlags.Modal,
                            MessageType.Error,
                            ButtonsType.Ok,
                            $"Servicio no creado, el vehículo con ID: {servicios.Id_Vehiculo} no existe");
                            errorDialog.Run();
                            errorDialog.Destroy();
                        }
                        else if(Backend.Gestores.Estructuras.arbolRepuestos.Buscar(servicios.Id_Repuesto) == "0")
                        {
                            MessageDialog errorDialog = new MessageDialog(
                            this,
                            DialogFlags.Modal,
                            MessageType.Error,
                            ButtonsType.Ok,
                            $"Servicio no creado, el repuesto con ID: {servicios.Id_Repuesto} no existe");
                            errorDialog.Run();
                            errorDialog.Destroy();
                        
                        }else if(Backend.Gestores.Estructuras.arbolServicios.Buscar(servicios.ID) == "0")
                        {
                            MessageDialog errorDialog = new MessageDialog(
                            this,
                            DialogFlags.Modal,
                            MessageType.Error,
                            ButtonsType.Ok,
                            $"Servicio no creado, el servicio con ID: {servicios.ID} está repetido");
                            errorDialog.Run();
                            errorDialog.Destroy();
                        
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
            }
            
            // Mostrar mensaje de éxito
            MessageDialog successDialog = new MessageDialog(
                this,
                DialogFlags.Modal,
                MessageType.Info,
                ButtonsType.Ok,
                "Archivo JSON procesado correctamente.");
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
           
            foreach (var repuestos in Rep)
            {
                if (repuestos != null && !string.IsNullOrEmpty(repuestos.Repuesto))
                        {
                        if(Backend.Gestores.Estructuras.arbolRepuestos.Buscar(repuestos.ID) =="0")
                        {
                            Backend.Gestores.Estructuras.arbolRepuestos.Insertar(repuestos.ID, repuestos.Repuesto,repuestos.Detalles,repuestos.Costo);
                        }else
                        {
                            MessageDialog errorDialog = new MessageDialog(
                            this,
                            DialogFlags.Modal,
                            MessageType.Error,
                            ButtonsType.Ok,
                            $"Repuesto repetido con id: {repuestos.ID} no ingresado.");
                            errorDialog.Run();
                            errorDialog.Destroy();
                        } 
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
                "Archivo JSON procesado correctamente.");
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
        public int Edad { get; set; }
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
        public double Costo { get; set; }
    }
    public class Servicios
    {
        public int ID { get; set; }
        public int Id_Repuesto { get; set; }
        public int Id_Vehiculo { get; set; }
        public string Detalles { get; set; }
        public double Costo { get; set; }

    }
}
}
