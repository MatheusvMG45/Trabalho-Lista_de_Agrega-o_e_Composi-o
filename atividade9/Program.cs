using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace atividade9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Filme fil = new Filme();
            Diretor di = new Diretor();
            fil.diretor = di;
            fil.titulo = "O poderoso chefão";
            di.nacionalidade = "Americano";
            di.nome = "Ronal";
            fil.Exibir();

        }
        public class Diretor
        {
            public string nome;
            public string nacionalidade;
        }
        public class Filme
        {
            public string titulo;
            public Diretor diretor;
            public void Exibir()
            {
                Console.WriteLine($"Titulo: {titulo}, Diretor: {diretor.nome}, Nacionalidade: {diretor.nacionalidade}");
            }
        }

    }
}
