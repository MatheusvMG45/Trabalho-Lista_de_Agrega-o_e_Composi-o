using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividade_Composição1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Computador pc = new Computador();
            pc.ligar();
        }
        public class Processador
        {
            public void Exibir()
            {
                Console.WriteLine("Processador iniciado!");
            }
        }
        public class Computador
        { 
            public Processador pro;

            public void ligar()
            {
                pro = new Processador();
                pro.Exibir();
                
            }

        }
    }
}
