using System;
using System.Collections.Generic;
using System.Security.AccessControl;
using System.Text;

namespace Rpg
{
    internal class Jogador : Personagem
    {

        int XpGanho = 10;
        public Dictionary<int, (string nomeMagia, int custoMana, double forcaMagia)> magias = new()
        {
            {1, ("Bola de fogo", 10, 15) },
            {2,("Raio", 15, 20) }
        };

        public Jogador(string nome)
        {
            this.Vida = 100;
            this.Ataque = 5;
            this.Defesa = 1;
            this.Mana = 9999;
            this.Level = 1;
            this.Xp = 0;
            this.Nome = nome;
            this.XpNecessario = CalcularXp();
        }

        public int CalcularXp()
        {
            int xpNecessario = (int)(100 * Math.Pow(1.5, this.Level - 1));
            return xpNecessario;
        }

        public double usar_magia(int num)
        {

            double Multiplicador = Aleatorio();
            double forcaMagia;

            if (this.Mana < magias[num].custoMana)
            {
                return -1;
            }
            forcaMagia = this.magias[num].forcaMagia;
            this.Mana -= this.magias[num].custoMana;

            return (forcaMagia * Multiplicador);
        }

        public void uparXpLevel()
        {
            this.Xp += XpGanho;
            int xpNecessario = this.XpNecessario;
            
            if (this.Xp >= xpNecessario)
            {
                while (Xp >= xpNecessario)
                {
                    this.Level++;
                    this.Ataque += 2;
                    this.XpGanho += 5;
                    this.Xp -= xpNecessario;
                    xpNecessario = CalcularXp();
                }
                Console.WriteLine($"| Você upou para o level {this.Level}!");
                this.XpNecessario = xpNecessario;
            }
            
            
        }

        public override void MostrarStatus()
        {
            base.MostrarStatus();
            Console.WriteLine($"| XP: {this.Xp}/{this.XpNecessario}");
            Console.WriteLine($"| Mana: {this.Mana}\n");
        }

    }
}
