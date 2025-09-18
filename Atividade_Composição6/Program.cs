using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividade_Composição6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Livro li = new Livro();
            li.Ler();
        }
        public class Pagina
        {
            public void Abrir()
            {
                Console.WriteLine("Página aberta");
            }
        }
        public class Livro
        {
            public Pagina pagina;
            public void Ler()
            {
                pagina = new Pagina();
                pagina.Abrir();
            }
        }
        
    }
}   
