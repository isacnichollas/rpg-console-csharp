using System;
using System.Collections.Generic;
using System.Security.AccessControl;
using System.Text;

namespace Rpg
{
    internal class Jogador : Personagem
    {

        int xpGanho = 10;
        public Dictionary<int, (string nomeMagia, int custoMana, double forcaMagia)> magias = new()
        {
            {1, ("Bola de fogo", 10, 15) },
            {2,("Raio", 15, 20) }
        };

        public Jogador(string nome)
        {
            this.vida = 100;
            this.ataque = 5;
            this.defesa = 1;
            this.mana = 5;
            this.level = 1;
            this.xp = 0;
            this.nome = nome;
            this.xpNecessario = CalcularXp();
        }

        public double usar_magia(int num)
        {

            double Multiplicador = Aleatorio();
            double forcaMagia;

            if (this.mana < magias[num].custoMana)
            {
                return -1;
            }
            forcaMagia = this.magias[num].forcaMagia;
            this.mana -= this.magias[num].custoMana;

            return (forcaMagia * Multiplicador);
        }

        public void uparXpLevel()
        {
            this.xp += xpGanho;
            int xpNecessario = this.xpNecessario;
            
            if (this.xp >= xpNecessario)
            {
                while (xp >= xpNecessario)
                {
                    this.level++;
                    this.ataque += 2;
                    this.xpGanho += 5;
                    this.xp -= xpNecessario;
                    xpNecessario = CalcularXp();
                }
                Console.WriteLine($"| Você upou para o level {this.level}!");
                this.xpNecessario = xpNecessario;
            }
            
            
        }
        public void MostrarStatus()
        {
            Console.Clear();
            Console.WriteLine($"--- Status de {this.nome} ---\n");
            Console.WriteLine($"| Vida: {this.vida}");
            Console.WriteLine($"| Ataque: {this.ataque}");
            Console.WriteLine($"| Defesa: {this.defesa}");
            Console.WriteLine($"| Mana: {this.mana}");
            Console.WriteLine($"| Level: {this.level}");
            Console.WriteLine($"| XP: {this.xp}/{this.xpNecessario}\n");

            Console.Write("Aperte qualquer tecla para prosseguir...");
            Console.ReadKey();
        }
    }
}
