using System.Runtime.InteropServices;
using Gtk;

namespace Backend.Estructuras.Pila
{
    public unsafe class Pila
    {
        private Nodo* cima;
        public int IOrden = 1;

        //* Método constructor
        public Pila()
        {
            cima = null;
        }


        //* Método para apilar
        public void Apilar(string id, int idOrden, float total)
        {
            Nodo* nuevoNodo = (Nodo*)Marshal.AllocHGlobal(sizeof(Nodo));
            //nuevoNodo->Id = id;

            nuevoNodo->ID_Orden = IOrden;
            nuevoNodo->Total = total;
            nuevoNodo->Siguiente = cima;

            // Limpiar el buffer
            for (int i = 0; i < 50; i++)
            {
                nuevoNodo->Id[i] = '\0';
            }
            IOrden++;
            // Copiar el producto al buffer fijo
            for (int i = 0; i < id.Length && i < 50; i++)
            {
                nuevoNodo->Id[i] = id[i];
            }

            // Actualizamos la cima de la pila para que apunte al nuevo nodo
            cima = nuevoNodo;
        }


        //* Método para desapilar
        public int Desapilar()
        {
            if (cima == null)
            {
                return 0;
            }
            else
            {
            Nodo* nodoDesapilado = cima;
            cima = cima->Siguiente;  // La nueva cima es el siguiente nodo en la lista

            // Liberar memoria del nodo desapilado
            Marshal.FreeHGlobal((IntPtr)nodoDesapilado);
            return 1;
            }
            
        }


        //* Método para mostrar la pila
        public void Mostrar()
        {
            Nodo* actual = cima;
                string numeroId = ObtenerId(actual);
                Console.WriteLine($"ID: {numeroId}, ID_Orden: {actual->ID_Orden}, Total: {actual->Total}");
                actual = actual->Siguiente;
            
        }

        public string ObtenerIdF()
        {
            if (cima == null)
            {
                return "NULL";
            }
            else
            {
                return ObtenerId(cima);
            }
        }
        //* Método para obtener el producto del buffer fijo
        private string ObtenerId(Nodo* nodo)
        {
            char[] nombreChars = new char[50];
            for (int i = 0; i < 50 && nodo->Id[i] != '\0'; i++)
            {
                nombreChars[i] = (char)nodo->Id[i];
            }
            return new string(nombreChars).TrimEnd('\0');
        }
        public string ObtenerIdO()
        {
            if (cima == null)
            {
                return "NULL";
            }
            else
            {
                return cima->ID_Orden.ToString();
            }
        }
        public string ObtenerTotal()
        {
            if (cima == null)
            {
                return "NULL";
            }
            else
            {
                return cima->Total.ToString();
            }
        }
        


        //* Método para generar el código Graphviz de la pila
        public string GenerarGraphviz()
        {
            // Si la pila está vacía, mostramos solo un nodo con "NULL"
            if (cima == null)
            {
                return "digraph G {\n    node [shape=record];\n    NULL [label = \"{NULL}\"];\n}\n";
            }

            // Iniciamos el código Graphviz
            var graphviz = "digraph G {\n";
            graphviz += "    node [shape=record];\n";
            graphviz += "    rankdir=TB;\n";  // Definir el flujo de arriba hacia abajo para la pila
            graphviz += "    subgraph cluster_0 {\n";
            graphviz += "        label = \"Pila\";\n";

            // Iterar sobre los nodos de la pila y construir la representación Graphviz
            Nodo* actual = cima;
            int index = 0;

            while (actual != null)
            {
                string nombreId = ObtenerId(actual);
                graphviz += $"        n{index} [label = \"{{<data> ID: {nombreId} \n ID_Orden: {actual->ID_Orden} \n Total: {actual->Total:C} \n }}\"];\n";
                actual = actual->Siguiente;
                index++;
            }

            // Conectar los nodos (de arriba hacia abajo, representando el orden de la pila)
            actual = cima;
            for (int i = 0; actual != null && actual->Siguiente != null; i++)
            {
                graphviz += $"        n{i} -> n{i + 1};\n";
                actual = actual->Siguiente;
            }

            graphviz += "    }\n";
            graphviz += "}\n";
            return graphviz;
        }


        //* Método para liberar memoria manualmente
        public void LiberarMemoria()
        {
            Nodo* actual = cima;
            while (actual != null)
            {
                Nodo* temp = actual;
                actual = actual->Siguiente;
                Marshal.FreeHGlobal((IntPtr)temp);
            }
            cima = null;
        }
    }
}