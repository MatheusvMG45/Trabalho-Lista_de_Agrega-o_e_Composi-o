using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividade_Composição9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Avião av = new Avião();
            av.MetodoVoo();
        }
        public class PilotoDeAvião
        {
            public void Ativar()
            {
                Console.WriteLine("Piloto automatico do avião ativado!");
            }
        }
        public class Avião
        {
            public PilotoDeAvião pilotoDeAvião;
            public void MetodoVoo()
            {
                pilotoDeAvião = new PilotoDeAvião();
                pilotoDeAvião.Ativar();
            }
        }
    }
}
