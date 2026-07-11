using System;
using System.Collections.Generic;
using System.Text;

namespace Rpg
{
    internal class Inimigo : Personagem
    {
        public Inimigo(string nome, double vida, double ataque, int level)
        {
            this.Nome = nome;
            this.Vida = vida;
            this.Ataque = ataque;
            this.Defesa = 1;
            this.Level = level;
        }

    }
}
