//1. Elabore um programa que exiba a tabuada dos valores de um a vinte, no intervalo de uma a dez.

Console.WriteLine("==== Tabuada: 1 a 20 ====");
Console.WriteLine("Digite um número entre 1 a 20: ");
int num = int.Parse(Console.ReadLine()!);

if (num >= 1 && num <= 20)
{
    for (int i = 1; i <= 10; i++)
    {
        int tabuada = num * i;
        Console.WriteLine($"{num} x {i} = {tabuada}");
    }
}
else
{
    Console.WriteLine("Número Inválido! Digite um número entre 1 a 20.");
}