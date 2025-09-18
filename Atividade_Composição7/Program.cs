using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividade_Composição7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            TV tv = new TV();
            tv.Assistir();
        }
        public class ControleRemoto
        {
            public void Ligar()
            {
                Console.WriteLine("TV Ligada");
            }
        }
        public class TV
        {
            public ControleRemoto controle;
            public void Assistir()
            {
                controle = new ControleRemoto();
                controle.Ligar();
            }
        }
    }
}
