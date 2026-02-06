// See https://aka.ms/new-console-template for more information
using System;

class Program
{
    static void Main()
    {
        Console.Write("Inserisci una parola: ");
        string parola = Console.ReadLine().ToLower();

        bool a = false, e = false, i = false, o = false, u = false;

        for (int k = 0; k < parola.Length; k++)
        {
            char c = parola[k];

            if (c == 'a') a = true;
            else if (c == 'e') e = true;
            else if (c == 'i') i = true;
            else if (c == 'o') o = true;
            else if (c == 'u') u = true;
        }

        int contaVocali = 0;
        if (a) { contaVocali++; }
        if (e) { contaVocali++; }
        if (i) { contaVocali++; }
        if (o) { contaVocali++; }
        if (u) { contaVocali++; }

        if (contaVocali >= 4)
            Console.WriteLine("Parola magica");
        else
            Console.WriteLine("Parola NON magica");
    }
}
