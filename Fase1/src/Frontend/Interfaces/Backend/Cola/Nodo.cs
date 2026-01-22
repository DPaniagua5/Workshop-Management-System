namespace Backend.Estructuras.Cola
{
    public unsafe struct Nodo
    {
        public int Id;
        public int IdRepuesto;
        public int IdVehiculo;
        public fixed char Detalles[100]; 
        public float Costo;
        public Nodo* Siguiente;
 

    }
}