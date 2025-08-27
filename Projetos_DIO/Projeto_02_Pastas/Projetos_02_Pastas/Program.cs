// See https://aka.ms/new-console-template for more information
using System;
using Classes.Models;

public class Program
{
    public static void Main(string[] args)
    {
        Calculadora calculadora = new Calculadora();
        double res = calculadora.Somar(5, 3);
        double res1 = calculadora.Subtrair(10, 4);

        Console.WriteLine($"Resultado da soma: {res}");
        Console.WriteLine($"Resultado da subtração: {res1}");   

        Console.WriteLine("Hello, World! ali ribi");
    }
}

