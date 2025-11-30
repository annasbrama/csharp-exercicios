//Faça um programa que receba números inteiros e some os valores até que o usuário digite zero. Exiba a soma dos valores.

int num, soma = 0;

Console.WriteLine("=== Soma de valores ===");

do
{
    Console.WriteLine("Digite um número: ");
    num = int.Parse(Console.ReadLine()!);

    if (num >= 1)
    {
        soma += num;
    }

} while (num > 0);

Console.WriteLine($"{soma}");