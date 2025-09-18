using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Trabalho_Lista_de_Agregação_e_Composição
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Livro li = new Livro();
            Autor au = new Autor();
            li.autor = au;
            li.titulo = "A volta dos que nunca foram";
            au.nacionalidade = "Brasileiro";
            au.nome = "Ronaldo";
            li.Exibir();

        }
        public class Autor
        {
            public string nome;
            public string nacionalidade;

        }
        public class Livro
        {
            public string titulo;
            public Autor autor;
            
            public void Exibir()
            {
                Console.WriteLine($"Titulo: {titulo}, Autor: {autor.nome}, Nacionalidade: {autor.nacionalidade}");
            }

        }
    }
}
