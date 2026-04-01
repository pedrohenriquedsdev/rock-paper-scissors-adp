namespace PedraPapelTesoura.ConsoleApp
{
    class Jogador
    {
        public static int Escolha()
        {
            while (true)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("<<<<< Escolha sua Jogada dentre as opções >>>>>");
                Console.WriteLine("1 - Pedra");
                Console.WriteLine("2 - Papel");
                Console.WriteLine("3 - Tesoura");
                Console.ResetColor();

                string? strJogadaUsuario = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(strJogadaUsuario))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Selecione uma opção válida!");
                    Console.ResetColor();
                    continue;
                }

                else if (strJogadaUsuario == "1" || strJogadaUsuario == "2" || strJogadaUsuario == "3")
                {
                    int jogadaUsuario = Convert.ToInt32(strJogadaUsuario);

                    Console.ForegroundColor = ConsoleColor.Green;

                    switch (jogadaUsuario)
                    {
                        case 1:
                            Console.WriteLine("Jogador escolheu: Pedra");
                            break;

                        case 2:
                            Console.WriteLine("Jogador escolheu: Papel");
                            break;

                        case 3:
                            Console.WriteLine("Jogador escolheu: Tesoura");
                            break;

                        default:
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Erro Desconhecido!");
                            break;
                    }

                    Console.ResetColor();
                    return jogadaUsuario;
                }

                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Selecione uma opção de 1 a 3");
                    Console.ResetColor();
                    continue;
                }
            }
        }
    }
}