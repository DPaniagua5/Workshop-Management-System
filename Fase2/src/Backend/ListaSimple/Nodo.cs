 namespace Backend.Estructuras.ListaSimple
{
 public unsafe struct Nodo
    {
        public int Id;
        public fixed char Nombres[50];
        public string Apellidos;
        public string Correo;
        public int Edad;
        public string Contrasenia;

        public Nodo* Siguiente;
 

    }
}