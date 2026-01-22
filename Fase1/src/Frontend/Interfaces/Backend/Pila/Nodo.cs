namespace Backend.Estructuras.Pila
{
    public unsafe struct Nodo
    {
        public fixed int Id[50];
        public int ID_Orden;
        public float Total;
        public Nodo* Siguiente;
 

    }
}