using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace atividade6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Funcionario fun = new Funcionario();
            Empresa emp = new Empresa();
            fun.nome = "Gabriel";
            fun.cargo = "Professor";
            emp.funcio = fun;
            emp.nomeEm = "SENAI";
            emp.exibir();
        }
        public class Funcionario
        {
            public string nome;
            public string cargo;

        }
        public class Empresa
        {
            public string nomeEm;
            public Funcionario funcio;

            public void exibir()
            {
                Console.WriteLine($"O funcionario {funcio.nome} da impresa {nomeEm}, está no cargo de {funcio.cargo}");
            }
        }
    }
}
