// Elabore um programa que calcule o fatorial de um valor que será digitado. Este valor não poderá ser negativo. Enviar mensagem de erro e solicitar o valor novamente, se necessário.
// N! = N x N-1 x N-2 x N-3 x ...... (N - (N-1))
// Ex: 5! = 5 x 4 x 3 x 2 x 1 = 120


Console.WriteLine("Cálculo fatorial");
Console.WriteLine("Digite um número: ");
int num = int.Parse(Console.ReadLine()!);

int resultado = 1;

for (int i = 1; i <= num; i++)
{
    resultado *= i;
}

Console.WriteLine($"O resultado fatorial de {num} é: {resultado}.");