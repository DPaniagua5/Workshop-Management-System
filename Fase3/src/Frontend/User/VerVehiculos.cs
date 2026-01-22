using Gtk;
using Backend.Estructuras.ListaDoble;

namespace Frontend.User
{
public class VerVehiculos : Window

{
     private TreeView tabla;

    private ListStore modelo;
    public VerVehiculos() : base("AutoGest Pro - Visualización de Vehiculos")
    {
        
        SetDefaultSize(500, 500);
        SetPosition(WindowPosition.Center);

        VBox vbox = new VBox(false, 15);
        vbox.BorderWidth = 10;

        // Título
        var title = new Label("VISUALIZACIÓN DE VEHICULOS");
        title.ModifyFont(Pango.FontDescription.FromString("Sans Bold 18"));
        title.ModifyFg(StateType.Normal, new Gdk.Color(236, 240, 241)); // Color claro para el texto
        vbox.PackStart(title, false, false, 0);

        int idUsuario = Backend.Gestores.Estructuras.idUsuario;

        List<int> List_Ids_vehiculos = Backend.Gestores.Estructuras.ListaVehiculos.ListarVehiculos_Usuario(idUsuario);


         tabla = new TreeView();
        // Se crean las columnas
        TreeViewColumn columnaId = new TreeViewColumn();
            columnaId.Title = "ID";
            CellRendererText celdaId = new CellRendererText();
            columnaId.PackStart(celdaId, true);
            columnaId.AddAttribute(celdaId, "text", 0);

            TreeViewColumn columnaIdV = new TreeViewColumn();
            columnaIdV.Title = "Id Vehiculo";
            CellRendererText celdaIdV = new CellRendererText();
            columnaIdV.PackStart(celdaIdV, true);
            columnaIdV.AddAttribute(celdaIdV, "text", 1);

            TreeViewColumn columnaMarca = new TreeViewColumn();
            columnaMarca.Title = "Marca";
            CellRendererText celdaMarca = new CellRendererText();
            columnaMarca.PackStart(celdaMarca, true);
            columnaMarca.AddAttribute(celdaMarca, "text", 2);
            
            TreeViewColumn columnaModelo = new TreeViewColumn();
            columnaModelo.Title = "Modelo";
            CellRendererText celdaModelo = new CellRendererText();
            columnaModelo.PackStart(celdaModelo, true);
            columnaModelo.AddAttribute(celdaModelo, "text", 3);

            TreeViewColumn columnaPlaca = new TreeViewColumn();
            columnaPlaca.Title = "Placa";
            CellRendererText celdaPlaca = new CellRendererText();
            columnaPlaca.PackStart(celdaPlaca, true);
            columnaPlaca.AddAttribute(celdaPlaca, "text", 4);


        //Se agregan las columnas a la tabla
            tabla.AppendColumn(columnaId);
            tabla.AppendColumn(columnaMarca);
            tabla.AppendColumn(columnaIdV);
            tabla.AppendColumn(columnaModelo);
            tabla.AppendColumn(columnaPlaca);
        // Se crea el modelo de la tabla
            modelo = new ListStore(typeof(int), typeof(int),typeof(string), typeof(int), typeof(string));
        // Agregar el modelo a la tabla
        tabla.Model = modelo;
        // Agregar el TreeView a la ventana
        vbox.PackStart(tabla, false, false, 0);

        modelo.Clear();


        for (int i = 0; i < List_Ids_vehiculos.Count; i++)
        {
            int numV = Convert.ToInt32(List_Ids_vehiculos[i]);
            string respV = Backend.Gestores.Estructuras.ListaVehiculos.MostrarVehiculos(numV);
            string[] partes = respV.Split(',');
            int id = Convert.ToInt32(partes[0]);
            int idUsuarioV = Convert.ToInt32(partes[1]);
            string marca = partes[2];
            int modeloV = Convert.ToInt32(partes[3]);
            string placa = partes[4];
            modelo.AppendValues(id, idUsuarioV, marca, modeloV, placa);
            Console.WriteLine(respV);
        }

        //Botones
        Button btnAtras = new Button("Atrás");
        btnAtras.Clicked += OnAtrasClicked;
        vbox.PackStart(btnAtras, false, false, 0);
        
        Add(vbox);
        ModifyBg(StateType.Normal, new Gdk.Color(3, 11, 89 )); // Color de fondo para la ventana
        
        // Evento para cerrar la ventana
        DeleteEvent += delegate { Application.Quit(); };
        
    }


   private void OnAtrasClicked(object sender, EventArgs e)
    {
        UMenu menu = new UMenu();
        menu.ShowAll();
        this.Destroy();
    }
}
}
