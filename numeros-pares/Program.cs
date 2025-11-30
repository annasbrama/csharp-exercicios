// Elabore um programa que receba 10 números digitados pelo usuário e armazene em um vetor. Após a digitação exiba apenas os números pares.
int[] n = new int[10];

Console.WriteLine("Digite 10 números: ");

for (int i = 0; i < 10; i++)
{
    Console.Write($"Número {i + 1}: ");
    n[i] = Convert.ToInt32(Console.ReadLine()!);
}

Console.WriteLine("Pares digitados: ");

for (int i = 0; i < 10; i++)
{
    if (n[i] % 2 == 0)
    {
        Console.WriteLine(n[i]);
    }
}