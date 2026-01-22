using System;

namespace Backend.Estructuras.ListaCircular
{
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

        public override string ToString()
        {
            fixed (char* ptrRepuesto = Repuesto, ptrDetalles = Detalles)
            {
                return $"ID: {Id}, Repuesto: {new string(ptrRepuesto)}, Detalles: {new string(ptrDetalles)}, Costo: {Costo}";
            }
        }
    }
}