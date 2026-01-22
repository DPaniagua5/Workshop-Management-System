using System.Runtime.InteropServices;

namespace Backend.Estructuras.Cola
{
    public unsafe class Cola
    {
        private Nodo* frente;
        private Nodo* fin;


        //* Método constructor
        public Cola()
        {
            frente = null;
            fin = null;
        }


        //* Método para encolar 
        public void Encolar(int id, int idRepuesto, int idVehiculo, string detalles, float costo)
        {
            Nodo* nuevoNodo = (Nodo*)Marshal.AllocHGlobal(sizeof(Nodo));
            nuevoNodo->Id = id;
            nuevoNodo->IdRepuesto = idRepuesto;
            nuevoNodo->IdVehiculo = idVehiculo;
            nuevoNodo->Costo = costo;
            nuevoNodo->Siguiente = null;

            // Limpiar el buffer
            for (int i = 0; i < 100; i++)
            {
                nuevoNodo->Detalles[i] = '\0'; 
            }

            // Copiar el producto al buffer fijo
            for (int i = 0; i < detalles.Length && i < 50; i++)
            {
                nuevoNodo->Detalles[i] = detalles[i];
            }

            // Si la cola está vacía, el nuevo nodo es tanto el frente como el fin
            if (fin == null)
            {
                frente = nuevoNodo;
                fin = nuevoNodo;
            }
            else
            {
                // Si no está vacía, agregamos el nodo al final
                fin->Siguiente = nuevoNodo;
                fin = nuevoNodo;  // Actualizamos el fin de la cola
            }
        }


        //* Método para desencolar 
        public Nodo* Desencolar()
        {
            if (frente == null)
            {
                Console.WriteLine("La cola está vacía.");
                return null;
            }

            Nodo* nodoDesencolado = frente;
            frente = frente->Siguiente;  // El nuevo frente es el siguiente nodo

            // Si la cola se queda vacía, también actualizamos el fin
            if (frente == null)
            {
                fin = null;
            }

            // Liberar memoria del nodo desencolado
            Marshal.FreeHGlobal((IntPtr)nodoDesencolado);

            return nodoDesencolado;
        }


        //* Método para mostrar la cola
        public void Mostrar()
        {
            Nodo* actual = frente;
            while (actual != null)
            {
                string det = ObtenerDetalles(actual);
                Console.WriteLine($"ID: {actual->Id},Id repuesto: {actual->IdRepuesto}, Id vehiculo: {actual->IdVehiculo}, Detalles: {det}, Costo: {actual->Costo:C}");
                actual = actual->Siguiente;
            }
        }


        //* Método para obtener el producto del buffer fijo
        private string ObtenerDetalles(Nodo* nodo)
        {
            char[] detallesChars = new char[100];
            for (int i = 0; i < 100 && nodo->Detalles[i] != '\0'; i++)
            {
                detallesChars[i] = nodo->Detalles[i];
            }
            return new string(detallesChars).TrimEnd('\0');
        }

        public string GenerarGraphviz()
        {
            if (frente == null)
            {
                return "digraph G {\n    node [shape=record];\n    NULL [label = \"{NULL}\"];\n}\n";
            }

            Nodo* actual = frente;
            int index = 0;

            // Iniciamos el código Graphviz
            var graphviz = "digraph G {\n";
            graphviz += "    node [shape=record];\n";
            graphviz += "    rankdir=LR;\n";
            graphviz += "    subgraph cluster_0 {\n";
            graphviz += "        label = \"Servicios \n (Cola):\";\n";

            // Creación de los nodos
            graphviz += $"        Frente [label = \"{{<data> Frente}}\"];\n";
            while (actual != null)
            {
                string det = ObtenerDetalles(actual);
                graphviz += $"        n{index} [label = \"{{<data> Servicio {index+1} \\n ID: {actual->Id} \\n Id Repuesto: {actual->IdRepuesto}  \\n Id Vehiculo: {actual->IdVehiculo} \\n Detalles: {det} \\n costo: {actual->Costo} \\n}}\"];\n";
                actual = actual->Siguiente;
                index++;
            }
            graphviz += $"        Final [label = \"{{<data> Final}}\"];\n";
            //Creacion de los enlaces 
            graphviz += $"        Frente -> n0;\n";
            index = 0;
            actual = frente;
            for (int i = 0; actual != null && actual->Siguiente != null; i++)
            {
                graphviz += $"        n{i} -> n{i + 1};\n";
                index++;
                actual = actual->Siguiente;
            }
            graphviz += $"        n{index} -> Final;\n";
            graphviz += "    }\n";
            graphviz += "}\n";
            return graphviz;
        }


        //* Método para liberar memoria manualmente
        public void LiberarMemoria()
        {
            Nodo* actual = frente;
            while (actual != null)
            {
                Nodo* temp = actual;
                actual = actual->Siguiente;
                Marshal.FreeHGlobal((IntPtr)temp);
            }
            frente = null;
            fin = null;
        }
        
    }
}
