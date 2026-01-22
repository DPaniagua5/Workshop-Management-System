using Gtk;
using Backend.Utils;
using System;
using System.IO;
using Newtonsoft.Json;
using Backend.Estructuras.Blockchain;

namespace Frontend.Admin
{
public class AMenu : Window
{
    public AMenu() : base("AutoGest Pro - Menu Admin")
    {
        
        SetDefaultSize(500, 500);
        SetPosition(WindowPosition.Center);

        VBox vbox = new VBox(false, 15);
        vbox.BorderWidth = 10;

        // Título
        var title = new Label("MENU ADMINISTRADOR");
        title.ModifyFont(Pango.FontDescription.FromString("Sans Bold 18"));
        title.ModifyFg(StateType.Normal, new Gdk.Color(236, 240, 241)); // Color claro para el texto
        vbox.PackStart(title, false, false, 0);

        //Botones
        Button btnCargaMasiva = new Button("Carga Masiva");
        btnCargaMasiva.Clicked += OnCargaClicked;
        vbox.PackStart(btnCargaMasiva, false, false, 0);

        Button btnIUsuarios = new Button("Ingresar Usuarios");
        btnIUsuarios.Clicked += OnIUsuariosClicked;
        vbox.PackStart(btnIUsuarios, false, false, 0);

        Button btnVUsuarios = new Button("Ver Usuarios");
        btnVUsuarios.Clicked += OnVUsuariosClicked;
        vbox.PackStart(btnVUsuarios, false, false, 0);

        Button btnVRepuestos = new Button("Ver Repuestos");
        btnVRepuestos.Clicked += OnVRepuestosClicked;
        vbox.PackStart(btnVRepuestos, false, false, 0);

        Button btnServicios = new Button("Agregar Servicios");
        btnServicios.Clicked += OnAServiciosClicked;
        vbox.PackStart(btnServicios, false, false, 0);

        Button btnControl = new Button("Control de Logueo");
        btnControl.Clicked += OnControlClicked;
        vbox.PackStart(btnControl, false, false, 0);

        Button btnReportes = new Button ("Reportes");
        btnReportes.Clicked += OnVerReportesClicked;
        vbox.PackStart(btnReportes, false, false, 0);

        Button btnBackup = new Button("Generar Backup");
        btnBackup.Clicked += OnBackupClicked;
        vbox.PackStart(btnBackup, false, false, 0);

        Button btnLoadBackup = new Button("Cargar Backup");
        btnLoadBackup.Clicked += OnLoadBackupClicked;
        vbox.PackStart(btnLoadBackup, false, false, 0);


        Button btnAtras = new Button("Atrás");
        btnAtras.Clicked += OnAtrasClicked;
        vbox.PackStart(btnAtras, false, false, 0);
        
        Add(vbox);
        ModifyBg(StateType.Normal, new Gdk.Color(0, 120, 0 )); // Color de fondo para la ventana
        
        // Evento para cerrar la ventana
        DeleteEvent += delegate { Application.Quit(); };
        
    }

    private void OnVerReportesClicked(object sender, EventArgs e)
    {
        Reportes report = new Reportes();
        report.ShowAll();
        this.Hide();
    }

    private void OnIUsuariosClicked(object sender, EventArgs e)
    {
        IngresarUsuarios ingresarUsuarios = new IngresarUsuarios();
        ingresarUsuarios.ShowAll();
        this.Hide();
    }
    
    private void OnVUsuariosClicked(object sender, EventArgs e)
    {
        VerUsuarios ventana = new VerUsuarios();
        ventana.ShowAll();
        this.Hide();
    }
    private void OnControlClicked(object sender, EventArgs e)
    {
        Control control = new Control();
        control.ShowAll();
        this.Hide();
    }
    private void OnCargaClicked(object sender, EventArgs e)
    {
        CargasMasivas cargaMasiva = new CargasMasivas();
        cargaMasiva.ShowAll();
        this.Destroy();
    }
    private void OnVRepuestosClicked(object sender, EventArgs e)
    {
        VerRepuestos ver = new VerRepuestos();
        ver.ShowAll();
        this.Destroy();
    }
    private void OnAServiciosClicked(object sender, EventArgs e)
    {
        AgregarServicios agregarServicios = new AgregarServicios();
        agregarServicios.ShowAll();
        this.Destroy();
    }
   private void OnAtrasClicked(object sender, EventArgs e)
    {
        Frontend.Login.Login login = new Frontend.Login.Login();
        login.ShowAll();
        this.Destroy();
    }
         private void OnBackupClicked(object? sender, EventArgs e)
        {
            try 
            {
            Console.WriteLine("===================================================");
            Backend.Gestores.Estructuras.ListaVehiculos.GenerateFile();
            Backend.Gestores.Estructuras.arbolRepuestos.GenerateFile();
            Backend.Gestores.Estructuras.BlockChain.GenerateJsonFile();
           
            Console.WriteLine("===================================================");
            Console.WriteLine("Generando backup de vehiculos y repuestos (compresion);...........");
            HuffmanCompressor compressor = new HuffmanCompressor();
            compressor.Compress("Vehiculos");
            compressor.Compress("Repuestos");
            
            Console.WriteLine("===================================================");
            MessageDialog md = new MessageDialog(this, DialogFlags.Modal, MessageType.Info, ButtonsType.Ok, "Backup generado exitosamente.");
            md.Run();
            md.Destroy();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al generar el backup: " + ex.Message);
                MessageDialog md = new MessageDialog(this, DialogFlags.Modal, MessageType.Error, ButtonsType.Ok, "Error al generar el backup.");
                md.Run();
                md.Destroy();
            }

        }

