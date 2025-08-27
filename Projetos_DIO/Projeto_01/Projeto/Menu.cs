using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Class_library.Models.Pessoa;
using Class_library.Models.Calculadora;

namespace Projeto
{
    public class Menu
    {
        static void Main(string[] args)
        {
            string op= "";

            while(op != "0")
            {
                Console.WriteLine("Menu de Opções:");
                Console.WriteLine("1 - Somar");
                Console.WriteLine("2 - Subtrair");
                Console.WriteLine("3 - Multiplicar");
                Console.WriteLine("4 - Dividir");
                Console.WriteLine("5 - Potência");
                Console.WriteLine("6 - Raiz Quadrada");
                Console.WriteLine("7 - Média");
                Console.WriteLine("0 - Sair");
                Console.Write("Escolha uma opção: ");
                
                op = Console.ReadLine() ?? "";

                switch(op)
                {
                    case "1":
                        Console.WriteLine("Você escolheu Somar.");
                        Console.WriteLine("Digite o primeiro número:");
                        double num1 = Convert.ToDouble(Console.ReadLine());
                        Console.WriteLine("Digite o segundo número:");
                        double num2 = Convert.ToDouble(Console.ReadLine());
                        Calculadora calc = new Calculadora();
                        double res = calc.Somar(num1, num2);
                        Console.WriteLine("Resultado da soma: " + (num1 + num2));
                        Console.WriteLine($"Resultado da soma: {res}");
                        break;
                    case "2":
                        Console.WriteLine("Você escolheu Subtrair.");
                        break;
                    case "3":
                        Console.WriteLine("Você escolheu Multiplicar.");
                        break;
                    case "4":
                        Console.WriteLine("Você escolheu Dividir.");
                        break;
                    case "5":
                        Console.WriteLine("Você escolheu Potência.");
                        break;
                    case "6":
                        Console.WriteLine("Você escolheu Raiz Quadrada.");
                        break;
                    case "7":
                        Console.WriteLine("Você escolheu Média.");
                        break;
                    case "0":
                        Console.WriteLine("Saindo do menu...");
                        break;
                    default:
                        Console.WriteLine("Opção inválida. Tente novamente.");
                        break;
                }
            }
        }
    }
}