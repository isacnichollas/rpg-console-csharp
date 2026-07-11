using System;
using System.Collections.Generic;
using System.Numerics;
using System.Security.AccessControl;
using System.Text;

namespace Rpg
{
    internal class Jogador : Personagem
    {
        #region Atributos
        int XpGanho = 10;
        private Dictionary<int, (string NomeMagia, int CustoMana, double ForcaMagia)> Magias = new()
        {
            {1, ("Bola de fogo", 10, 15) },
            {2,("Raio", 15, 20) }
        };

        int _mana;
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
        #endregion
        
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


        #region MetodosStatus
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

        private int CalcularXp()
        {
            int xpNecessario = (int)(100 * Math.Pow(1.5, this.Level - 1));
            return xpNecessario;
        }
        #endregion


        #region MetodosMagia
        public void MostrarMagias()
        {
            foreach (var magia in Magias)
            {
                Console.WriteLine($"| {magia.Key} - {magia.Value.NomeMagia}: {magia.Value.CustoMana} Mana");
            }
        }


        public double UsarMagia(int op)
        {
            if (!Magias.ContainsKey(op))
            {
                return -1;
            }

            if (Mana < Magias[op].CustoMana)
            {
                return -2;
            }

            Mana -= Magias[op].CustoMana;

            double multiplicador = Aleatorio();

            return Magias[op].ForcaMagia * multiplicador;
        }
        #endregion
    }
}
