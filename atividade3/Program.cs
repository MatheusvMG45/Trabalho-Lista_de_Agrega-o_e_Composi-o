using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace atividade3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Cliente cli = new Cliente();
            NumeroPedido np = new NumeroPedido();
            cli.nome = "Ronald";
            np.cliente = cli;
            np.numeroCompra = 123;
            np.exibir();
        }
        public class Cliente
        {
            public string nome;

        }
        public class NumeroPedido
        {
            public int numeroCompra;
            public Cliente cliente;

            public void exibir()
            {
                Console.WriteLine($"O {cliente.nome} da compra {numeroCompra}");
            }
        }
    }
}

