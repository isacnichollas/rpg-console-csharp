using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;

namespace Rpg
{
    internal class Jogo
    {
        Jogador player;
        public void Menu()
        {
            Console.Write("Para iniciar insira o nome do jogador: ");
            string nome = Console.ReadLine();
            player = new Jogador(nome);

            int op;
            do
            {
                Console.Clear();
                Console.WriteLine("--- Jogo ---\n");
                Console.WriteLine("| 1 - Lutar");
                Console.WriteLine("| 2 - Mostrar Status");
                Console.WriteLine("| 0 - Sair\n");

                Console.Write("| Opção: ");
                op = int.Parse(Console.ReadLine());

                switch (op)
                {
                    case 0:
                        break;
                    case 1:
                        Lutar();
                        break;
                    case 2:
                        player.MostrarStatus();
                        break;
                    default:
                        Console.WriteLine("Opção inválida\n");
                        Console.Write("Aperte qualquer tecla para prosseguir...");
                        Console.ReadKey();
                        break;
                }

            } while (op != 0);
            

        }
        
        double menuMagia()
        {
            int op;
            do
            {
                Console.Clear();
                Console.WriteLine("--- Escolha uma magia ---\n");
                foreach (var magia in player.magias)
                {
                    Console.WriteLine($"| {magia.Key} - {magia.Value.nomeMagia}: {magia.Value.custoMana} Mana");
                }
                Console.WriteLine("| 0 - Sair\n");

                Console.WriteLine($"| Mana: {player.mana}\n");
                Console.Write("| Opção: ");
                op = int.Parse(Console.ReadLine());

                if (player.magias.ContainsKey(op))
                {
                    double poderMagia = player.usar_magia(op);
                    if (poderMagia < 0)
                    {
                        Console.WriteLine("| Você não tem mana suficiente para usar essa magia!\n");
                        Console.WriteLine($"| Você tem {player.mana} de mana\n");
                    }
                    else
                    {
                        return poderMagia;
                    }
                    
                }

                else if (op == 0) return -1;

                else
                {
                    Console.WriteLine("Essa magia não existe");
                }
                Console.Write("Aperte qualquer tecla para prosseguir...");
                Console.ReadKey();
            } while (true);
            

        }

        Inimigo GerarInimigo()
        {
            
            Random random = new Random();
            int sorteio = random.Next(1, 4);

            if (sorteio == 1) return new Inimigo("Goblin", 30, 8, 3);
            if (sorteio == 2) return new Inimigo("Orc", 60, 15, 5);
            return new Inimigo("Slime", 20, 5, 1);
        }
        
        void Lutar()
        {
            int atual = 0;
            int op = 0;
            
            Inimigo inimigoAtual = GerarInimigo();
            string[] turnoAtual = {player.nome, inimigoAtual.nome };
            do
            {
                Console.Clear();
                Console.WriteLine($"--- Turno de {turnoAtual[atual]} ---");
                Console.WriteLine("| 1 - Atacar");
                Console.WriteLine("| 2 - Defender");
                Console.WriteLine("| 3 - Usar Magia\n");

                Console.WriteLine($"-- Informações de {player.nome} --");
                Console.WriteLine($"| Vida: {player.vida}");
                Console.WriteLine($"| Level: {player.level} | XP: {player.xp}\n");

                Console.WriteLine($"-- Informações de {inimigoAtual.nome} --");

                Console.WriteLine($"| Vida: {inimigoAtual.vida}");
                Console.WriteLine($"| Level: {inimigoAtual.level} | XP: {inimigoAtual.xp}\n");
                if (atual == 0)
                {
                    Console.Write("|Opção: ");
                    op = int.Parse(Console.ReadLine());

                    switch (op)
                    {
                        case 1:
                            double poderAtaque = player.Atacar()*inimigoAtual.defesa;
                            inimigoAtual.vida -= poderAtaque;
                            Console.WriteLine($"| Você atacou e causou {poderAtaque} de dano!\n");
                            
                            inimigoAtual.defesa = 1;
                            break;

                        case 2:
                            Console.WriteLine($"| {player.nome} defendeu!\n");
                            player.defesa = 0.5;
                            break;

                        case 3:
                            double danoMagia = menuMagia();
                            if (danoMagia < 0) continue;

                            danoMagia *= inimigoAtual.defesa;
                            inimigoAtual.vida -= danoMagia;
                            Console.WriteLine($"| Você usou uma magia e causou {danoMagia} de dano!\n");
                            inimigoAtual.defesa = 1;
                            break;

                        default:
                            Console.WriteLine("Opção inválida\n");
                            break;

                    }
                    atual++;
                }
                else
                {
                    inimigoTurno(inimigoAtual);
                    atual--;
                }

                player.mana++;

                if (player.vida <= 0)
                {
                    Console.WriteLine("---- Você morreu ----");
                }
                else if (inimigoAtual.vida <= 0)
                {
                    Console.WriteLine($"---- {inimigoAtual.nome} morreu ----");
                    player.uparXpLevel();
                }

                inimigoAtual.defesa = 1;
                player.defesa = 1;
                Console.Write("Aperte qualquer tecla para prosseguir...");
                Console.ReadKey();

            } while (inimigoAtual.vida > 0 && player.vida > 0);
            
        }

        void inimigoTurno(Inimigo inimigoAtual)
        {
            Random random = new Random();
            int sorteio = random.Next(1, 3);

            Console.WriteLine($"| O inimigo está pensando...");
            Thread.Sleep(1500);
            if (sorteio == 1)
            {
                double danoInimigo = inimigoAtual.Atacar()*player.defesa;
                player.vida -= danoInimigo;
                Console.WriteLine($"| O inimigo atacou e causou {danoInimigo} de dano!\n");
                player.defesa = 1;
            }
            else {
                inimigoAtual.defesa = 0.5;
                Console.WriteLine("| O inimigo defendeu!\n");
            }

        }

    }
}
