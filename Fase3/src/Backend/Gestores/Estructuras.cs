using Backend.Estructuras.Blockchain;
using Backend.Estructuras.ListaDoble;
using Backend.Estructuras.ArbolAVL;
using Backend.Estructuras.ArbolBinario;
using Backend.Estructuras.ArbolMerkle;
using Backend.Estructuras.GrafoNoDirigido;

namespace Backend.Gestores
{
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
}