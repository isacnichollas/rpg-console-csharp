namespace Rpg
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- Bem vindo(a) ---");
            Jogo jogo = new Jogo();
            jogo.Menu();
        }
    }
}
