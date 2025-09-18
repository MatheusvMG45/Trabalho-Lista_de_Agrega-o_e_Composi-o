using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividdade_Composição
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Telefone te = new Telefone();
            te.MetodoLigar();
        }
        public class Chip
        {
            public void Ativar()
            {
                Console.WriteLine("Chip ativado!");
            }

        }
        public class Telefone
        {
            public Chip chip;

            public void MetodoLigar()
            {
                chip = new Chip();
                chip.Ativar();
            }


        }
    }   
}