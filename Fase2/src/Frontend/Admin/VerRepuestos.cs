using Gtk;

using Backend.Estructuras.ArbolAVL;

namespace Frontend.Admin
{
public class VerRepuestos : Window
{
    private ComboBoxText comboBox;

    private ListBox listBoxRecorridos;
    private TreeView tabla;

    private ListStore modelo;

    public VerRepuestos() : base("AutoGest Pro - Visualización de Repuestos")
    {
        
        SetDefaultSize(500, 500);
        SetPosition(WindowPosition.Center);

        VBox vbox = new VBox(false, 15);
        vbox.BorderWidth = 10;

        // Título
        var title = new Label("VISUALIZACIÓN DE REPUESTOS");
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

        /*listBoxRecorridos = new ListBox();
        vbox.PackStart(listBoxRecorridos, true, true, 0);
        */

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

            TreeViewColumn columnaDetalles = new TreeViewColumn();
            columnaDetalles.Title = "Detalles";
            CellRendererText celdaDetalles = new CellRendererText();
            columnaDetalles.PackStart(celdaDetalles, true);
            columnaDetalles.AddAttribute(celdaDetalles, "text", 2);

            TreeViewColumn columnaCostos = new TreeViewColumn();
            columnaCostos.Title = "Costo";
            CellRendererText celdaCostos = new CellRendererText();
            columnaCostos.PackStart(celdaCostos, true);
            columnaCostos.AddAttribute(celdaCostos, "text", 3);


        //Se agregan las columnas a la tabla
            tabla.AppendColumn(columnaId);
            tabla.AppendColumn(columnaRepuestos);
            tabla.AppendColumn(columnaDetalles);
            tabla.AppendColumn(columnaCostos);
        // Se crea el modelo de la tabla
            modelo = new ListStore(typeof(int), typeof(string), typeof(string), typeof(double));
        // Agregar el modelo a la tabla
        tabla.Model = modelo;
        // Agregar el TreeView a la ventana
        vbox.PackStart(tabla, false, false, 0);
        //Botones
        Button btnAtras = new Button("Atrás");
        btnAtras.Clicked += OnAtrasClicked;
        vbox.PackStart(btnAtras, false, false, 0);
        
        Add(vbox);
        ModifyBg(StateType.Normal, new Gdk.Color(3, 11, 89 )); // Color de fondo para la ventana
        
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
                MostrarRecorrido("PreOrden");
            }
            else if (selectedItem == "IN-ORDEN")
            {
                MostrarRecorrido("InOrden");
            }
            else if (selectedItem == "POST-ORDEN")
            {
                MostrarRecorrido("PostOrden");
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

private void MostrarRecorrido(string tipoRecorrido)
        {
            /* Eliminar todas las filas del ListBox antes de agregar nuevas
            foreach (var row in listBoxRecorridos.Children)
            {
                listBoxRecorridos.Remove(row);
            }
                */
            // Limpiar el modelo de la tabla antes de agregar nuevos elementos
            modelo.Clear();
            // Obtener el árbol de repuestos de las variables
            var arbol = Backend.Gestores.Estructuras.arbolRepuestos;

            Nodo_Repuesto[] recorrido = null;

            // Seleccionar el tipo de recorrido
            switch (tipoRecorrido)
            {
                case "InOrden":
                    recorrido = arbol.TablaInOrden();
                    break;

                case "PreOrden":
                    recorrido = arbol.TablaPreOrden();
                    break;

                case "PostOrden":
                    recorrido = arbol.TablaPostOrden();
                    break;
                default:
                    // Manejar el caso de recorrido no válido
                    MessageDialog errorDialog = new MessageDialog(
                        this,
                        DialogFlags.Modal,
                        MessageType.Error,
                        ButtonsType.Ok,
                        "Tipo de recorrido no válido");
                    errorDialog.Run();
                    errorDialog.Destroy();
                    return;
            }

            foreach(var nodo in recorrido)
            {
                // Agregar una fila al modelo de la tabla
                modelo.AppendValues(nodo.Id, nodo.Repuesto, nodo.Detalles, nodo.Costo);
            }

        }
   private void OnAtrasClicked(object sender, EventArgs e)
    {
        GestionRepuestos repuestos = new GestionRepuestos();
        repuestos.ShowAll();
        this.Destroy();
    }
}
}