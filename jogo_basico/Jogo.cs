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

        private static readonly Random random = new Random();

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
                        Console.Clear();
                        player.MostrarStatus();
                        Console.Write("Aperte qualquer tecla para prosseguir...");
                        Console.ReadKey();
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

                Console.WriteLine($"| Mana: {player.Mana}\n");
                Console.Write("| Opção: ");
                op = int.Parse(Console.ReadLine());

                if (player.magias.ContainsKey(op))
                {
                    double poderMagia = player.usar_magia(op);
                    if (poderMagia < 0)
                    {
                        Console.WriteLine("| Você não tem mana suficiente para usar essa magia!\n");
                        Console.WriteLine($"| Você tem {player.Mana} de mana\n");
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

        public int NumAleatorio(int min, int max)
        {
            int sorteio = random.Next(min, max + 1);

            return sorteio;
        }
        Inimigo GerarInimigo()
        {
            int sorteio = NumAleatorio(1, 3);

            if (sorteio == 1) return new Inimigo("Goblin", 30, 8, 3);
            if (sorteio == 2) return new Inimigo("Orc", 60, 15, 5);
            return new Inimigo("Slime", 20, 5, 1);
        }
        
        void Lutar()
        {
            int atual = 0;
            int op = 0;
            
            Inimigo inimigoAtual = GerarInimigo();
            string[] turnoAtual = {player.Nome, inimigoAtual.Nome };
            do
            {
                Console.Clear();
                Console.WriteLine($"{{ --- Turno de {turnoAtual[atual]} --- }}");
                Console.WriteLine("| 1 - Atacar");
                Console.WriteLine("| 2 - Defender");
                Console.WriteLine("| 3 - Usar Magia\n");

                Console.WriteLine(" - - - - - - - - - - - - - -\n");

                player.MostrarStatus();

                inimigoAtual.MostrarStatus();
                if (atual == 0)
                {
                    Console.Write("\n\n|Opção: ");
                    op = int.Parse(Console.ReadLine());

                    switch (op)
                    {
                        case 1:
                            double poderAtaque = player.Atacar()*inimigoAtual.Defesa;
                            inimigoAtual.AlterarVida(-poderAtaque);
                            Console.WriteLine($"| Você atacou e causou {poderAtaque} de dano!\n");
                            
                            inimigoAtual.Defesa = 1;
                            break;

                        case 2:
                            Console.WriteLine($"| {player.Nome} defendeu!\n");
                            player.Defesa = 0.5;
                            break;

                        case 3:
                            double danoMagia = menuMagia();
                            if (danoMagia < 0) continue;

                            danoMagia *= inimigoAtual.Defesa;
                            inimigoAtual.AlterarVida(-danoMagia);
                            Console.WriteLine($"| Você usou uma magia e causou {danoMagia} de dano!\n");
                            inimigoAtual.Defesa = 1;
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

                player.Mana++;

                if (player.Vida <= 0)
                {
                    Console.WriteLine("---- Você morreu ----");
                }
                else if (inimigoAtual.Vida <= 0)
                {
                    Console.WriteLine($"---- {inimigoAtual.Nome} morreu ----");
                    player.uparXpLevel();
                }

                inimigoAtual.Defesa = 1;
                player.Defesa = 1;
                Console.Write("Aperte qualquer tecla para prosseguir...");
                Console.ReadKey();

            } while (inimigoAtual.Vida > 0 && player.Vida > 0);
            
        }

        void inimigoTurno(Inimigo inimigoAtual)
        {
            int sorteio = NumAleatorio(1, 2);

            Console.WriteLine($"\n\n4| O inimigo está pensando...");
            Thread.Sleep(1500);
            if (sorteio == 1)
            {
                double danoInimigo = inimigoAtual.Atacar()*player.Defesa;
                player.AlterarVida(-danoInimigo);
                Console.WriteLine($"| O inimigo atacou e causou {danoInimigo} de dano!\n");
                player.Defesa = 1;
            }
            else {
                inimigoAtual.Defesa = 0.5;
                Console.WriteLine("| O inimigo defendeu!\n");
            }

        }

    }
}
