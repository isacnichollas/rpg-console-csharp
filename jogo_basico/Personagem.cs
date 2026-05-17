using System;
using System.Collections.Generic;
using System.Text;

namespace Rpg
{
    internal class Personagem
    {
        public string nome;
        public double vida, ataque, defesa;
        public int mana, level, xp;
        public int xpNecessario;


        public int CalcularXp()
        {
            int xpNecessario = (int)(100 * Math.Pow(1.5, this.level - 1));
            return xpNecessario;
        }
        public double Aleatorio()
        {
            Random Aleatorio = new Random();
            double[] Multiplicadores = { 1.0, 1.5, 2 };
            double Multiplicador = Multiplicadores[Aleatorio.Next(0, 3)];

            return Multiplicador;
        }
        public double Atacar()
        {
            double Multiplicador = Aleatorio();

            return (this.ataque * Multiplicador);
        }
    }
}
