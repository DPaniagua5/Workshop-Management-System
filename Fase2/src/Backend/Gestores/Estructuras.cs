using Backend.Estructuras.ListaSimple;
using Backend.Estructuras.ListaDoble;
using Backend.Estructuras.ArbolAVL;
using Backend.Estructuras.ArbolBinario;
using Backend.Estructuras.ArbolB;


namespace Backend.Gestores
{
    public static class Estructuras
    {
        //Usuarios
        public static ListaSimple ListaSimple = new ListaSimple();
        public static string usuarioActual = "";
        public static int idUsuario = 0;
        // Usuarios Logeados
        public static string entrada = "";
        public static string salida = "";


        //Vehiculos
        public static ListaDoble ListaDoble = new ListaDoble();       

        //Repuestos
        public static ArbolAVL arbolRepuestos = new ArbolAVL();

        //Servicios
        public static ArbolBinario arbolServicios = new ArbolBinario();

        //Facturas
        public static ArbolB arbolFacturas = new ArbolB();

    }
}