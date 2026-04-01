using System.Security.Cryptography;

namespace PedraPapelTesoura.ConsoleApp
{
    internal class Program
    {
        /* 
         
        Jogo Pedra, Papel ou Tesoura

        1. Especificação
        O sistema consiste em um jogo digital de Pedra, Papel e Tesoura, onde um jogador humano compete
        contra o computador ou outro jogador.
        O objetivo é vencer rodadas com base nas regras clássicas:
        ● Pedra vence Tesoura
        ● Tesoura vence Papel
        ● Papel vence Pedra

        2. Requisitos Funcionais Prioritários (MVP)
        Esses são os requisitos mínimos para o jogo funcionar.

        ✅ 2.1 Iniciar o jogo
        ● O sistema deve permitir iniciar uma nova partida.
        ● O jogador deve poder escolher sua jogada:

        ● Pedra
        ● Papel
        ● Tesoura

        ✅ 2.2 Jogada do computador
        ● O sistema deve gerar uma jogada aleatória para o computador.

        ✅ 2.3 Determinar vencedor da rodada
        O sistema deve comparar as jogadas e determinar o resultado:
        ● Empate: jogadas iguais
        ● Vitória do jogador
        ● Vitória do computador

        ✅ 2.4 Exibir resultado
        O sistema deve mostrar:
        ● Jogada do jogador
        ● Jogada do computador
        ● Resultado da rodada

        ✅ 2.5 Jogar múltiplas rodadas
        ● O jogador pode continuar jogando sem reiniciar o sistema.

        EXTRAS:
            1 - Separar o code em versões baseadas na MAIN
                v1 = Programação sequencial
                v2 = Programação Procedural e Estrutural 
                v3 = Separar o projeto em classes funcionais
        */



        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("<<<<< Escolha sua Jogada dentre as opções >>>>>");
                Console.WriteLine("1 - Pedra");
                Console.WriteLine("2 - Papel");
                Console.WriteLine("3 - Tesoura");

                //conferindo o que o jogador jogou
                string? jogadaUsuario = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(jogadaUsuario))
                {
                    Console.WriteLine("Selecione uma opção válida!");
                    continue;
                }

                //conferindo o que o jogador jogou
                else if(jogadaUsuario == "1" || jogadaUsuario == "2" || jogadaUsuario == "3")
                {
                    switch (jogadaUsuario)
                    {
                        case "1":
                            Console.WriteLine($"Jogador Escolheu: Pedra");
                            break;

                        case "2":
                            Console.WriteLine($"Jogador Escolheu: Papel");
                            break;

                        case "3":
                            Console.WriteLine($"Jogador Escolheu: Tesoura");
                            break;

                        default:
                            Console.WriteLine("Erro Desconhecido!");
                            break;
                    }
                }

                else
                {
                    Console.WriteLine("Selecione uma opção de 1 a 3");
                    continue;
                }

                int jogadaComputador = RandomNumberGenerator.GetInt32(1, 4);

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
                }

                if (jogadaUsuario == "1" && jogadaComputador == 3) Console.WriteLine("Usuário Ganhou!");
                else if (jogadaUsuario == "1" && jogadaComputador == 2) Console.WriteLine("Computador Ganhou!");
                else if (jogadaUsuario == "1" && jogadaComputador == 1) Console.WriteLine("Empate!");

                else if (jogadaUsuario == "2" && jogadaComputador == 1) Console.WriteLine("Usuário Ganhou!");
                else if (jogadaUsuario == "2" && jogadaComputador == 2) Console.WriteLine("Empate!");
                else if (jogadaUsuario == "2" && jogadaComputador == 3) Console.WriteLine("Computador Ganhou!");

                else if (jogadaUsuario == "3" && jogadaComputador == 1) Console.WriteLine("Computador Ganhou!");
                else if (jogadaUsuario == "3" && jogadaComputador == 2) Console.WriteLine("Usuário Ganhou!");
                else if (jogadaUsuario == "3" && jogadaComputador == 3) Console.WriteLine("Empate!");

                //fazer a verificação se o jogador deseja continuar ou sair do programa!
                Console.Write("Deseja sair do sistema?: ");
                string? jogadorDesejaContinuar = Console.ReadLine()!.ToUpper();

                if(jogadorDesejaContinuar == "S")
                {
                    Console.WriteLine("Tchau. Até mais!");
                    break;
                }

            }

        }


    }
}
