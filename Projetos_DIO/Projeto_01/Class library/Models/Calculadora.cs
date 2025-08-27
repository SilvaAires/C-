using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Class_library.Models.Calculadora{
    public class Calculadora
    {
        public Double Somar(double num1, double num2)
        {
            Console.WriteLine($"A soma de {num1} + {num2} é igual a {num1 + num2}");
            return num1 + num2;
        }
        public Double Subtrair(double num1, double num2)
        {
            Console.WriteLine($"A subtração de {num1} - {num2} é igual a {num1 - num2}");
            return num1 - num2;
        }
        public Double Multiplicar(double num1, double num2)
        {
            Console.WriteLine($"A multiplicação de {num1} * {num2} é igual a {num1 * num2}");
            return num1 * num2;
        }
        public Double Dividir(double num1, double num2)
        {
            if (num2 == 0)
            {
                Console.WriteLine("Divisão por zero não é permitida.");
            }
            else
            {
                Console.WriteLine($"A divisão de {num1} / {num2} é igual a {num1 / num2}");
            }
            return num1 / num2;
        }
        public Double Potencia(double baseNum, double expoente)
        {
            Console.WriteLine($"A potência de {baseNum} elevado a {expoente} é igual a {Math.Pow(baseNum, expoente)}");
            return Math.Pow(baseNum, expoente);
        }
        public Double RaizQuadrada(double num)
        {
            if (num < 0)
            {
                Console.WriteLine("Raiz quadrada de número negativo não é permitida.");
                return double.NaN; // Retorna NaN (Not a Number) para indicar erro 
            }
            else
            {
                Console.WriteLine($"A raiz quadrada de {num} é igual a {Math.Sqrt(num)}");
                return Math.Sqrt(num);
            }
        }
        public Double Media(double[] numeros)
        {
            if (numeros.Length == 0)
            {
                Console.WriteLine("Não é possível calcular a média de uma lista vazia.");
                return double.NaN; // Retorna NaN (Not a Number) para indicar erro
            }
            double soma = 0;
            foreach (var numero in numeros)
            {
                soma += numero;
            }
            double media = soma / numeros.Length;
            Console.WriteLine($"A média dos números é igual a {media}");
            return media;
        }
        public void Fatorial(int num)
        {
            if (num < 0)
            {
                Console.WriteLine("Fatorial de número negativo não é permitido.");
                return;
            }
            int resultado = 1;
            for (int i = 1; i <= num; i++)
            {
                resultado *= i;
            }
            Console.WriteLine($"O fatorial de {num} é igual a {resultado}");
        }
        public void Tabuada(int num)
        {
            Console.WriteLine($"Tabuada do {num}:");
            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine($"{num} x {i} = {num * i}");
            }
        }
        public void ParOuImpar(int num)
        {
            if (num % 2 == 0)
            {
                Console.WriteLine($"{num} é um número par.");
            }
            else
            {
                Console.WriteLine($"{num} é um número ímpar.");
            }
        }

        public void Primo(int num)
        {
            if (num < 2)
            {
                Console.WriteLine($"{num} não é um número primo.");
                return;
            }
            for (int i = 2; i <= Math.Sqrt(num); i++)
            {
                if (num % i == 0)
                {
                    Console.WriteLine($"{num} não é um número primo.");
                    return;
                }
            }
            Console.WriteLine($"{num} é um número primo.");
        }
        public void Fibonacci(int n)
        {
            if (n < 0)
            {
                Console.WriteLine("Número negativo não é permitido.");
                return;
            }
            int a = 0, b = 1, c;
            Console.WriteLine("Sequência de Fibonacci:");
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine(a);
                c = a + b;
                a = b;
                b = c;
            }
        }
        public void InverterString(string str)
        {
            char[] charArray = str.ToCharArray();
            Array.Reverse(charArray);
            string invertedString = new string(charArray);
            Console.WriteLine($"A string invertida é: {invertedString}");
        }
        public Double CalcularPorcentagem(double valor, double porcentagem){
            double resultado = (valor * porcentagem) / 100;
            Console.WriteLine($"A porcentagem de {porcentagem}% de {valor} é igual a {resultado}");
            return resultado;
        }
    }
}