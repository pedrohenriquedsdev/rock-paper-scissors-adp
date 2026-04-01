namespace PedraPapelTesoura.ConsoleApp
{
    class Jogo
    {
     public static void VerificarGanhador(int jogadaUsuario, int jogadaComputador)
            {
                const int ESCOLHA_PEDRA = 1;
                const int ESCOLHA_PAPEL = 2;
                const int ESCOLHA_TESOURA = 3;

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
                        Console.WriteLine("O computador venceu.");
                    }
                    else if (jogadaComputador == ESCOLHA_TESOURA)
                    {
                        Console.WriteLine("Tesoura");
                        Console.WriteLine("Você venceu.");
                    }
                }
                else if (jogadaUsuario == ESCOLHA_PAPEL)
                {
                    Console.Write("Papel vs ");

                    if (jogadaComputador == ESCOLHA_TESOURA)
                    {
                        Console.WriteLine("Tesoura");
                        Console.WriteLine("O computador venceu.");
                    }
                    else if (jogadaComputador == ESCOLHA_PEDRA)
                    {
                        Console.WriteLine("Pedra");
                        Console.WriteLine("Você venceu.");
                    }
                }
                else if (jogadaUsuario == ESCOLHA_TESOURA)
                {
                    Console.Write("Tesoura vs ");

                    if (jogadaComputador == ESCOLHA_PEDRA)
                    {
                        Console.WriteLine("Pedra");
                        Console.WriteLine("O computador venceu.");
                    }
                    else if (jogadaComputador == ESCOLHA_PAPEL)
                    {
                        Console.WriteLine("Papel");
                        Console.WriteLine("Você venceu.");
                    }
                }
            }

            public static bool ContinuarRodando()
            {
                Console.Write("Deseja sair do sistema?: ");
                string? jogadorDesejaContinuar = Console.ReadLine()!.ToUpper();

                if (jogadorDesejaContinuar == "S")
                {
                    Console.WriteLine("Tchau. Até mais!");
                    return false;
                }

                return true;
            }
    }
}