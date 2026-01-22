using System;

namespace Backend.Estructuras.ListaDoble
{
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

        public override string ToString()
        {
            fixed (char*  m = Marca, mo = Modelo, p = Placa)
            {
                return $" {new string(m)},{new string(mo)},{new string(p)}";
            }
        }
    }
}