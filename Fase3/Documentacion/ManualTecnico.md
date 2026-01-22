# Manual técnico

Aplicación desarrollada en :

* Sistema Operativo: Debian 12 Kernel: 6.1.0-31-amd64

* Versión de SDK: 9.0.200
  
* GtkSharp3.24.24.95
  
* Newtonsoft.Json: 13.0.3

Se implemetaron diferentes ventanas con la biblioteca gtk. Para iniciar la apllicación se utiliza el archivo Program.cs, el cual tiene la clase Program, en la cual se crea la ventana principal.

~~~C#
class Program
{
public static void Main(string[] args)
    {
        //Manejo de errores
        AppDomain.CurrentDomain.UnhandledException += OnUnhandledException;            
        
            Application.Init();
            //Crea el archivo JSON para manejar los registros de los usuarios
            Backend.Utils.ReporteJSON.CrearJSON("registros");
            
            // Crear la ventana principal
            Frontend.Login.Login login = new Frontend.Login.Login();
            login.ShowAll();

            Application.Run();
    
    }
    //Evento para manejar errores de GTK
        private static void OnUnhandledException(object sender, System.UnhandledExceptionEventArgs args)

    {
        // Obtener la excepción no controlada
        Exception ex = args.ExceptionObject as Exception;

        // Mostrar un mensaje de error o registrar la excepción
        Console.WriteLine("Excepción no controlada: " + ex?.ToString());

        // Registrar la pila de llamadas
        Console.WriteLine(Environment.StackTrace);

        // Mostrar un cuadro de diálogo de error
        Gtk.MessageDialog dialog = new Gtk.MessageDialog(
            null,
            Gtk.DialogFlags.Modal,
            Gtk.MessageType.Error,
            Gtk.ButtonsType.Ok,
            "Ocurrió un error inesperado."
        );
        dialog.Run();
        dialog.Destroy();
    }
}
~~~

Una vez creado se utilizan diferentes ventanas para mostrar la interfaz gráfica de la aplicación, todas se crean únicamente con la biblioteca de Gtk.

Para poder manejar la información de la aplicación se utilizan estructuras de datos, las cuales se manejan gracias a un gestor, el cual es un archivo que inicializa las diferentes estructuras que se detallará más adelante.

~~~C#
public static class Estructuras
    {
        //Usuarios
        public static Blockchain BlockChain = new Blockchain();
       
        public static string usuarioActual = "";
        public static int idUsuario = 0;
        // Usuarios Logeados
        public static string entrada = "";
        public static string salida = "";

        //Vehiculos
        public static ListaDoble ListaVehiculos = new ListaDoble();       
        
        
        //Repuestos
        public static ArbolAVL arbolRepuestos = new ArbolAVL();
        
        
        //Servicios
        public static ArbolBinario arbolServicios = new ArbolBinario();
        
        
        //Facturas
        public static MerkleTree arbolFacturas = new MerkleTree();

        // Grafo de Repuestos
        public static GrafoNoDirigido grafo = new GrafoNoDirigido();
        
    }
~~~

## Blockchain

Se inicia con una clase User, la cual contiene la informaciòn del usuario agregada por el usuario, ya se en la carga masiva o en la carga individual.

~~~C#
public class User
    {

        public int ID { get; set; }              
        public string Nombres { get; set; }      
        public string Apellidos { get; set; }    
        public string Correo { get; set; }       
        public int Edad { get; set; }            
        public string Contrasenia { get; set; }  

        public User(int id, string nombres, string apellidos, string correo, int edad, string contrasenia)
        {
            ID = id;
            Nombres = nombres;
            Apellidos = apellidos;
            Correo = correo;
            Edad = edad;
            string ContraEncrip = Encriptado.GenerarHashSHA256(contrasenia);
            Contrasenia = ContraEncrip; 
        }
    }
~~~

Acá se maneja la información del usuario, incluyendo la encriptación la contraseña con sha-256(Se profundizará más adelante).

Posterior a eso, se crea la clase bloque, la cual contiene la data del usuario, y se empieza a agregar la estructura necesaria para crear el blockchain.