        private void OnLoadBackupClicked(object? sender, EventArgs e)
        {
              Console.WriteLine("===================================================");
            Console.WriteLine("Cargando backup de usuarios...........");
            try
            {
            string filePath = "/home/andres/Documents/Andres/EDD/lab/[EDD]1S2025_202004777/Fase3/src/Reportes/BACKUP/Usuarios.json";
            /*string jsonContent = File.ReadAllText(filePath);

            var Users = JsonConvert.DeserializeObject(jsonContent);
            Console.WriteLine(Users);
            */
            Backend.Gestores.Estructuras.BlockChain.CargarBackup(filePath);

            // Mostrar mensaje de éxito
            MessageDialog successDialog = new MessageDialog(this,DialogFlags.Modal,MessageType.Info,ButtonsType.Ok,"Archivo JSON procesado correctamente.");
            successDialog.Run();
            successDialog.Destroy();
        }
        catch (Exception ex)
        {
            // Mostrar mensaje de error si algo falla
            MessageDialog errorDialog = new MessageDialog(this, DialogFlags.Modal, MessageType.Error, ButtonsType.Ok, $"Error al cargar el archivo JSON: {ex.Message}");
            errorDialog.Run();
            errorDialog.Destroy();
        }

            Console.WriteLine("===================================================");
            try
            {
            Console.WriteLine("===================================================");
            Console.WriteLine("Cargando backup de vehiculos...........");
            HuffmanCompressor compressor = new HuffmanCompressor();
            string decompressVehicule = compressor.Decompress("Vehiculos");
            
            string[] lineas = decompressVehicule.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string linea in lineas)
                {
                    string[] atributos = linea.Split(',');
                    if (atributos.Length == 5)
                    {
                        if (int.TryParse(atributos[0], out int id))
                        {
                            string idUsuario = atributos[1];
                            string marca = atributos[2];
                            string modelo = atributos[3];
                            string placa = atributos[4];
                            
                            Backend.Gestores.Estructuras.ListaVehiculos.Insertar(Convert.ToInt32(id), Convert.ToInt32(idUsuario), marca, Convert.ToInt32(modelo), placa);
                        }
                        else
                        {
                            Console.WriteLine($"Error: No se pudo parsear el ID en la línea: {linea}");
                        }
                    }
                    else
                    {
                        Console.WriteLine($"Error: Línea con formato incorrecto: {linea}");
                    }
                }
            Console.WriteLine("===================================================");
            

            Console.WriteLine("===================================================");
            Console.WriteLine("Cargando backup de repuestos...........");
            //HuffmanCompressor compressor = new HuffmanCompressor();
            string decompressRepuestos = compressor.Decompress("Repuestos");
            
            string[] lines = decompressRepuestos.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string line in lines)
                {
                    string[] atributos = line.Split(',');
                    if (atributos.Length == 4)
                    {
                        if (int.TryParse(atributos[0], out int id))
                        {
                            string idR = atributos[0];
                            string repuesto = atributos[1];
                            string detalles = atributos[2];
                            string costo = atributos[3];
                            
                            Backend.Gestores.Estructuras.arbolRepuestos.Insertar(Convert.ToInt32(idR), repuesto, detalles,Convert.ToDouble(costo));
                        }
                        else
                        {
                            Console.WriteLine($"Error: No se pudo parsear el ID en la línea: {line}");
                        }
                    }
                    else
                    {
                        Console.WriteLine($"Error: Línea con formato incorrecto: {line}");
                    }
                }
            Console.WriteLine("===================================================");


          

        }
            catch (Exception ex)
            {
                Console.WriteLine("Error al cargar el backup: " + ex.Message);
                MessageDialog md = new MessageDialog(this, DialogFlags.Modal, MessageType.Error, ButtonsType.Ok, "Error al cargar el backup.");
                md.Run();
                md.Destroy();
            }
        }


}
}