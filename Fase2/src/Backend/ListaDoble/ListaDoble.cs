using System;
using System.Runtime.InteropServices;
using Cairo;
using Gtk;
using Backend.Gestores;

namespace Backend.Estructuras.ListaDoble
{
    public unsafe class ListaDoble
    {
        private Node* head;
        private Node* tail;

        public ListaDoble()
        {
            head = null;
            tail = null;
        }

        public void Insertar(int id, int idusuario, string marca, string modelo, string placa)
        {
            //Backend.Gestores.Estructuras.ListaSimple.ValidarID
            if(Backend.Gestores.Estructuras.ListaSimple.ValidarID(idusuario) == true &&  ValidarID(id) == false )
            {
            Node* nuevoNodo = (Node*)NativeMemory.Alloc((nuint)sizeof(Node));
            *nuevoNodo = new Node(id,idusuario,marca,modelo,placa);

            if (head == null)
            {
                head = tail = nuevoNodo;
            }
            else
            {
                tail->Next = nuevoNodo;
                nuevoNodo->Prev = tail;
                tail = nuevoNodo;
            }
            }
            else
            {
                Console.WriteLine("Vehiculo no agregado");
            }
        }
        public bool ValidarID(int id)
        
        {
            Node* actual = head;
            while (actual != null)
            {
                if (actual->Id == id)
                {
                    return true;
                }
                actual = actual->Next;
            }
            return false;
        }
        public bool ValidarIDU(int idU)
        {
            Node* actual = head;
            while (actual != null)
            {
                if (actual->IdUsuario == idU)
                {
                    return true;
                }
                actual = actual->Next;
            }
            return false;
        }

        public void Eliminar(int id)
        {
            Node* actual = head;
            while (actual != null)
            {

                if (actual->Id == id)
                {
                    if (actual->Prev != null)
                        actual->Prev->Next = actual->Next;
                    else
                        head = actual->Next;

                    if (actual->Next != null)
                        actual->Next->Prev = actual->Prev;
                    else
                        tail = actual->Prev;

                    NativeMemory.Free(actual);
                }
                actual = actual->Next;
            }
        }
        public void EliminarU(string id)
        {
            Node* actual = head;
            while (actual != null)
            {

                if (actual->IdUsuario.ToString() == id)
                {
                    if (actual->Prev != null)
                        actual->Prev->Next = actual->Next;
                    else
                        head = actual->Next;

                    if (actual->Next != null)
                        actual->Next->Prev = actual->Prev;
                    else
                        tail = actual->Prev;

                    NativeMemory.Free(actual);
                }
                actual = actual->Next;
            }
        }

        public string TotalC(int id)
        {
            Node* actual = head;
            int total = 0;
            while (actual != null)
            {
                if (actual->IdUsuario == id)
                {
                    total++;
                }
                actual = actual->Next;
            }
            return total.ToString();
        }

        public string VehiculosId(int id)
        {
            Node* actual = head;
            string vehicles = "";
            while (actual != null)
            {
                if (actual->Id == id)
                {
                    vehicles += actual->IdUsuario + ",";
                    vehicles += actual->ToString();

                }
                actual = actual->Next;
            }    
            return vehicles;
        }

        public string VehiculosporId(int id)
        {
            Node* actual = head;
            string vehicles = "";
            while (actual != null)
            {
                if (actual->IdUsuario == id)
                {
                    vehicles += actual->ToString() + "\n";
                }
                actual = actual->Next;
            }
            return vehicles;
        }
        public int Mostrar()
        {
            Node* actual = head;
            int contador = 0;
            while (actual != null)
            {
                //Console.WriteLine(actual->ToString());
                actual = actual->Next;
                contador++;
            }
            return contador;
        }
    
        public int BuscarId(int id)
        {

            Node* actual = head;
            while (actual != null)
            {
                if (actual->Id == id)
                {

                    return 1;
                }
                actual = actual->Next;
            }
            return 0;
        }

