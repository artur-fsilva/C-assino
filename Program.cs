class Program
{
    static void Main()
    {

        Console.OutputEncoding = System.Text.Encoding.UTF8;

        string[] figuras = new string[] {"💯", "🎰", "🃏", "♦️" };
        string slot1, slot2, slot3;
        int saldo, aposta, profit, saque;
        bool rodando = true; ;
        Random random = new Random();

        System.Console.WriteLine("Bem-Vindo ao C#ssino!!🎰");

        System.Console.WriteLine();

        System.Console.WriteLine("Digite quanto quer depositar de saldo.");
        saldo = int.Parse(Console.ReadLine());

        System.Console.WriteLine();

        System.Console.WriteLine("Digite quanto quer apostar.");
        aposta = int.Parse(Console.ReadLine());

        System.Console.WriteLine();

        while (rodando)
        {
            System.Console.WriteLine("=== Menu do C#ssino ===");
            System.Console.WriteLine("1 - Rodar ");
            System.Console.WriteLine("2 - Sacar ");
            System.Console.WriteLine("3 - Saldo ");
            System.Console.WriteLine("4 - Alterar Valor da Aposta");
            System.Console.WriteLine("5 - Sair ");

            string opcao = Console.ReadLine();

            switch (opcao)
            {

                case "1":
                    System.Console.WriteLine("🎰 Rodando Caça-Níquel...");
                    System.Console.WriteLine();
                    slot1 = figuras[random.Next(figuras.Length)];
                    slot2 = figuras[random.Next(figuras.Length)];
                    slot3 = figuras[random.Next(figuras.Length)];

                    System.Console.WriteLine($"{slot1} | {slot2} | {slot3}");
                    if (slot1 == slot2 && slot2 == slot3)
                    {
                        profit = aposta * 8;
                        saldo += profit;
                        System.Console.WriteLine($"Você Ganhou R${profit}! Parabéns!");
                        System.Console.WriteLine();
                    }

                    else
                    {
                        System.Console.WriteLine($"Sinto Muito! Você Perdeu!");
                        System.Console.WriteLine();
                        saldo -= aposta;
                    }

                    System.Console.WriteLine($"Seu novo saldo é R${saldo}");
                    System.Console.WriteLine();
                    break;

                case "2":
                    System.Console.WriteLine("Digite o valor que deseja sacar.");
                    saque = int.Parse(Console.ReadLine());
                    System.Console.WriteLine();

                    if (saque > saldo)
                    {
                        System.Console.WriteLine("O valor que deseja sacar é maior que o saldo disponível na conta.");
                    }
                    
                    else
                    {
                    saldo -= saque;
                    System.Console.WriteLine($"Seu novo saldo é R${saldo}."); 
                    }


                    break;


                case "3":
                    System.Console.WriteLine($"Saldo: R${saldo}");
                    break;

                case "4":
                    System.Console.WriteLine("Digite o novo valor da aposta.");
                    aposta = int.Parse(Console.ReadLine());
                    break; 

                case "5":
                    System.Console.WriteLine("Muito obrigado por brincar!");
                    System.Console.WriteLine("Saindo...");
                    rodando = false;
                    break;
            }
        }


    }
}