~~~C#
public class Block
    {
        public int Index { get; set; }           // Número del bloque en la cadena (comienza en 0)
        public string Timestamp { get; set; }    // Fecha y hora de creación del bloque
        public string Data { get; set; }         // Información del usuario en formato JSON
        public int Nonce { get; set; }           // Número que se itera para la prueba de trabajo
        public string PreviousHash { get; set; } // Hash del bloque anterior
        public string Hash { get; set; }         // Hash único del bloque actual
        public Block Next { get; set; }          // Enlace al siguiente bloque en la lista

    
        public Block(int index, User user, string previousHash)
        {
            Index = index;
            Timestamp = DateTime.Now.ToString("dd-MM-yy::HH:mm:ss"); 
            Data = JsonConvert.SerializeObject(user);// Serializar el usuario a JSON
            Nonce = 0;      // Inicia en 0 para la prueba de trabajo
            PreviousHash = previousHash;
            Hash = CalculateHash();// Calcula el hash inicial
            Next = null;                                    
        }
~~~

Se puede notar que la clase bloque utiliza la data del usuario en formato JSON, esto para organizar de una mejor manera la información. Además de que se calcualan los hashes de lcada bloque, utilizando la función de CalculateHash, descrita por:

~~~C#
public string CalculateHash()
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                // Concatenar todos los atributos sin espacios ni saltos de línea
                string rawData = Index + Timestamp + Data + Nonce + PreviousHash;
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(rawData));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));   // Convertir a hexadecimal
                }
                return builder.ToString();
            }
        }
~~~

## Lista Doble

Las listas dobles se caracterizan por tener 2 apuntadores, uno apuntando al siguiente nodo y otro apuntado al nodo anterior, de tal manera que cada nodo tendrá 4 nodos, 2 que le apuntan desde el nodo siguiente y el anterior y 2 que él apunta, uno hacia el nodo anterior y otro al nodo siguiente. Esto se logra utilizando un nodo con la estructura unsafe, el cual esta descrito por:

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
    }
~~~

A difernecia de otras estructuras, acá se decidió por manejar 3 variables unsafe, haciendola un poco más compleja, pero más apta para soportar la información que se necesita. Como este nodo inicializa toda la información que se va a utilizar para mostrar y manejar los vehículos. Para poder ingresar un nuevo vehìculo se utiliza la función ``` Insertar()``` , la cual recibe como parámetros la información a ingresar para un nuevo vehículo.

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

Tambien la lista doble tiene una función que lista todos los vehículos de un usuario, esto con la finalidad de presentarlas en las tablas necesarias, tanto la de servicios como la de repuestos.

~~~C#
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
~~~

## Árbol AVL

Como bien se sabe, el árbol AVL es un tipo especial de estructura de datos, pues es uno de los árboles más eficientes para su almacenamiento. Para su implementación, se inicia creando el nodo de cada hoja del árbol.

~~~C#
public class Nodo_Repuesto
    {
        public int Id { get; set; }
        public string Repuesto { get; set; }
        public string Detalles { get; set; }
        public double Costo { get; set; }
        public Nodo_Repuesto Izquierda { get; set; }
        public Nodo_Repuesto Derecha { get; set; }
        public int Altura { get; set; }

        public Nodo_Repuesto(int id, string repuesto, string detalles, double costo)
        {
            Id = id;
            Repuesto = repuesto;
            Detalles = detalles;
            Costo = costo;
            Izquierda = null;
            Derecha = null;
            Altura = 1;
        }
    }
~~~

Recordando que el árbol AVL se autobalancea, se crean las funciones para conocer su altura y su factor de balanceo

~~~C#
        private int ObtenerAltura(Nodo_Repuesto nodo)
        {
            return nodo == null ? 0 : nodo.Altura;
        }

        private int ObtenerBalance(Nodo_Repuesto nodo)
        {
            return nodo == null ? 0 : ObtenerAltura(nodo.Izquierda) - ObtenerAltura(nodo.Derecha);
        }
~~~

Estas funciones son escenciales para mantener la perfecta eficiencia del árbol. Estas dunciones son utilizadas en otro paso importante de la creación del árbol, los cuales son las rotaciones derecha e izquierda.

