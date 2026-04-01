# 🎮 Pedra Papel Tesoura (C# Console)

![Gameplay](docs/WindowsTerminal_eN2csXMgiJ.gif)

Um jogo clássico de Pedra, Papel e Tesoura desenvolvido em **C#** com foco em lógica, validação de entradas e estrutura de código limpa.  
Perfeito para treinar lógica condicional e manipulação de console no **.NET 10**.

---

## 🚀 Funcionalidades

🔹 **Versão 1**  
- Input do jogador  
- Escolha entre Pedra, Papel ou Tesoura  
- Computador escolhe aleatoriamente  
- Validação de entradas  

🔹 **Versão 2**  
- Sistema de partidas contínuas  
- Mensagem de empate, vitória ou derrota  
- Opção de sair do jogo a qualquer momento  
- Exibição clara das jogadas do jogador e do computador  

---

## 🎮 Como funciona

1. O jogador escolhe sua jogada:  

1 - Pedra
2 - Papel
3 - Tesoura

2. O computador escolhe aleatoriamente sua jogada.  
3. O resultado é exibido:
- Empate ✅  
- Jogador venceu 🏆  
- Computador venceu ⚔️  
4. O jogador decide se deseja continuar ou sair do jogo.

Exemplo de execução:


<<<<< Escolha sua Jogada dentre as opções >>>>>
1 - Pedra
2 - Papel
3 - Tesoura
1
Jogador escolheu: Pedra
Computador escolheu: Pedra
Empate!
Deseja sair do sistema? (S para sair): n

<<<<< Escolha sua Jogada dentre as opções >>>>>
1 - Pedra
2 - Papel
3 - Tesoura
3
Jogador escolheu: Tesoura
Computador escolheu: Pedra
Tesoura vs Pedra
O computador venceu.
Deseja sair do sistema? (S para sair): n

<<<<< Escolha sua Jogada dentre as opções >>>>>
1 - Pedra
2 - Papel
3 - Tesoura
2
Jogador escolheu: Papel
Computador escolheu: Papel
Empate!
Deseja sair do sistema? (S para sair): s
Tchau. Até mais!


---

## 🛠️ Tecnologias utilizadas

- C#  
- .NET 10  
- Console Application  
- `Random` para jogada aleatória do computador  

---

## 📌 Conceitos aplicados

- Estruturas condicionais (`if`, `switch`)  
- Estruturas de repetição (`while`)  
- Validação de entrada do usuário  
- Lógica de jogo  
- Separação de responsabilidades em métodos  

---

## ▶️ Como executar

```bash
# Clone o repositório
git clone https://github.com/seu-usuario/pedra-papel-tesoura.git

# Acesse a pasta
cd pedra-papel-tesoura

# Execute o projeto
dotnet run
📈 Possíveis melhorias
Ranking de vitórias e derrotas
Estatísticas de partidas
Interface gráfica (WinForms / WPF)
Sons e feedback visual
Multiplayer local ou online
👨‍💻 Autor

Pedro Henrique dos Santos - Focado em evolução como Dev Backend C# .NET