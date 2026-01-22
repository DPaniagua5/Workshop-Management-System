using System;
using System.Runtime.InteropServices;

namespace Backend.Estructuras.ListaSimple
{
    public unsafe class ListaSimple
    {

        private Nodo* cabeza;


        //* Método constructor
        public ListaSimple()
        {
            cabeza = null;
        }


        //* Método para insertar un nuevo nodo en la lista
        public void Insertar(int id, string nombres, string apellidos, string correo,int edad, string contrasenia)
        {
            if(ValidarID(id) || ValidarCorreo(correo))
            {
                Console.WriteLine("El ID o Correo ya existe");
                return;
            }
            else
            {
            Nodo* nuevoNodo = (Nodo*)Marshal.AllocHGlobal(sizeof(Nodo));
            nuevoNodo->Id = id;
            //nuevoNodo->Nombres = nombres;
            nuevoNodo->Apellidos = apellidos;
            nuevoNodo->Correo = correo;
            nuevoNodo->Edad = edad;
            nuevoNodo->Contrasenia = contrasenia;
            nuevoNodo->Siguiente = null;

            //Limpiar el buffer 
            for (int i = 0; i < 50; i++)
            {
                nuevoNodo->Nombres[i] = '\0';
            }

            // Copiar el producto al buffer fijo
            for (int i = 0; i < nombres.Length && i < 50; i++)
            {
                nuevoNodo->Nombres[i] = nombres[i];
            }

            // Insertar el nodo al final de la lista
            if (cabeza == null)
            {
                cabeza = nuevoNodo;
            }
            else
            {
                Nodo* actual = cabeza;
                while (actual->Siguiente != null)
                {
                    actual = actual->Siguiente;
                }
                actual->Siguiente = nuevoNodo;
            }
            }
        }



        //* Método para mostrar la lista
        public void Mostrar()
        {
            Nodo* actual = cabeza;
            while (actual != null)
            {
                string nombreUsuario = ObtenerNombre(actual);
                Console.WriteLine($"ID: {actual->Id}, Nombres: {nombreUsuario}, Apellidos: {actual->Apellidos}, Correo: {actual->Correo},Edad: {actual->Edad}, Contraseña: {actual->Contrasenia}");
                actual = actual->Siguiente;
            }
        }

    //Validacion de ID y Correo
    public bool ValidarID(int id)
        {
            Nodo* actual = cabeza;
            while (actual != null)
            {
                if (actual->Id == id)
                {
                    return true;
                }
                actual = actual->Siguiente;
            }
            return false;
        }
        public bool ValidarCorreo(string correo)
        {
            Nodo* actual = cabeza;
            while (actual != null)
            {
                if (actual->Correo == correo)
                {
                    return true;
                }
                actual = actual->Siguiente;
            }
            return false;
        }

    //Mètodo para inicio de sesion de Usuarios
    public bool InicioSesion(string correo, string contra)
        {
            Nodo* actual = cabeza;
            while (actual != null)
            {
                if (actual->Correo == correo && actual->Contrasenia == contra)
                {
                    return true;
                }
                actual = actual->Siguiente;
            }
            return false;
        }
        //Obtener Id por correo
        public int ObtenerIdC(string correo)
        {
            Nodo* actual = cabeza;
            while (actual != null)
            {
                if (actual->Correo == correo)
                {
                    return actual->Id;
                }
                actual = actual->Siguiente;
            }
            return 0;
        }

        // Método para obtener el producto del buffer fijo
        private string ObtenerNombre(Nodo* nodo)
        {
            char[] nombreChars = new char[50];
            for (int i = 0; i < 50 && nodo->Nombres[i] != '\0'; i++)
            {
                nombreChars[i] = nodo->Nombres[i];
            }
            return new string(nombreChars).TrimEnd('\0');
        }

        //* Método para liberar memoria manualmente
        public void LiberarMemoria()
        {
            Nodo* actual = cabeza;
            while (actual != null)
            {
                Nodo* temp = actual;
                actual = actual->Siguiente;
                Marshal.FreeHGlobal((IntPtr)temp);
            }
            cabeza = null;
        }

        // Metodos para mostrar info por ID
        public string MostrarId(string Id)
        {
            Nodo* actual = cabeza;
            while (actual != null)
            {
                if (actual->Id.ToString() == Id)
                {
                    string nombreUsuario = ObtenerNombre(actual);
                    return $"{actual->Id},{nombreUsuario},{actual->Apellidos},{actual->Correo},{actual->Edad},{actual->Contrasenia}";
                }
                actual = actual->Siguiente;
            }
            return "No";
        }
        
        //* Método para generar el código Graphviz
        public string GenerarGraphviz()
        {
            // Si la lista está vacía, generamos un solo nodo con "NULL"
            if (cabeza == null)
            {
                return "digraph G {\n    node [shape=record];\n    NULL [label = \"{NULL}\"];\n}\n";
            }

            // Iniciamos el código Graphviz
            var graphviz = "digraph G {\n";
            graphviz += "    node [shape=record];\n";
            graphviz += "    rankdir=LR;\n";
            graphviz += "    subgraph cluster_0 {\n";
            graphviz += "        label = \"Usuarios \n (Lista Simplemente Enlazada):\";\n";

            // Iterar sobre los nodos de la lista y construir la representación Graphviz
            Nodo* actual = cabeza;
            int index = 0;

            while (actual != null)
            {
                string nombreUsuario = ObtenerNombre(actual);
                graphviz += $"        n{index} [label = \"{{<data> ID: {actual->Id} \\n Nombre: {nombreUsuario} {actual->Apellidos}  \\n Correo: {actual->Correo} \\n Edad: {actual->Edad} \\n }}\"];\n";
                actual = actual->Siguiente;
                index++;
            }

            // Conectar los nodos
            actual = cabeza;
            for (int i = 0; actual != null && actual->Siguiente != null; i++)
            {
                graphviz += $"        n{i} -> n{i + 1};\n";
                actual = actual->Siguiente;
            }

            graphviz += "    }\n";
            graphviz += "}\n";
            return graphviz;
        }

//{actual->Id},{nombreUsuario},{actual->Apellidos},{actual->Correo}{actual->Contrasenia}

     public void Eliminar(string Id)
        {
            Nodo* actual = cabeza;
            Nodo* anterior = null;
            while (actual != null)
            {
                if (actual->Id.ToString() == Id)
                {
                    if (anterior == null)
                    {
                        cabeza = actual->Siguiente;
                    }
                    else
                    {
                        anterior->Siguiente = actual->Siguiente;
                    }
                    Marshal.FreeHGlobal((IntPtr)actual);
                    return;
                }
                anterior = actual;
                actual = actual->Siguiente;

            }

        }   

public void Editar(string Id, string nombres, string apellidos, string correo, string edad, string contrasenia)
        {
            Nodo* actual = cabeza;
            while (actual != null)
            {
                if (actual->Id.ToString() == Id)
                {
                    //string nomb = ObtenerNombre(actual);
                    //nomb = nombres;
                    for (int i = 0; i < 50; i++)
                {
                    actual->Nombres[i] = '\0';
                }

            // Copiar el producto al buffer fijo
                for (int i = 0; i < nombres.Length && i < 50; i++)
                {
                    actual->Nombres[i] = nombres[i];
                }
                   
                    
                    actual->Apellidos = apellidos;
                    actual->Correo = correo;
                    actual->Edad = Convert.ToInt32(edad);
                    actual->Contrasenia = contrasenia;
                    return;
                }
                actual = actual->Siguiente;
            }
        }
    }
}