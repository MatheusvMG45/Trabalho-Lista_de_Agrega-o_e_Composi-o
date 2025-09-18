using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace atividade2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Diciplina di = new Diciplina();
            Professor pr = new Professor();
            di.pro = pr;
            di.nomeD = "C#";
            pr.especialidade = "banco de dados";
            pr.nome = "Andre";
            di.Exibir();

        }
        public class Professor
        {
            public string nome;
            public string especialidade;

        }
        public class Diciplina
        {
            public string nomeD;
            public Professor pro;

            public void Exibir()
            {
                Console.WriteLine($"O professor de {nomeD} se chama {pro.nome}, onde sua especialidade é em {pro.especialidade}");
            }
        }
    }
}
