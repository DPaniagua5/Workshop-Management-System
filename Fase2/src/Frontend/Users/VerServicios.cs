using Gtk;
using Backend.Estructuras.ArbolBinario;
using System;

namespace Frontend.Users
{
public class VerServicios : Window
{
    private ComboBoxText comboBox;

    private TreeView tabla;

    private ListStore modelo;

        private List<Nodo_Servicio> inOrdenList;
        private List<Nodo_Servicio> preOrdenList;
        private List<Nodo_Servicio> postOrdenList;
    public VerServicios(List<Nodo_Servicio> inOrden, List<Nodo_Servicio> preOrden, List<Nodo_Servicio> postOrden) : base("AutoGest Pro - Visualización de Servicios")
    {
        inOrdenList = inOrden;
        preOrdenList = preOrden;
        postOrdenList = postOrden;

        SetDefaultSize(500, 500);
        SetPosition(WindowPosition.Center);

        VBox vbox = new VBox(false, 15);
        vbox.BorderWidth = 10;

        // Título
        var title = new Label("VISUALIZACIÓN DE SERVICIOS");
        title.ModifyFont(Pango.FontDescription.FromString("Sans Bold 18"));
        title.ModifyFg(StateType.Normal, new Gdk.Color(236, 240, 241)); // Color claro para el texto
        vbox.PackStart(title, false, false, 0);


// Selector de la tabla de repuestos
        comboBox = new ComboBoxText();

        // Agregar elementos a la lista
        comboBox.AppendText("PRE-ORDEN");
        comboBox.AppendText("IN-ORDEN");
        comboBox.AppendText("POST-ORDEN");

        vbox.PackStart(comboBox, false, false, 0);
        // Manejar la selección de elementos
        comboBox.Changed += OnComboBoxChanged;

        // Tabla
        tabla = new TreeView();
        // Se crean las columnas
        TreeViewColumn columnaId = new TreeViewColumn();
            columnaId.Title = "ID";
            CellRendererText celdaId = new CellRendererText();
            columnaId.PackStart(celdaId, true);
            columnaId.AddAttribute(celdaId, "text", 0);

            TreeViewColumn columnaRepuestos = new TreeViewColumn();
            columnaRepuestos.Title = "Repuesto";
            CellRendererText celdaRepuestos = new CellRendererText();
            columnaRepuestos.PackStart(celdaRepuestos, true);
            columnaRepuestos.AddAttribute(celdaRepuestos, "text", 1);

            TreeViewColumn columnaVehiculo = new TreeViewColumn();
            columnaVehiculo.Title = "Vehìculo";
            CellRendererText celdaVehiculo = new CellRendererText();
            columnaVehiculo.PackStart(celdaVehiculo, true);
            columnaVehiculo.AddAttribute(celdaVehiculo, "text", 2);
            
            TreeViewColumn columnaDetalles = new TreeViewColumn();
            columnaDetalles.Title = "Detalles";
            CellRendererText celdaDetalles = new CellRendererText();
            columnaDetalles.PackStart(celdaDetalles, true);
            columnaDetalles.AddAttribute(celdaDetalles, "text", 3);

            TreeViewColumn columnaCostos = new TreeViewColumn();
            columnaCostos.Title = "Costo";
            CellRendererText celdaCostos = new CellRendererText();
            columnaCostos.PackStart(celdaCostos, true);
            columnaCostos.AddAttribute(celdaCostos, "text", 4);


        //Se agregan las columnas a la tabla
            tabla.AppendColumn(columnaId);
            tabla.AppendColumn(columnaVehiculo);
            tabla.AppendColumn(columnaRepuestos);
            tabla.AppendColumn(columnaDetalles);
            tabla.AppendColumn(columnaCostos);
        // Se crea el modelo de la tabla
            modelo = new ListStore(typeof(int), typeof(int),typeof(int), typeof(string), typeof(double));
        // Agregar el modelo a la tabla
        tabla.Model = modelo;
        // Agregar el TreeView a la ventana
        vbox.PackStart(tabla, false, false, 0);


        //Botones
        Button btnAtras = new Button("Atrás");
        btnAtras.Clicked += OnAtrasClicked;
        vbox.PackStart(btnAtras, false, false, 0);
        
        Add(vbox);
        ModifyBg(StateType.Normal, new Gdk.Color(0, 120, 0 )); // Color de fondo para la ventana
        
        // Evento para cerrar la ventana
        DeleteEvent += delegate { Application.Quit(); };
        
    }

    private void OnComboBoxChanged(object sender, EventArgs e)
    {
        // Obtener el elemento seleccionado
        string selectedItem = comboBox.ActiveText;

        if (!string.IsNullOrEmpty(selectedItem))
        {
            if (selectedItem == "PRE-ORDEN")
            {
                MostrarRecorrido(preOrdenList);
            }
            else if (selectedItem == "IN-ORDEN")
            {
                MostrarRecorrido(inOrdenList);
            }
            else if (selectedItem == "POST-ORDEN")
            {
                MostrarRecorrido(postOrdenList);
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
                "Seleccione una opción válida");
            errorDialog.Run();
            errorDialog.Destroy();
        }
}

private void MostrarRecorrido(List<Nodo_Servicio> recorrido)
        {
            // Limpiar el modelo de la tabla antes de agregar nuevos elementos
            modelo.Clear();
            // Obtener el árbol de repuestos de las variables

            foreach(var servicio in recorrido)
            {
                // Agregar una fila al modelo de la tabla
                modelo.AppendValues(servicio.Id, servicio.Id_Repuesto,servicio.Id_Vehiculo,servicio.Detalles,servicio.Costo);
            }

        }
   private void OnAtrasClicked(object sender, EventArgs e)
    {
        UMenu menu = new UMenu();
        menu.ShowAll();
        this.Destroy();
    }
}
}