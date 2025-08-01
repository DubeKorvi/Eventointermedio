using System;

namespace EentosConDatos 
{
    public class PedidoEventArgs : EventArgs
    {

        public string Producto { get; set; }
        public int Cantidad { get; set; }

        public PedidoEventArgs(string producto, int cantidad)
        {
            Producto = producto;
            Cantidad = cantidad;
        }
    }

    public class Tienda 
    { 
        public event EventHandler<PedidoEventArgs> PedidoRealizado;

        public void RealizarPedido(string producto, int cantidad) 
        {
            Console.WriteLine("Tienda: Pedido realizdo");
            PedidoRealizado?.Invoke(this, new PedidoEventArgs(producto, cantidad));
        }
        
    }

    public class Almacen 
    {
        public void ProcesarPeddido(object sender, PedidoEventArgs e)
        {
            Console.WriteLine($"Almacen: Preparon {e.Cantidad} unidades del producto{e.Producto}");
        }
    }

    class program
    {
        static void Main()
        {
            var tienda = new Tienda();
            var almacen = new Almacen();

            tienda.PedidoRealizado += almacen.ProcesarPeddido;

            tienda.RealizarPedido("Laptos Gamer", 5);
            Console.ReadKey();
        }
    
    
    }
}