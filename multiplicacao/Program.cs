// Elabore um programa que armazene vinte valores na memória. Após a digitação, entrar com uma constante multiplicativa que deverá multiplicar cada um dos valores do vetor e armazenar o resultado em outro vetor, porém em posições equivalente. Exibir os valores na tela.
int[] n = new int[20];
int[] r = new int[20];

Console.WriteLine("Digite 2 números: ");

for (int i = 0; i < 20; i++)
{
    Console.WriteLine($"Numero {i + 1}");
    n[i] = Convert.ToInt32(Console.ReadLine()!);
}

Console.WriteLine("Fale a constante que multiplique: ");
int c = Convert.ToInt32(Console.ReadLine()!);

Console.WriteLine("Multiplicação: ");

for (int i = 0; i < n.Length; i++)
{
    r[i] = n[i] * c;
    Console.WriteLine($"Resultado: {i}: {n[i]} x {c} = {r[i]}");
}
