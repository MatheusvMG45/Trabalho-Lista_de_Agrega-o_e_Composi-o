using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividade_Composição4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Escola es = new Escola();
            es.IniciarAula();
        }
        public class SalaDeAula
        {
            public void AbrirSala()
            {
                Console.WriteLine("Sala de aula aberta");
            }

        }
        public class Escola
        {
            public SalaDeAula sala;

            public void IniciarAula()
            {
                sala = new SalaDeAula();
                sala.AbrirSala();
            }
        }
    }
}
