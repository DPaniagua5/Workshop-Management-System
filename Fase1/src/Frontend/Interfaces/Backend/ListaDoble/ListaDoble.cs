using System;
using System.Runtime.InteropServices;
using Cairo;
using Gtk;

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

        public void Eliminar(string id)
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
        public string Top5()
        {
            Node* actual = head;
            string data = "";

            int l = Mostrar();
            string[] AId = new string[l]; 
            string[] AIdU = new string[l]; 
            string[] AMarca = new string[l]; 
            int[] AMod = new int[l];
            string[] APlaca = new string[l];
            int k = 0;
        
            while (actual != null)
            {
                int Id = actual->Id;
                int IdU = actual->IdUsuario;
                string Marca = ObtenerMarca(actual);
                string Modelo = ObtenerModelo(actual);
                string Placa = ObtenerPlaca(actual);
                int modeloI;
                modeloI = Convert.ToInt32(Modelo);
                AMod[k] = modeloI;
                AId[k] = Id.ToString();
                AIdU[k] = IdU.ToString();
                AMarca[k] = Marca;
                APlaca[k] = Placa;

                actual = actual->Next;
                k++;
            }

            for (int i = 0; i < AMod.Length - 1; i++)
            {
                for (int j = 0; j < AMod.Length - i - 1; j++)
                {
                    if (AMod[j] < AMod[j + 1])
                        {
                        // Intercambiar elementos
                        //Modelo
                        int tempM = AMod[j];
                        AMod[j] = AMod[j + 1];
                        AMod[j + 1] = tempM;

                        // Id del vehiculo
                        string tempI = AId[j];
                        AId[j] = AId[j + 1];
                        AId[j + 1] = tempI;
                        
                        // Id del usuario
                        string tempIU = AIdU[j];
                        AIdU[j] = AIdU[j + 1];
                        AIdU[j + 1] = tempIU;

                        // Marca
                        String tempMar = AMarca[j];
                        AMarca[j] = AMarca[j + 1];
                        AMarca[j + 1] = tempMar;

                        // Placa
                        String tempP = APlaca[j];
                        APlaca[j] = APlaca[j + 1];
                        APlaca[j + 1] = tempP;

                        }
                    }
            }
            for (int i = 0; i < 5; i++)
            {
                data += $"{AId[l-i-1]},{AIdU[l-i-1]},{AMarca[l-i-1]},{AMod[l-i-1]},{APlaca[l-i-1]},";
            }
            Console.WriteLine(data);
            return data;
        }

        public string GraficarTop5()
            {
            if (head == null)
            {
                return "digraph G {\n    node [shape=record];\n    NULL [label = \"{NULL}\"];\n}\n";
            }
            String data = Top5();
            var graphviz = "digraph G {\n";
            graphviz += "    node [shape=record];\n";
            graphviz += "    rankdir=LR;\n";
            graphviz += "    subgraph cluster_0 {\n";
            graphviz += "        label = \"Top 5 Vehiculos más antiguos::\";\n";
            
            for(int i = 0; i < 25; i = i+5)
            {
            graphviz += $"        n{i} [label = \"{{<data> ID: {data.Split(',')[i]} \\n ID Usuario: {data.Split(',')[i+1]} \\n Marca: {data.Split(',')[i+2]} \\n Modelo: {data.Split(',')[i+3]} \\n Placa: {data.Split(',')[i+4]} \\n }}\"];\n";
                
            }
            graphviz += "    }\n";
            graphviz += "}\n";
            return graphviz;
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