using Gtk;
using Backend.Estructuras.ArbolBinario;

using System;

namespace Frontend.User
{
public class VerFacturas : Window
{
      private TreeView tabla;

    private ListStore modelo;

    public VerFacturas() : base("AutoGest Pro - Visualización de Facturas")
    {

        SetDefaultSize(500, 500);
        SetPosition(WindowPosition.Center);

        VBox vbox = new VBox(false, 15);
        vbox.BorderWidth = 10;

        // Título
        var title = new Label("VISUALIZACIÓN DE FACTURAS");
        title.ModifyFont(Pango.FontDescription.FromString("Sans Bold 18"));
        title.ModifyFg(StateType.Normal, new Gdk.Color(236, 240, 241)); // Color claro para el texto
        vbox.PackStart(title, false, false, 0);


        // Tabla
        tabla = new TreeView();
        // Se crean las columnas
        TreeViewColumn columnaId = new TreeViewColumn();
            columnaId.Title = "ID";
            CellRendererText celdaId = new CellRendererText();
            columnaId.PackStart(celdaId, true);
            columnaId.AddAttribute(celdaId, "text", 0);

            TreeViewColumn columnaOrden = new TreeViewColumn();
            columnaOrden.Title = "Orden";
            CellRendererText celdaOrden = new CellRendererText();
            columnaOrden.PackStart(celdaOrden, true);
            columnaOrden.AddAttribute(celdaOrden, "text", 1);

            TreeViewColumn columnaFecha = new TreeViewColumn();
            columnaFecha.Title = "Fecha";
            CellRendererText celdaIdFecha = new CellRendererText();
            columnaFecha.PackStart(celdaIdFecha, true);
            columnaFecha.AddAttribute(celdaIdFecha, "text", 3);

            TreeViewColumn columnaTotal = new TreeViewColumn();
            columnaTotal.Title = "Total";
            CellRendererText celdaTotal = new CellRendererText();
            columnaTotal.PackStart(celdaTotal, true);
            columnaTotal.AddAttribute(celdaTotal, "text", 2);
                 
            TreeViewColumn columnaPago = new TreeViewColumn();
            columnaPago.Title = "Metodo de Pago";
            CellRendererText celdaPago = new CellRendererText();
            columnaPago.PackStart(celdaPago, true);
            columnaPago.AddAttribute(celdaPago, "text", 4);


        //Se agregan las columnas a la tabla
            tabla.AppendColumn(columnaId);
            tabla.AppendColumn(columnaTotal);
            tabla.AppendColumn(columnaOrden);
            tabla.AppendColumn(columnaFecha);
            tabla.AppendColumn(columnaPago);
        // Se crea el modelo de la tabla
            modelo = new ListStore(typeof(int), typeof(int),typeof(double), typeof(string), typeof(string));
        // Agregar el modelo a la tabla
        tabla.Model = modelo;
        // Agregar el TreeView a la ventana
        vbox.PackStart(tabla, false, false, 0);

         modelo.Clear();

            int idUsuario = Backend.Gestores.Estructuras.idUsuario;

            List<int> List_Ids_vehiculos = Backend.Gestores.Estructuras.ListaVehiculos.ListarVehiculos_Usuario(idUsuario);
            
            
            //DEVUELVE UNA LISTA CON LOS ID DE LOS SERVICIOS (MISMO QUE LA FACTURA) DE LOS VEHICULOS DEL USUARIO
            List<int> List_Servicios_Usuarios = Backend.Gestores.Estructuras.arbolServicios.Servicios_Vehiculos(List_Ids_vehiculos);

            for( int i = 0; i < List_Servicios_Usuarios.Count; i++)
            {
                int idFactura = List_Servicios_Usuarios[i];
                string resp = Backend.Gestores.Estructuras.arbolFacturas.EncontrarId(idFactura);
                string[] partes = resp.Split(',');
                int id = Convert.ToInt32(partes[0]);
                int idOrden = Convert.ToInt32(partes[1]);
                double total = Convert.ToDouble(partes[2]);
                string fecha = partes[3];
                string metodoPago = partes[4];
                modelo.AppendValues(id, idOrden, total, fecha, metodoPago);
                Console.WriteLine(resp);
            }

        //Botones
        Button btnAtras = new Button("Atrás");
        btnAtras.Clicked += OnAtrasClicked;
        vbox.PackStart(btnAtras, false, false, 0);
        
        Add(vbox);
        ModifyBg(StateType.Normal, new Gdk.Color(3, 11, 89)); // Color de fondo para la ventana
        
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