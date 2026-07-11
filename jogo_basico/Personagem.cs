using System;
using System.Collections.Generic;
using System.Text;

namespace Rpg
{
    internal class Personagem
    {
        private double _vida;
        public int _mana;

        private static Random NumAleatorio = new Random();

        #region Propriedades
        public string Nome { get; set; }

        public double Vida
        {
            get { return _vida; }

            protected set
            {
                _vida = value;

                if (_vida < 0)
                {
                    _vida = 0;
                }
            }
        }

        protected double Ataque { get; set; }

        public double Defesa { get; set; }

        public int Mana
        {
            get
            {
                return _mana;
            }
            set
            {
                _mana = value;
                if (_mana < 0)
                {
                    _mana = 0;
                }
            }
        }

        protected int Xp { get; set; }

        protected int Level { get; set; }

        protected int XpNecessario { get; set; }
        #endregion

        public double Aleatorio()
        {
            double[] Multiplicadores = { 1.0, 1.5, 2 };
            double Multiplicador = Multiplicadores[NumAleatorio.Next(0, 3)];

            return Multiplicador;
        }
        public double Atacar()
        {
            double Multiplicador = Aleatorio();

            return (this.Ataque * Multiplicador);
        }

        public void AlterarVida(double vida)
        {
            Vida += vida;
        }

        public virtual void MostrarStatus()
        {
            Console.WriteLine($"{{ --- Status de {this.Nome} --- }}\n");

            Console.WriteLine($"| Vida: {this.Vida}");
            Console.WriteLine($"| Ataque: {this.Ataque}");
            Console.WriteLine($"| Defesa: {this.Defesa}");
            Console.Write($"| Level: {this.Level}");

        }
    }
}
