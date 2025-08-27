using System;

class DescontoInteligente
{
    static void Main()
    {
        // Lê o valor original do produto
        double valorOriginal = Convert.ToDouble(Console.ReadLine());

        // Lê a porcentagem de desconto
        double porcentagemDesconto = Convert.ToDouble(Console.ReadLine());

        // TODO: Verifique se o desconto está dentro de um intervalo válido
        if (porcentagemDesconto > 1 && porcentagemDesconto < 100)
        {    
            // TODO: Calcule o valor final do produto
            double valorFinal = valorOriginal - ((valorOriginal * porcentagemDesconto) / 100);

            // Exibe o valor com duas casas decimais
            Console.WriteLine($"{valorFinal:F2}");
        }
    }
}

/*using System;

class CalculoFreteRapido
{
    static void Main()
    {
        // Lê o peso em quilos
        double peso = Convert.ToDouble(Console.ReadLine());

        // TODO: Leia o valor do frete por quilo
        double valorFretePorQuilo = Convert.ToDouble(Console.ReadLine());

        // TODO: Calcule o valor total do frete
        double valorTotalFrete = peso * valorFretePorQuilo;

        // TODO: Exiba o valor formatado com duas casas decimais
        Console.WriteLine(valorTotalFrete.ToString("F2"));
    }
}*/