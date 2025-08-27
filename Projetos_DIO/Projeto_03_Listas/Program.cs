using System;
using System.Collections;
public class Program
{
    public static void Main(string[] args)
    {
        List<String> names = new List<string> { "Alice", "Bob", "Charlie" };
        foreach (var name in names)
        {
            Console.WriteLine(name);
        }
        
        names.Add("David");
        names.Add("Eve");
        Console.WriteLine("After adding new names:");   
        foreach (var name in names)
        {
            Console.WriteLine(name);
        }


        /*/Console.WriteLine("Hello, World!");
        // Additional code can be added here
        int[] numbers = { 1, 2, 3, 4, 5 };
        foreach (var number in numbers)
        {
            Console.WriteLine(number);
        }
        int[] arry = new int[5];
        for (int i = 0; i < arry.Length; i++)
        {
            arry[i] = i * 10;
        }
        foreach (var item in arry)
        {
            Console.WriteLine(item);
        }
        int[] arry1 = new int[5] { 1, 2, 3, 4, 5 };
        foreach (var item in arry1)
        {
            Console.WriteLine(item);
        }
        string[] names = new string[3] { "Alice", "Bob", "Charlie" };
        foreach (var name in names)
        {
            Console.WriteLine(name);
        }
        int[][] matriz = new int[3][];
        for (int i = 0; i < matriz.Length; i++)
        {
            matriz[i] = new int[3];
            for (int j = 0; j < matriz[i].Length; j++)
            {
                matriz[i][j] = i + j;
            }
        }
        foreach (var row in matriz)
        {
            foreach (var item in row)
            {
                Console.Write(item + " ");
            }
            Console.WriteLine();
        }
        Console.Write("\n");
        int[][] jaggedArray = new int[2][]; // Jagged array with 2 rows
        jaggedArray[0] = new int[] { 1, 2, 3 }; // First row with 3 columns
        jaggedArray[1] = new int[] { 4, 5 }; // Second row with 2 columns
        foreach (var row in jaggedArray)
        {
            foreach (var item in row)
            {
                Console.Write(item + " ");
            }
            Console.WriteLine();
        }
        Console.Write("\n");
        int[,] multiDimensionalArray = new int[3, 3] { { 1, 2, 3 }, { 4, 5, 6 }, { 4, 5, 6 } };
        for (int i = 0; i < multiDimensionalArray.GetLength(0); i++)
        {
            for (int j = 0; j < multiDimensionalArray.GetLength(1); j++)
            {
                Console.Write(multiDimensionalArray[i, j] + " ");
            }
            Console.WriteLine();
        }*/

    }
}
