# Manual Técnico

Aplicación desarrollada en :

* Sistema Operativo: Debian 12 Kernel: 6.1.0-31-amd64

* Versión de SDK: 9.0.200
  
* GtkSharp3.24.24.95
  
* Newtonsoft.Json: 13.0.3

La aplicación utiliza punteros con unsafe code, para ello es necesario activar el siguiente código en el archivo.csproj para habilitar a c# la implementación de los unsafe code.

~~~C#
  <AllowUnsafeBlocks>true</AllowUnsafeBlocks>
~~~

Se implemetaron diferentes ventanas con la biblioteca gtk. Para iniciar la apllicación se utiliza el archivo Program.cs, el cual tiene la clase Program, en la cual se crea la ventana principal.

~~~C#
class Program
{
    public static void Main(string[] args)
    {
     Application.Init();

        Login login = new Login();
        login.ShowAll();


        Application.Run();
    }
}
~~~

Una vez creado se utilizan diferentes ventanas para mostrar la interfaz gráfica de la aplicación, todas se crean unicamente con la biblioteca de Gtk.

Para poder manejar la información de la aplicación se utilizan estruscturas de datos, las cuales se manejan gracia a un gestor, el cual es un archivo que inicializa las diferentes estructuras que se detallarán más adelante.

~~~C#
 public static class Estructuras
    {

        public static ListaSimple ListaSimple = new ListaSimple();
        public static ListaDoble ListaDoble = new ListaDoble();
        public static ListaCircular ListaCircular = new ListaCircular();
        public static Pila Pila = new Pila();
        public static Cola Cola = new Cola();
        public static MatrizDispersa<int> matriz = new MatrizDispersa<int>(0);

    }
~~~

## Lista Doble

LAs listas dobles se caracterizan por tener 2 apuntadores, uno apuntando al siguiente nodo y otro apuntado al nodo anterior, de tal manera que cada nodo tendrá 4 nodos, 2 que le apuntan desde el nodo siguiente y el anterior y 2 que él apunta, uno hacia el nodo anterior y otro al nodo siguiente. Esto se logra utilizando un nodo con la estructura unsafe, el cual esta descrito por:

