using Gtk;
using Backend.Estructuras.ArbolB; 
using System;
using System.Collections.Generic;

namespace Frontend.Users
{
public class VerFacturas : Window
{

    private TreeView tabla;

    private ListStore modelo;
    private List<Factura> facturas;
    public VerFacturas(List<Factura> listaFacturas) : base("AutoGest Pro - Visualización de Facturas")
    {
        facturas = listaFacturas;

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

            TreeViewColumn columnaTotal = new TreeViewColumn();
            columnaTotal.Title = "Total";
            CellRendererText celdaTotal = new CellRendererText();
            columnaTotal.PackStart(celdaTotal, true);
            columnaTotal.AddAttribute(celdaTotal, "text", 2);


        //Se agregan las columnas a la tabla
            tabla.AppendColumn(columnaId);
            tabla.AppendColumn(columnaOrden);
            tabla.AppendColumn(columnaTotal);
        // Se crea el modelo de la tabla
            modelo = new ListStore(typeof(int), typeof(int), typeof(double));
        // Agregar el modelo a la tabla
        tabla.Model = modelo;
        // Agregar el TreeView a la ventana
        vbox.PackStart(tabla, false, false, 0);

        //Botones
        Button btnActualizar = new Button("Mostrar Facturas");
        btnActualizar.Clicked += OnActualizarClicked;
        vbox.PackStart(btnActualizar, false, false, 0);
        
        Button btnAtras = new Button("Atrás");
        btnAtras.Clicked += OnAtrasClicked;
        vbox.PackStart(btnAtras, false, false, 0);
        
        Add(vbox);
        ModifyBg(StateType.Normal, new Gdk.Color(0, 120, 0 )); // Color de fondo para la ventana
        
        // Evento para cerrar la ventana
        DeleteEvent += delegate { Application.Quit(); };
        
    }

    private void OnActualizarClicked(object sender, EventArgs e)
    {
        modelo.Clear();
        foreach (var factura in facturas)
        {
            modelo.AppendValues(factura.Id, factura.Id_Servicio, factura.Total);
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