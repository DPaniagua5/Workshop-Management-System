using System;
using System.Runtime.InteropServices;

namespace Backend.Estructuras.ListaCircular
{
    public unsafe class ListaCircular
    {
        private Node* head;

        public ListaCircular()
        {
            head = null;
        }

        public void Insertar(int id, string repuestos, string detalles, float costo)
        {
            Node* nuevoNodo = (Node*)Marshal.AllocHGlobal(sizeof(Node));
            *nuevoNodo = new Node(id, repuestos, detalles, costo);

            if (head == null)
            {
                head = nuevoNodo;
                head->Next = head; // Apunta a sí mismo
            }
            else
            {
                Node* temp = head;
                while (temp->Next != head)
                {
                    temp = temp->Next;
                }
                temp->Next = nuevoNodo;
                nuevoNodo->Next = head;
            }
        }

        public void InsertMatriz()
        {
            if (head == null) return;

            Node* temp = head;
            do
            {
                //Backend.Gestores.Estructuras.encabezado.insertar_nodoEncabezado(temp->Id);
                temp = temp->Next;
            } while (temp != head);
        }

        private string ObtenerRepuesto(Node* nodo)
        {
            char[] repuestoChars = new char[50];
            for (int i = 0; i < 50 && nodo->Repuesto[i] != '\0'; i++)
            {
                repuestoChars[i] = nodo->Repuesto[i];
            }
            return new string(repuestoChars).TrimEnd('\0');
        }
        private string ObtenerDetalle(Node* nodo)
        {
            char[] detalleChars = new char[100];
            for (int i = 0; i < 100 && nodo->Detalles[i] != '\0'; i++)
            {
                detalleChars[i] = nodo->Detalles[i];
            }
            return new string(detalleChars).TrimEnd('\0');
        }


        public void Eliminar(int id)
        {
            if (head == null) return;

            if (head->Id == id && head->Next == head)
            {
                Marshal.FreeHGlobal((IntPtr)head);
                head = null;
                return;
            }

            Node* temp = head;
            Node* prev = null;
            do
            {
                if (temp->Id == id)
                {
                    if (prev != null)
                    {
                        prev->Next = temp->Next;
                    }
                    else
                    {
                        Node* last = head;
                        while (last->Next != head)
                        {
                            last = last->Next;
                        }
                        head = head->Next;
                        last->Next = head;
                    }
                    Marshal.FreeHGlobal((IntPtr)temp);
                    return;
                }
                prev = temp;
                temp = temp->Next;
            } while (temp != head);
        }

        public void Mostrar()
        {
            if (head == null)
            {
                Console.WriteLine("Lista vacía.");
                return;
            }

            Node* temp = head;
            do
            {
                Console.WriteLine(temp->ToString());
                temp = temp->Next;
            } while (temp != head);
        }

        public float BuscarCostoId(float id)
        {
            if (head == null) return 0;

            Node* temp = head;
            do
            {
                if (temp->Id == id)
                {
                    return temp->Costo;
                }
                temp = temp->Next;
            } while (temp != head);

            return 0;
        }
        public int BuscarId(int id)
        {
            if (head == null) return 0;

            Node* temp = head;
            do
            {
                if (temp->Id == id)
                {
                    return 1;
                }
                temp = temp->Next;
            } while (temp != head);

            return 0;
        }
        public string GenerarGraphviz()
        {
            if (head == null)
            {
                return "digraph G {\n    node [shape=record];\n    NULL [label = \"{NULL}\"];\n}\n";
            }

            var graphviz = "digraph G {\n";
            graphviz += "    node [shape=record];\n";
            graphviz += "    rankdir=LR;\n";
            graphviz += "    subgraph cluster_0 {\n";
            graphviz += "        label = \"Repuestos \n (Lista Circular):\";\n";

            // Iterar sobre los nodos de la lista y construir la representación Graphviz
            Node* actual = head;
            int index = 0;

            do
            {
                string Repuest = ObtenerRepuesto(actual);
                string Detalle = ObtenerDetalle(actual);
                float Cost = actual->Costo;
                graphviz += $"        n{index} [label = \"{{<data> ID: {actual->Id} \\n Repuesto: {Repuest}  \\n Detalles: {Detalle} \\n Costo: {Cost} \\n }}\"];\n";
                actual = actual->Next;
                index++;
            } while (actual != head);

            // Creacion de enlaces
            actual = head;
            int numnodo = 0;
            while (actual != null && actual->Next != head)
            {
                graphviz += $"        n{numnodo} -> n{numnodo+1};\n";
                actual = actual->Next;
                numnodo++;
            }

            // Enlace del último nodo con el primero
            graphviz += $"        n{numnodo} -> n0[constraint=false];\n";
            graphviz += "    }\n";
            graphviz += "}\n";
            return graphviz;
        }
        public void InsertarMatriz()
        {
            if (head == null) return;

            Node* temp = head;
            do
            {
                
                //Backend.Gestores.Estructuras.matriz.insertar_nodoEncabezado(temp->Id);
                temp = temp->Next;
            } while (temp != head);
        }

        ~ListaCircular()
        {
            if (head == null) return;

            Node* temp = head;
            do
            {
                Node* next = temp->Next;
                Marshal.FreeHGlobal((IntPtr)temp);
                temp = next;
            } while (temp != head);
        }
    }
}