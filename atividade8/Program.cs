using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace atividade8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Carro ca = new Carro();
            Motorista mo = new Motorista();
            ca.motorista = mo;
            ca.modelo = "Fusca";
            mo.nome = "Ronaldo";
            mo.cnh = "123456789";
            ca.Exibir();
        }
        public class Motorista
        {
            public string nome;
            public string cnh;
        }
        public class Carro
        {
            public string modelo;
            public Motorista motorista;
            public void Exibir()
            {
                Console.WriteLine($"O motorista {motorista.nome}, CNH {motorista.cnh}, está dirigindo o carro modelo {modelo}");
            }
        }
    }
}
