// Elabore um programa que exiba a tabuada dos valores de um a vinte, no intervalo de uma a dez.

int num, i = 0;

Console.WriteLine("Tabuada em outra forma: ");
Console.WriteLine("Digite um número: ");

num = int.Parse(Console.ReadLine()!);


if (num >= 1 && num <= 20)
{
    while (i <= 9)
    {
        i++;

        Console.WriteLine($"{num} x {i} = {num * i}");
    }

} else
{
    Console.WriteLine("Número Inválido! Digite um número entre 1 a 20.");

}