~~~C#
   private Nodo_Repuesto RotacionDerecha(Nodo_Repuesto y)
        {
            // Paso 1: Guardamos el subárbol izquierdo de 'y' en 'x'
            Nodo_Repuesto x = y.Izquierda;

            // Paso 2: Guardamos el subárbol derecho de 'x' en 'T2', ya que lo vamos a reubicar
            Nodo_Repuesto T2 = x.Derecha;

            // Paso 3: Realizamos la rotación. 'x' se convierte en el nuevo nodo raíz del subárbol
            // 'y' pasa a ser el hijo derecho de 'x', y 'T2' pasa a ser el hijo izquierdo de 'y'
            x.Derecha = y;
            y.Izquierda = T2;

            // Paso 4: Actualizamos las alturas de los nodos después de la rotación
            // La altura de 'y' es 1 más el valor máximo entre las alturas de sus nuevos hijos
            y.Altura = Math.Max(ObtenerAltura(y.Izquierda), ObtenerAltura(y.Derecha)) + 1;
            
            // La altura de 'x' es 1 más el valor máximo entre las alturas de sus nuevos hijos
            x.Altura = Math.Max(ObtenerAltura(x.Izquierda), ObtenerAltura(x.Derecha)) + 1;

            // Paso 5: Retornamos 'x', que ahora es la nueva raíz del subárbol balanceado
            return x;
        }
         private Nodo_Repuesto RotacionIzquierda(Nodo_Repuesto x)
        {
            // Paso 1: Guardamos el subárbol derecho de 'x' en 'y'
            Nodo_Repuesto y = x.Derecha;

            // Paso 2: Guardamos el subárbol izquierdo de 'y' en 'T2', ya que lo vamos a reubicar
            Nodo_Repuesto T2 = y.Izquierda;

            // Paso 3: Realizamos la rotación. 'y' se convierte en el nuevo nodo raíz del subárbol
            // 'x' pasa a ser el hijo izquierdo de 'y', y 'T2' pasa a ser el hijo derecho de 'x'
            y.Izquierda = x;
            x.Derecha = T2;

            // Paso 4: Actualizamos las alturas de los nodos después de la rotación
            // La altura de 'x' es 1 más el valor máximo entre las alturas de sus nuevos hijos
            x.Altura = Math.Max(ObtenerAltura(x.Izquierda), ObtenerAltura(x.Derecha)) + 1;

            // La altura de 'y' es 1 más el valor máximo entre las alturas de sus nuevos hijos
            y.Altura = Math.Max(ObtenerAltura(y.Izquierda), ObtenerAltura(y.Derecha)) + 1;

            // Paso 5: Retornamos 'y', que ahora es la nueva raíz del subárbol balanceado
            return y;
        }
~~~

Con esto nos aseguramos que el árbol siempre se mantenga balanceado. Com últimpo paso se crea la inseción de un nuevo nodo al árbol, esto se logra gracias a llamadas recursivas de la función insertar, proceso descrito a continuación