~~~C#
public unsafe struct Node
    {
        public int Id;
        public int IdUsuario;
        public fixed char Marca[50];
        public fixed char Modelo[50];
        public fixed char Placa[50];
        public Node* Next;
        public Node* Prev;

        public Node(int id, int idusuario, string marca, string modelo, string placa)
        {
            Id = id;
            IdUsuario = idusuario;
            Next = null;
            Prev = null;

            fixed (char* nl = Marca)
            {
                for (int i = 0; i < marca.Length && i < 50; i++)
                    nl[i] = marca[i];
            }

            fixed (char* np = Modelo)
            {
                for (int i = 0; i < modelo.Length && i < 50; i++)
                    np[i] = modelo[i];
            }

            fixed (char* d = Placa)
            {
                for (int i = 0; i < placa.Length && i < 100; i++)
                    d[i] = placa[i];
            }
        }
~~~

A difernecia de otras estructuras, acá se decidió por manejar 3 variables unsafe, haciendola un poco más compleja, pero más apta para soportar la información que se necesita. Como ste nodo inicializa toda la información que se va a utilizar para mostrar y manejar los usuarios. Para poder ingresar un nuevo repuesto se utiliza la función ``` Insertar()``` , la cual recibe como parámetros la información a ingresar para un nuevo repuesto.

~~~C#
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
~~~

Se utiizan algoritmos para buscar la memoria fijada y devolver una variable manejable por la interfaz gráfica:

~~~C#
 private string ObtenerModelo(Node* nodo)
        {
            char[] ModeloChars = new char[50];
            for (int i = 0; i < 50 && nodo->Modelo[i] != '\0'; i++)
            {
                ModeloChars[i] = nodo->Modelo[i];
            }
            return new string(ModeloChars).TrimEnd('\0');
        }
~~~

El algoritmo del ejemplo, recibe un nodo y devuelve el modelo de un caro en una variable string.

## Cola

Se utiliza un nodo con la estructura unsafe, el cual esta descrito por:

~~~C#
public unsafe struct Nodo
    {
        public int Id;
        public int IdRepuesto;
        public int IdVehiculo;
        public fixed char Detalles[100]; 
        public float Costo;
        public Nodo* Siguiente;
 

    }
~~~

Este nodo inicializa toda la información que se va a utilizar para mostrar y manejar los repuestos. Para poder ingresar un nuevo repuesto se utiliza la función ``` Encolar()``` , la cual recibe como parámetros la información a ingresar para un nuevo servicio.

~~~C#
public void Encolar(int id, int idRepuesto, int idVehiculo, string detalles, float costo)
        {
            Nodo* nuevoNodo = (Nodo*)Marshal.AllocHGlobal(sizeof(Nodo));
            nuevoNodo->Id = id;
            nuevoNodo->IdRepuesto = idRepuesto;
            nuevoNodo->IdVehiculo = idVehiculo;
            nuevoNodo->Costo = costo;
            nuevoNodo->Siguiente = null;

            for (int i = 0; i < 100; i++)
            {
                nuevoNodo->Detalles[i] = '\0'; 
            }

            for (int i = 0; i < detalles.Length && i < 50; i++)
            {
                nuevoNodo->Detalles[i] = detalles[i];
            }

            if (fin == null)
            {
                frente = nuevoNodo;
                fin = nuevoNodo;
            }
            else
            {
                fin->Siguiente = nuevoNodo;
                fin = nuevoNodo; 
            }
        }
~~~

Se poseen otras funcionalidades pero no requieren un mayot análisis.

## Lista Circular

Se utiliza un nodo con la estructura unsafe, el cual esta descrito por:

~~~C#
public unsafe struct Node
    {
        public int Id;
        public fixed char Repuesto[50];
        public fixed char Detalles[100];
        public float Costo;
        public Node* Next;

        public Node(int id, string repuesto, string detalles, float costo)
        {
            Id = id;
            Costo = costo;
            Next = null;

            fixed (char* ptr = Repuesto)
                repuesto.AsSpan().CopyTo(new Span<char>(ptr, 50));

            fixed (char* ptd = Detalles)
                detalles.AsSpan().CopyTo(new Span<char>(ptd, 100));
        }
    }
~~~
Este nodo inicializa toda la información que se va a utilizar para mostrar y manejar los repuestos. Para poder ingresar un nuevo repuesto se utiliza la función ``` Insertar()``` , la cual recibe como parámetros la información a ingresar para un nuevo repuesto.

~~~C#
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
~~~

Como se puede observar esta estructura posee 2 apuntadores, uno apunta al siguiente nodo y otro apunta al anterio, haciendo que los apuntadores tenga una forma circular, en la que diempre se puede volver a cualquier punto arbitrario.

## Lista Simple

Se utiliza un nodo con la estructura unsafe, el cual esta descrito por:

~~~C#
public unsafe struct Nodo
    {
        public int Id;
        public fixed char Nombres[50];
        public string Apellidos;
        public string Correo;
        public string Contrasenia;

        public Nodo* Siguiente;
    }
~~~

Este nodo inicializa toda la información que se va a utilizar para mostrar y manejar los usuarios. Para poder ingresar un nuevo repuesto se utiliza la función ``` Insertar()``` , la cual recibe como parámetros la información a ingresar para un nuevo repuesto.

~~~C#
public void Insertar(int id, string nombres, string apellidos, string correo, string contrasenia)
        {
            Nodo* nuevoNodo = (Nodo*)Marshal.AllocHGlobal(sizeof(Nodo));
            nuevoNodo->Id = id;
            //nuevoNodo->Nombres = nombres;
            nuevoNodo->Apellidos = apellidos;
            nuevoNodo->Correo = correo;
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
~~~

A pesar de que la lista simple parezca sencilla es importante manejar bien los apuntadores, pues es complicado manejar que siempre vallan hacia adelante y puede ocurrir una fuga o un mal posicionamiento de los punteros hacia el siguiente nodo.


## Pila

Se utiliza un nodo con la estructura unsafe, el cual esta descrito por:

~~~C#
public unsafe struct Nodo
    {
        public fixed int Id[50];
        public int ID_Orden;
        public float Total;
        public Nodo* Siguiente;
 

    }
~~~

Este nodo inicializa toda la información que se va a utilizar para mostrar y manejar los repuestos. Para poder ingresar un nuevo repuesto se utiliza la función ```Apilar()``` , la cual recibe como parámetros la información a ingresar para un nuevo repuesto.

~~~C#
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
~~~
