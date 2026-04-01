namespace PedraPapelTesoura.ConsoleApp
{
    class Jogador
    {
     public static int Escolha()
            {
                while (true)
                {
                    Console.WriteLine("<<<<< Escolha sua Jogada dentre as opções >>>>>");
                    Console.WriteLine("1 - Pedra");
                    Console.WriteLine("2 - Papel");
                    Console.WriteLine("3 - Tesoura");

                    //conferindo o que o jogador jogou
                    string? strJogadaUsuario = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(strJogadaUsuario))
                    {
                        Console.WriteLine("Selecione uma opção válida!");
                        continue;
                    }

                    //conferindo o que o jogador jogou
                    else if (strJogadaUsuario == "1" || strJogadaUsuario == "2" || strJogadaUsuario == "3")
                    {
                        int jogadaUsuario = Convert.ToInt32(strJogadaUsuario);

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
                                Console.WriteLine("Erro Desconhecido!");
                                break;
                        }

                        return jogadaUsuario;
                    }

                    else
                    {
                        Console.WriteLine("Selecione uma opção de 1 a 3");
                        continue;
                    }
                }
            }
    }
}