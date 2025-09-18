using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ativodade_Composição2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Casa ca = new Casa();
            ca.EntrarCasa();
        }
        public class Porta
        {
            public void Abrir()
            {
                Console.WriteLine("A porta foi aberta");
            }
        }
        public class Casa
        {
            public Porta porta;

            public void EntrarCasa()
            {
                porta = new Porta();
                porta.Abrir();
            }
        }
    }
}