~~~C#
public void Insertar(int id, string repuesto, string detalles, double costo)
        {
            // Llamamos a la función recursiva para insertar el nodo y mantener el balance del árbol
            raiz = InsertarRecursivo(raiz, id, repuesto, detalles, costo);
        }

        private Nodo_Repuesto InsertarRecursivo(Nodo_Repuesto nodo, int id, string repuesto, string detalles, double costo)
        {
            // Si el nodo actual es nulo
            if (nodo == null)
                return new Nodo_Repuesto(id, repuesto, detalles, costo); // Creamos un nuevo nodo

            // Si el id es menor que el del nodo actual, insertamos en el subárbol izquierdo
            if (id < nodo.Id)
                nodo.Izquierda = InsertarRecursivo(nodo.Izquierda, id, repuesto, detalles, costo);
            // Si el id es mayor que el del nodo actual, insertamos en el subárbol derecho
            else if (id > nodo.Id)
                nodo.Derecha = InsertarRecursivo(nodo.Derecha, id, repuesto, detalles, costo);
            else
                return nodo; // Si el id ya existe en el árbol, no permitimos duplicados

            // Actualizamos la altura del nodo actual
            nodo.Altura = 1 + Math.Max(ObtenerAltura(nodo.Izquierda), ObtenerAltura(nodo.Derecha));

            // Obtenemos el factor de balanceo del nodo actual
            int balance = ObtenerBalance(nodo);

            // Casos de balanceo para mantener el árbol AVL balanceado

            // Caso 1: Rotación Izquierda-Izquierda (LL)
            // Si el factor de balanceo es mayor que 1 (indicando que el subárbol izquierdo está desequilibrado)
            // y el id a insertar es menor que el id del hijo izquierdo, hacemos una rotación derecha
            if (balance > 1 && id < nodo.Izquierda.Id)
                return RotacionDerecha(nodo);

            // Caso 2: Rotación Derecha-Derecha (RR)
            // Si el factor de balanceo es menor que -1 (indicando que el subárbol derecho está desequilibrado)
            // y el id a insertar es mayor que el id del hijo derecho, hacemos una rotación izquierda
            if (balance < -1 && id > nodo.Derecha.Id)
                return RotacionIzquierda(nodo);

            // Caso 3: Rotación Izquierda-Derecha (LR)
            // Si el factor de balanceo es mayor que 1 (subárbol izquierdo desequilibrado)
            // y el id a insertar es mayor que el id del hijo izquierdo, primero hacemos una rotación izquierda en el hijo izquierdo
            // y luego una rotación derecha en el nodo actual
            if (balance > 1 && id > nodo.Izquierda.Id)
            {
                nodo.Izquierda = RotacionIzquierda(nodo.Izquierda); // Rotación izquierda en el subárbol izquierdo
                return RotacionDerecha(nodo); // Rotación derecha en el nodo actual
            }

            // Caso 4: Rotación Derecha-Izquierda (RL)
            // Si el factor de balanceo es menor que -1 (subárbol derecho desequilibrado)
            // y el id a insertar es menor que el id del hijo derecho, primero hacemos una rotación derecha en el hijo derecho
            // y luego una rotación izquierda en el nodo actual
            if (balance < -1 && id < nodo.Derecha.Id)
            {
                nodo.Derecha = RotacionDerecha(nodo.Derecha); // Rotación derecha en el subárbol derecho
                return RotacionIzquierda(nodo); // Rotación izquierda en el nodo actual
            }

            // Si no se aplica ninguna de las rotaciones anteriores, retornamos el nodo sin cambios
            return nodo;
        }
~~~

Por último, una de las funciones más importantes del árbol es la de devolver una lista con los diferentes tipos de recorridos que se pueden hacer en el árbol. A continuación se ejemplifica uno de ellos.

~~~C#
public Nodo_Repuesto[] TablaInOrden()
        {
            List<Nodo_Repuesto> resultado = new List<Nodo_Repuesto>();
            InOrdenRecursivo(raiz, resultado);
            return resultado.ToArray();
        }

        private void InOrdenRecursivo(Nodo_Repuesto nodo, List<Nodo_Repuesto> resultado)
        {
            if (nodo == null) return;
            
            InOrdenRecursivo(nodo.Izquierda, resultado);
            resultado.Add(nodo);
            InOrdenRecursivo(nodo.Derecha, resultado);
        }
~~~

## Árbol Binario

Otra de las estructuras de datos utilizadas, fué el árbol binario, el cual consiste en el árbol más simple de todos pues se basa en la premisa de que cada nodo puede tener com máximo 2 hijos, por lo que es el menos eficiente de todos, ya que se deben hacer uso de funciones recursivas para su implementación. Al igual que el árbol anterior, el primer paso es inicializar el nodo que contendrá la información que se desea almacenar.

~~~C#
//Descripciòn del nodo
public class Nodo_Servicio
    {
        public int Id { get; set; }
        public int Id_Repuesto { get; set; }
        public int Id_Vehiculo { get; set; }
        public string Detalles { get; set; }
        public double Costo { get; set; }
        public Nodo_Servicio Izquierda { get; set; }
        public Nodo_Servicio Derecha { get; set; }

        public Nodo_Servicio(int id, int idRepuesto, int idVehiculo, string detalles, double costo)
        {
            Id = id;
            Id_Repuesto = idRepuesto;
            Id_Vehiculo = idVehiculo;
            Detalles = detalles;
            Costo = costo;
            Izquierda = null;
            Derecha = null;
        }
    }
// Se crea la clase del árbol binario
    public class ArbolBinario
    {
        //Se crea el nodo raìz
        private Nodo_Servicio raiz;
        //Se inicializa el árbol con una raíz nula
        public ArbolBinario()
        {
            raiz = null;
        }
    }
~~~

Como se mencionó anteriormente, el árbol utiliza llamadas recursivas para su inserción, esto se logra con

