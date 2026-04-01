namespace PedraPapelTesoura.ConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool continuar = true;

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("=== PEDRA PAPEL E TESOURA ===");
            Console.ResetColor();

            while (continuar)
            {
                int jogadaUsuario = Jogador.Escolha();
                int jogadaComputador = Computador.Escolha();

                Jogo.VerificarGanhador(jogadaUsuario, jogadaComputador);

                continuar = Jogo.ContinuarRodando();
            }
        }
    }
}