using System;

/*namespace Projeto_01.obj
{
    class Program
    {
        static void Main(string[] args)
        {
            // Example variables for Fibonacci sequence
            int n = 10;
            int a = 0;
            int b = 1;

            for (int i = 0; i < n; i++)
            {
                int proximo = a + b;
                Console.Write(proximo + " ");
                a = b;
                b = proximo;
            }
            Console.WriteLine();
            while (a < 100)
            {
                Console.Write(a + " | ");
                int proximo = a + b;
                a = b;
                b = proximo;
            }
            foreach (char letra in "Hello World")
            {
                Console.Write(letra + " | ");
            }

            switch (n)
            {
                case 1:
                    Console.WriteLine("Número é 1");
                    break;
                case 2:
                    Console.WriteLine("Número é 2");
                    break;
                default:
                    Console.WriteLine("Número não é nem 1 nem 2");
                    break;
            }
            int numero = 0;
            do
            {
                Console.WriteLine("Digite um número:");
                string? input = Console.ReadLine();
                if (input != null && int.TryParse(input, out numero))
                {
                    Console.WriteLine($"Você digitou o número: {numero}");
                }
                else
                {
                    Console.WriteLine("Entrada inválida. Por favor, digite um número.");
                }
            } while (numero != 0);

        }
    }
}

// See https://aka.ms/new-console-template for more information
/*using Projeto_01.Models;

Console.WriteLine("Hello, World!");

Pessoa pessoa = new Pessoa();
pessoa.Nome = "Thiago";
pessoa.Idade = 30;
pessoa.Apresentar();

string bertar = "fads";

Console.WriteLine(bertar);

double valor = 10.5;
int inteiro = 5;

Console.WriteLine(valor + inteiro);

DateTime data = DateTime.Now;
Console.WriteLine(data);
int hojemanha = 3;
double dinheiro = 10.3;
int converte = Convert.ToInt32(dinheiro);
Console.WriteLine(converte);
string ab = hojemanha.ToString();
ab = ab + " dias";
Console.WriteLine(ab);
string binario = "0 1 0 1 0 0 1 1";
binario.Split(' ');
Console.WriteLine(binario);
Console.WriteLine("Digite seu nome:");
string nome = Console.ReadLine()!;
Console.WriteLine($"Olá {nome}, seja bem vindo!");

if(nome == "Thiago" || nome.Length > 5 && hojemanha > 2){
    Console.WriteLine("Você é o Thiago!");
}else{
    Console.WriteLine("Você não é o Thiago!");
}*/