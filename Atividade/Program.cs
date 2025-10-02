using Atividade;
using System;

class Program
{
    static void Main()
    {
        string[] frutas = { "banana", "abacaxi", "laranja", "uva", "manga" };

        Console.WriteLine("Original:");
        foreach (var fruta in frutas)
            Console.Write($"[{fruta}]");
        Console.WriteLine();

        
        BubbleSortOrder.Sort(frutas, ascending: true);
        Console.WriteLine("\nOrdenado crescente:");
        foreach (var fruta in frutas)
            Console.Write($"[{fruta}]");
        Console.WriteLine();

        
        BubbleSortOrder.Sort(frutas, ascending: false);
        Console.WriteLine("\nOrdenado decrescente:");
        foreach (var fruta in frutas)
            Console.Write($"[{fruta}]");
        Console.WriteLine();
    }
}