~~~C#
public void Insertar(int id, int idRepuesto, int idVehiculo, string detalles, double costo)
        {
            // Creamos un nuevo nodo con los parámetros recibidos
            Nodo_Servicio nuevo = new Nodo_Servicio(id, idRepuesto, idVehiculo, detalles, costo);

            // Si el árbol está vacío (raíz es null), el nuevo nodo se convierte en la raíz
            if (raiz == null)
            {
                raiz = nuevo;
            }
            else
            {
                // Si el árbol no está vacío, llamamos al método recursivo para insertar el nodo
                InsertarRecursivo(raiz, nuevo);
            }
        }

        // Método privado y recursivo que inserta el nodo en el lugar correcto del árbol
        private void InsertarRecursivo(Nodo_Servicio actual, Nodo_Servicio nuevo)
        {
            // Si el id del nuevo nodo es menor que el id del nodo actual, debe ir en el subárbol izquierdo
            if (nuevo.Id < actual.Id)
            {
                // Si no hay nodo en la izquierda, insertamos el nuevo nodo allí
                if (actual.Izquierda == null)
                {
                    actual.Izquierda = nuevo;
                }
                else
                {
                    // Si ya hay un nodo en la izquierda, llamamos recursivamente para insertar en el subárbol izquierdo
                    InsertarRecursivo(actual.Izquierda, nuevo);
                }
            }
            else
            {
                // Si el id del nuevo nodo es mayor o igual al del nodo actual, debe ir en el subárbol derecho
                if (actual.Derecha == null)
                {
                    actual.Derecha = nuevo;
                }
                else
                {
                    // Si ya hay un nodo en la derecha, llamamos recursivamente para insertar en el subárbol derecho
                    InsertarRecursivo(actual.Derecha, nuevo);
                }
            }
        }
~~~

## Árbol Merkle

La última estructura utilizada es un árbol de Merkle, este utiliza un hash único para cada nodo padre, este hash es el resultado de unir los hashes de los nodos hijos, para ello se utiliza

~~~C#
 public class Factura
    {
        public int ID { get; set; }           
        public int ID_Servicio { get; set; }  
        public double Total { get; set; }     
        public string Fecha { get; set; }     
        public string MetodoPago { get; set; }

        // Constructor de la factura
        public Factura(int id, int idServicio, double total, string fecha, string metodoPago)
        {
            ID = id;
            ID_Servicio = idServicio;
            Total = total;
            Fecha = fecha;
            MetodoPago = metodoPago;
        }

        //Método para obtener el hash de la factura
        public string GetHash()
        {
            string data = JsonConvert.SerializeObject(this); // Serializar la factura a JSON
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(data));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2")); // Convertir a hexadecimal
                }
                return builder.ToString();
            }
        }
~~~

Como se puede observar, esta estructura ùnicamente recibe los datos de la factura, y calcula los hashes para cada factura. Una vez almacenada esta información se empieza a crear el árbol. Para ello, se inicia creando los nodos del árbol.

~~~C#
public class MerkleNode
    {
        public string Hash { get; set; }         // Hash del nodo 
        public MerkleNode Left { get; set; }     // Hijo izquierdo
        public MerkleNode Right { get; set; }    // Hijo derecho
        public Factura Factura { get; set; }     // Factura asociada 

        // Constructor para nodos hoja
        public MerkleNode(Factura factura)
        {
            Factura = factura;
            Hash = factura.GetHash();
            Left = null;
            Right = null;
        }
         // Constructor para nodos internos (combinación de hijos)
        public MerkleNode(MerkleNode left, MerkleNode right)
        {
            Factura = null;
            Left = left;
            Right = right;
            Hash = CalculateHash(left.Hash, right?.Hash); // Si right es null, usa solo left
        }
        private string CalculateHash(string leftHash, string rightHash)
        {
            string combined = leftHash + (rightHash ?? leftHash); // Si no hay right, duplicar left
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(combined));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }
~~~

Una vez creado el nodo, se inicializa la calse arbolMerkle, el cuál es la estructura del árbol.

