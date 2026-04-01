using System.Security.Cryptography;

namespace PedraPapelTesoura.ConsoleApp
{
    class Computador
    {
        public static int Escolha()
        {
            int jogadaComputador = RandomNumberGenerator.GetInt32(1, 4);

            Console.ForegroundColor = ConsoleColor.Cyan;

            switch (jogadaComputador)
            {
                case 1:
                    Console.WriteLine("Computador escolheu: Pedra");
                    break;

                case 2:
                    Console.WriteLine("Computador escolheu: Papel");
                    break;

                case 3:
                    Console.WriteLine("Computador escolheu: Tesoura");
                    break;

                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Erro Desconhecido!");
                    break;
            }

            Console.ResetColor();
            return jogadaComputador;
        }
    }
}