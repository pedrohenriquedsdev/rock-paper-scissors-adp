namespace PedraPapelTesoura.ConsoleApp
{
    class Jogo
    {
        public static void VerificarGanhador(int jogadaUsuario, int jogadaComputador)
        {
            const int ESCOLHA_PEDRA = 1;
            const int ESCOLHA_PAPEL = 2;
            const int ESCOLHA_TESOURA = 3;

            Console.ForegroundColor = ConsoleColor.Magenta;

            if (jogadaUsuario == jogadaComputador)
            {
                Console.WriteLine("Empate!");
            }
            else if (jogadaUsuario == ESCOLHA_PEDRA)
            {
                Console.Write("Pedra vs ");

                if (jogadaComputador == ESCOLHA_PAPEL)
                {
                    Console.WriteLine("Papel");
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("O computador venceu.");
                }
                else if (jogadaComputador == ESCOLHA_TESOURA)
                {
                    Console.WriteLine("Tesoura");
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Você venceu.");
                }
            }
            else if (jogadaUsuario == ESCOLHA_PAPEL)
            {
                Console.Write("Papel vs ");

                if (jogadaComputador == ESCOLHA_TESOURA)
                {
                    Console.WriteLine("Tesoura");
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("O computador venceu.");
                }
                else if (jogadaComputador == ESCOLHA_PEDRA)
                {
                    Console.WriteLine("Pedra");
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Você venceu.");
                }
            }
            else if (jogadaUsuario == ESCOLHA_TESOURA)
            {
                Console.Write("Tesoura vs ");

                if (jogadaComputador == ESCOLHA_PEDRA)
                {
                    Console.WriteLine("Pedra");
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("O computador venceu.");
                }
                else if (jogadaComputador == ESCOLHA_PAPEL)
                {
                    Console.WriteLine("Papel");
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Você venceu.");
                }
            }

            Console.ResetColor();
        }

        public static bool ContinuarRodando()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("Deseja sair do sistema? (S para sair): ");
            Console.ResetColor();

            string? jogadorDesejaContinuar = Console.ReadLine()!.ToUpper();

            if (jogadorDesejaContinuar == "S")
            {
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.WriteLine("Tchau. Até mais!");
                Console.ResetColor();
                return false;
            }

            return true;
        }
    }
}