using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividade_Coposição10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Impressora im = new Impressora();
            im.Imprimir();
        }
        public class Cartucho
        {
            public void Usar()
            {
                Console.WriteLine("Cartucho inserido");
            }

        }
        public class Impressora
        {
            public Cartucho cartucho;
            public void Imprimir()
            {
                cartucho = new Cartucho();
                cartucho.Usar();
            }
        }
        
            
        
    }
}
