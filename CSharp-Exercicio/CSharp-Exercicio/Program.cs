using System;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace Course;
    class Program{
    static void Main(string[] args)
    {

        Console.WriteLine("Entre com seu nome: ");
        string nome = Console.ReadLine();

        Console.WriteLine("Quantos quartos tem na sua casa? ");
        int quartos = int.Parse(Console.ReadLine());

        Console.WriteLine("Entre com o preço de um produto);");
        double preco = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

        Console.WriteLine("Entre com seu último nome, idade e altura (mesma linha): ");
        string[]vet = Console.ReadLine().Split(' ');
        string sobrenome = vet[0];
        int idade = int.Parse(vet[1]);
        double altura = double.Parse(vet[2], CultureInfo.InvariantCulture);

        Console.WriteLine("Nome: " + nome); 
        Console.WriteLine("Quartos: " + quartos);
        Console.WriteLine("Preço: " + preco.ToString(CultureInfo.InvariantCulture));
        Console.WriteLine("Sobrenome: " + sobrenome);
        Console.WriteLine("Idade: " + idade);
        Console.WriteLine("Altura: " + altura.ToString(CultureInfo.InvariantCulture));

    }
    }