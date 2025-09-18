using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividade_Composição3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Carro car = new Carro();
            car.Dirigir();
        }
        public class Motor
        {
            public void Ligar()
            {
                Console.WriteLine("Motor Ligado");
            }

        }
        public class Carro
        {
            public Motor motor;

            public void Dirigir()
            {
                motor = new Motor();
                motor.Ligar();
            }
        }
    }
}
