using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividade_Composição8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Restaurante re = new Restaurante();
            re.ServirCliente();
        }
        public class Cozinha
        {
            public void Ligar()
            {
                Console.WriteLine("Comido sendo preparada");
            }
        }
        public class Restaurante
        {
            public Cozinha coz;
            public void ServirCliente()
            {
                coz = new Cozinha();
                coz.Ligar();
            }
        }
    }
}