        public void MostrarReversa()
        {
            Node* actual = tail;
            while (actual != null)
            {
                Console.WriteLine(actual->ToString());
                actual = actual->Prev;
            }
        }

         private string ObtenerModelo(Node* nodo)
        {
            char[] ModeloChars = new char[50];
            for (int i = 0; i < 50 && nodo->Modelo[i] != '\0'; i++)
            {
                ModeloChars[i] = nodo->Modelo[i];
            }
            return new string(ModeloChars).TrimEnd('\0');
        }
         private string ObtenerMarca(Node* nodo)
        {
            char[] MarcaChars = new char[50];
            for (int i = 0; i < 50 && nodo->Marca[i] != '\0'; i++)
            {
                MarcaChars[i] = nodo->Marca[i];
            }
            return new string(MarcaChars).TrimEnd('\0');
        }
         private string ObtenerPlaca(Node* nodo)
        {
            char[] PlacaChars = new char[50];
            for (int i = 0; i < 50 && nodo->Placa[i] != '\0'; i++)
            {
                PlacaChars[i] = nodo->Placa[i];
            }
            return new string(PlacaChars).TrimEnd('\0');
        }
        //Funcion para regresar los vehiculos de un usuario
        public string VehiculosU(string id)
        {
            Node* actual = head;
            string vehiculos = "";
            while (actual != null)
            {
                if (actual->IdUsuario.ToString() == id)
                {
                    string Model = ObtenerModelo(actual);
                    string Plac = ObtenerPlaca(actual);
                    string Marc = ObtenerMarca(actual);
                    vehiculos += $"Marca: {Marc} Modelo: {Model} Placa: {Plac}\n";
                }
                actual = actual->Next;
            }
            return vehiculos;
        }

        public List<int> ListarVehiculos_Usuario(int idUsuario)
        {
            List<int> listaVehiculos = new List<int>();
            Node* actual = head;
            
            while (actual != null)
            {
                if (actual->IdUsuario == idUsuario)
                {
                    listaVehiculos.Add(actual->Id);
                    Console.WriteLine(actual->Id);
                }
                actual = actual->Next;
            }
            
            return listaVehiculos;
        }

        public string GenerarGraphviz()
        {
            if (head == null)
            {
                return "digraph G {\n    node [shape=record];\n    NULL [label = \"{NULL}\"];\n}\n";
            }

            // Iniciamos el código Graphviz
            var graphviz = "digraph G {\n";
            graphviz += "    node [shape=record];\n";
            graphviz += "    rankdir=LR;\n";
            graphviz += "    subgraph cluster_0 {\n";
            graphviz += "        label = \"Vehiculos \n (Lista Doblemente Enlazada):\";\n";
            // Generar nodos    
            Node* actual = head;
            int index = 0;

            while (actual != null)
            {
                string Model = ObtenerModelo(actual);
                string Plac = ObtenerPlaca(actual);
                string Marc = ObtenerMarca(actual); 
                
                graphviz += $"        n{index} [label = \"{{<data> ID: {actual->Id} \\n Id Usuario: {actual->IdUsuario} \\n Marca: {Marc} \\n Modelo: {Model} \\n Placa: {Plac} \\n}}\"];\n";
                actual = actual->Next;
                index++;
            }

            // Conectar los nodos
            actual = head;
            for (int i = 0; actual != null && actual->Next != null; i++)
            {
                // RELACION DE DERECHA A IZQUIERDA
                graphviz += $"        n{i+1} -> n{i};\n";
                // RELACION DE IZQUIERDA A DERECHA
                graphviz += $"        n{i} -> n{i + 1};\n";
                actual = actual->Next;
            }

            graphviz += "    }\n";
            graphviz += "}\n";
            return graphviz;   
        }



        ~ListaDoble()
        {
            Node* actual = head;
            while (actual != null)
            {
                Node* temp = actual;
                actual = actual->Next;
                NativeMemory.Free(temp);
            }
        }

        
    }
}