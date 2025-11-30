// Exercício desafio: 
// Elabore um programa que receba uma quantidade e exiba a quantidade de valores da série de Fibonacci. A série: 1, 1, 2, 3, 5, 8...

Console.WriteLine("==== Fibonacci ====");
Console.WriteLine("Quantos números de Fibonacci? ");
int qtd = int.Parse(Console.ReadLine()!);

int a = 1, b = 1;

for (int i = 0; i < qtd; i++)
{
    Console.WriteLine(a +" ");
    (a, b) = (b, a + b);
}