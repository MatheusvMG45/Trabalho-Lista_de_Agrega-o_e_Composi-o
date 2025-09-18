using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace atividade10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Musica mu = new Musica();
            Cantor ca = new Cantor();
            mu.cantor = ca;
            mu.titulo = "Imagine";
            ca.nome = "John Lennon Ronaldo";
            ca.estiloMusica = "Rock";
            mu.Exibir();
        }
        public class Cantor
        {
            public string nome;
            public string estiloMusica;
        }
        public class Musica
        {
            public string titulo;
            public Cantor cantor;
            public void Exibir()
            {
                Console.WriteLine($"A música {titulo} é cantada por {cantor.nome}, que canta {cantor.estiloMusica}");
            }
        }


    }
}
