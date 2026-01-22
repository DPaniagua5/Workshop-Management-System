using Backend.Estructuras.ListaSimple;
using Backend.Estructuras.ListaDoble;
using Backend.Estructuras.ListaCircular;
using Backend.Estructuras.Pila;
using Backend.Estructuras.Cola;
using Backend.Estructuras.MatrizDispersa;


namespace Backend.Gestores
{
    public static class Estructuras
    {

        public static ListaSimple ListaSimple = new ListaSimple();
        public static ListaDoble ListaDoble = new ListaDoble();
        public static ListaCircular ListaCircular = new ListaCircular();
        public static Pila Pila = new Pila();
        public static Cola Cola = new Cola();
        public static MatrizDispersa<int> matriz = new MatrizDispersa<int>(0);
        
    }
}