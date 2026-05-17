using System;
using System.Collections.Generic;
using System.Text;

namespace Rpg
{
    internal class Inimigo : Personagem
    {
        public Inimigo(string nome, double vida, double ataque, int level)
        {
            this.nome = nome;
            this.vida = vida;
            this.ataque = ataque;
            this.defesa = 1;
            this.level = level;
            this.xp = CalcularXp();
        }

        
    }
}
