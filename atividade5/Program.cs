using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace atividade5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Paciente pa = new Paciente();
            Medico me = new Medico();
            pa.nomeP = "Carlos";
            me.nome = "Ana Ronaldo";
            me.especialidade = "Cardiologista";
            pa.med = me;
            pa.Exibir();

        }
        public class Medico
        {
            public string nome;
            public string especialidade;
        }
        public class Paciente
        {
            public string nomeP;
            public Medico med;
            public void Exibir()
            {
                Console.WriteLine($"O paciente {nomeP} está sendo atendido pelo médico {med.nome}, que é especialista em {med.especialidade}");
            }
        }
    }
}