~~~C#
public class MerkleTree
    {
        private List<MerkleNode> Leaves; // Lista de nodos hoja 
        private MerkleNode Root;         // Raíz del árbol

        // Constructor del árbol
        public MerkleTree()
        {
            Leaves = new List<MerkleNode>();
            Root = null;
        }
~~~

Luego de crear el constructor del árbol, se empiez a instanciar una función que sea capaz de insertar la información de la factura en el árbol.

~~~C#
 public void Insert(int id, int idServicio, double total, string fecha, string metodoPago)
        {
            // Verificar unicidad del ID
            foreach (var leaf in Leaves)
            {
                if (leaf.Factura.ID == id)
                {
                    Console.WriteLine($"Error: Ya existe una factura con ID {id}.");
                    return;
                }
            }

            // Crear la factura y el nodo hoja
            Factura factura = new Factura(id, idServicio, total, fecha, metodoPago);
            MerkleNode newLeaf = new MerkleNode(factura);
            Leaves.Add(newLeaf);

            // Reconstruir el árbol con las hojas actuales
            BuildTree();
        }
~~~

La función de BuildTree funciona como una función que actualiza el contenido del árbol, pues construye el árbol a partir de las hoojas

~~~C#
 private void BuildTree()
        {
            if (Leaves.Count == 0)
            {
                Root = null;
                return;
            }

            List<MerkleNode> currentLevel = new List<MerkleNode>(Leaves);

            while (currentLevel.Count > 1)
            {
                List<MerkleNode> nextLevel = new List<MerkleNode>();

                for (int i = 0; i < currentLevel.Count; i += 2)
                {
                    MerkleNode left = currentLevel[i];
                    MerkleNode right = (i + 1 < currentLevel.Count) ? currentLevel[i + 1] : null;
                    MerkleNode parent = new MerkleNode(left, right);
                    nextLevel.Add(parent);
                }

                currentLevel = nextLevel;
            }

            Root = currentLevel[0]; // La raíz es el único nodo que queda
        }
~~~

A pesar de que se utiliza un gran número de funcionalidades más se considera que es más importante definir de manera clara las estructuras de datos utilizadas, que otras funcionalidades de la aplicación.

## Grafo no dirigido

Para la creación del grafo no dirigido se incia recibiendo la información del vehiculo y la del servicio, se valida que no existe esta relación y se crea un hash combinando la información del id del vahiculo y la del repuesto.

~~~C#
public class NodoVehiculoRepuesto
    {
        public string IdVehiculo { get; set; } 
        public string IdRepuesto { get; set; } 

        
        public NodoVehiculoRepuesto(string idVehiculo, string idRepuesto)
        {
            IdVehiculo = idVehiculo;
            IdRepuesto = idRepuesto;
        }

        // Estos métodos ayudan a comparar nodos
        public override bool Equals(object obj)
        {
            if (obj is NodoVehiculoRepuesto otro)
            {
                return IdVehiculo == otro.IdVehiculo && IdRepuesto == otro.IdRepuesto;
            }
            return false;
        }

        // Este método genera un código único para cada nodo.
        public override int GetHashCode()
        {
            return HashCode.Combine(IdVehiculo, IdRepuesto);
        }
    }
~~~

El grafo no dirigido se desarrollará con la ayuda de diccionario de una lista de adyacencia, esto para realizar las conexiones de manera correcta.

~~~C#
public class GrafoNoDirigido
    {
        
        private Dictionary<string, List<string>> listaAdyacencia;

        // crea un grafo vacío cuando lo iniciamos.
        public GrafoNoDirigido()
        {
            listaAdyacencia = new Dictionary<string, List<string>>();
        }
~~~

Para poder insertar una nueva conexiòn, se necesita llamar a la función Insertar, la cual requier pasar los parámetros de id del vehiculo y del repuesto.

~~~C#
public void Insertar(string idVehiculo, string idRepuesto)
        {
            // Verificamos que los IDs no estén vacíos.
            if (string.IsNullOrEmpty(idVehiculo) || string.IsNullOrEmpty(idRepuesto))
            {
                throw new ArgumentException("Los IDs de vehículo y repuesto no pueden estar vacíos.");
            }

        
            // Si el vehículo no está en el diccionario, lo creamos con una lista vacía.
            if (!listaAdyacencia.ContainsKey(idVehiculo))
            {
                listaAdyacencia[idVehiculo] = new List<string>();
            }

            // Solo agregamos el repuesto si no está ya en la lista.
            if (!listaAdyacencia[idVehiculo].Contains(idRepuesto))
            {
                listaAdyacencia[idVehiculo].Add(idRepuesto);
            }

            // Agregamos la conexión de repuesto -> vehículo.
            // Como es no dirigido, hacemos lo mismo en la otra dirección.
            if (!listaAdyacencia.ContainsKey(idRepuesto))
            {
                listaAdyacencia[idRepuesto] = new List<string>();
            }
            if (!listaAdyacencia[idRepuesto].Contains(idVehiculo))
            {
                listaAdyacencia[idRepuesto].Add(idVehiculo);
            }
        }
~~~

Como se puede observar, se utilizan llamadas recursivas para recorrer el grafo de manera correcta y eficiente, reutilizando código para poder realizar el recorrido de manera correcta.

## Backup

Para crear el backup se utilizan funcionalidades descritas anteriormente para crear archivo de texto plano con la información almacenada en las estructuras.

~~~C#
private void OnBackupClicked(object? sender, EventArgs e)
        {
            try 
            {
            Backend.Gestores.Estructuras.ListaVehiculos.GenerateFile();
            Backend.Gestores.Estructuras.arbolRepuestos.GenerateFile();
            Backend.Gestores.Estructuras.BlockChain.GenerateJsonFile();
            HuffmanCompressor compressor = new HuffmanCompressor();
            compressor.Compress("Vehiculos");
            compressor.Compress("Repuestos");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al generar el backup: " + ex.Message);
                MessageDialog md = new MessageDialog(this, DialogFlags.Modal, MessageType.Error, ButtonsType.Ok, "Error al generar el backup.");
                md.Run();
                md.Destroy();
            }

        }

Como se puede observar, se está utilizando una compresión de Huffman para garantizar la integridad de la información almacenada, esto se crea de la siguiente manera:

~~~C#
        public void Compress(string entityName)
        {
            // Construye las rutas de los archivos de entrada y salida
            string inputFile = Path.Combine(DataFolder, entityName + ".txt");
            Console.WriteLine(inputFile);
            string outputFile = Path.Combine(ReportsFolder, entityName + ".edd");
            Console.WriteLine(outputFile);
            // Verifica si el archivo de entrada existe
            if (!File.Exists(inputFile))
            {
                Console.WriteLine($"El archivo {inputFile} no existe.");
                return;
            }

            // Lee el texto del archivo de entrada
            string text = File.ReadAllText(inputFile);
            // Calcula las frecuencias de cada carácter
            Dictionary<char, int> frequencies = CalculateFrequencies(text);
            // Construye el árbol de Huffman
            HuffmanNode root = BuildHuffmanTree(frequencies);
            // Genera los códigos de Huffman para cada carácter
            Dictionary<char, string> huffmanCodes = GenerateCodes(root);
            // Guarda el archivo comprimido
            SaveCompressedFile(text, huffmanCodes, outputFile);

            Console.WriteLine($"Compresión completada. Archivo generado: {outputFile}");
        }
~~~

Para cargar un backup, se realiza de la manera inversa, se descomprimen los archivos .edd y se vuelven a cargar en las estructuras correspondientes.

~~~C#
public string Decompress(string entityName)
        {
            // Construye las rutas de los archivos comprimido y de salida
            string compressedFile = Path.Combine(ReportsFolder, entityName + ".edd");
            string outputFile = Path.Combine(DataFolder, entityName + "_decompressed.txt");
            string inputTextFile = Path.Combine(DataFolder, entityName + ".txt");

            // Verifica si el archivo comprimido existe
            if (!File.Exists(compressedFile))
            {
                Console.WriteLine($"El archivo {compressedFile} no existe.");
                return "";
            }

            // Verifica si el archivo original existe para reconstruir el árbol
            if (!File.Exists(inputTextFile))
            {
                Console.WriteLine($"El archivo original {inputTextFile} no existe para reconstruir el árbol.");
                return "";
            }

            // Lee el texto original para obtener las frecuencias
            string originalText = File.ReadAllText(inputTextFile);
            // Calcula las frecuencias de los caracteres
            Dictionary<char, int> frequencies = CalculateFrequencies(originalText);
            // Reconstruye el árbol de Huffman
            HuffmanNode root = BuildHuffmanTree(frequencies);

            // Lee los bytes comprimidos
            byte[] compressedBytes = File.ReadAllBytes(compressedFile);
            // Descomprime el texto usando el árbol
            string decompressedText = DecompressText(compressedBytes, root);

            // Escribe el texto descomprimido en el archivo de salida
            File.WriteAllText(outputFile, decompressedText);
            Console.WriteLine($"Descompresión completada.");
            return decompressedText.ToString();
        }
~~~
