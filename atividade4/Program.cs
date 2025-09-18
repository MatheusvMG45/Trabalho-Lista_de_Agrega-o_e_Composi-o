using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace atividade4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Time ti = new Time();
            Jogador jo = new Jogador();
            ti.joga = jo;
            ti.nomeT = "Palmeiras";
            jo.nome = "Ronaldo";
            jo.posicao = "Atacante";
            ti.Exibir();
        }
        public class Jogador
        {
            public string nome;
            public string posicao;
           
        }
        public class Time
        {
            public string nomeT;
            public Jogador joga;
            public void Exibir()
            {
                Console.WriteLine($"O jogador {joga.nome} do time {nomeT}, joga na posição de {joga.posicao}");
            }
        }

    }
}
