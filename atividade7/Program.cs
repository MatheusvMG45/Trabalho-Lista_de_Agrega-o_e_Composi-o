using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace atividade7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Curso cu = new Curso();
            Aluno al = new Aluno();
            cu.aluno = al;
            cu.nomeCurso = "Informatica";
            al.nome = "Ronaldo";
            al.matricula = 12345;
            cu.Exibir();
        }
        public class Aluno
        {
            public string nome;
            public int matricula;
        }
        public class Curso
        {
            public string nomeCurso;
            public Aluno aluno;

            public void Exibir()
            {
                Console.WriteLine($"O aluno {aluno.nome}, matrícula {aluno.matricula}, está matriculado no curso {nomeCurso}");
            }
        }
    }
}
