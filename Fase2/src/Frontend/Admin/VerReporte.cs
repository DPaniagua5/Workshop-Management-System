using Gtk;
using System;
using System.IO;

namespace Frontend.Reportes
{
public class VerReporte : Window
    {
        public VerReporte(string nombreReporte) : base("AutoGest Pro - Ver Reporte")
        {
            // Crear un contenedor para los elementos
            Box vbox = new Box(Orientation.Vertical, 5);

            // Etiqueta para mostrar instrucciones
            Label label = new Label("Reporte generado:");
            vbox.PackStart(label, false, false, 0);

            // Construir la ruta completa de la imagen
            string rutaImagen = "/home/andres/Documents/Andres/EDD/lab/[EDD]1S2025_202004777/Fase2/src/Reportes/" + nombreReporte;

            // Crear un widget Image para mostrar la imagen
            var imagen = new Image();

            // Intentar cargar la imagen desde la ruta proporcionada
            try
            {
                if (File.Exists(rutaImagen)) 
                {
                    imagen.Pixbuf = new Gdk.Pixbuf(rutaImagen); // Cargar la imagen
                    ScrolledWindow scroll = new ScrolledWindow();
                    scroll.Add(imagen);

                    // Agregar el ScrolledWindow a la ventana
                    Add(scroll);
                }
                else
                {
                    label.Text = "Error al cargar la imagen.";
                }
            }
            catch (Exception ex)
            {
                label.Text = "Error al cargar la imagen.";
            }

            // Añadir la imagen al contenedor
            vbox.PackStart(imagen, false, false, 0);

            // Añadir el contenedor a la ventana
            Add(vbox);

            // Configuración de la ventana
            SetDefaultSize(800, 600);
            SetPosition(WindowPosition.Center);
            ModifyBg(StateType.Normal, new Gdk.Color(3, 11, 89 ));

            // Mostrar la ventana
            ShowAll();
            
            this.DeleteEvent += OnDeleteEvent;
        }
                    //Evento para cerrar la ventana
    private void OnDeleteEvent(object sender, DeleteEventArgs args)
    {
        this.Destroy(); // Cierra la ventana VerReporte
        args.RetVal = true; // Cancela el cierre predeterminado de la ventana
    }
    }
}