//2. Elabore um programa que receba via teclado 'N" valores quaisquer. O valor "N" (que representa a quantidade de números) será digitado, deverá ser positivo. Caso a quantidade não satisfaça a restrição, enviar a mensagem de erro e solicitar o valor novamente. Após a digitação dos "N" valores, exibir:
//   - O maior valor;
//   - O menor valor;
//   - A soma dos valores;
//   - A média aritmética dos valores;
//   - A porcentagem de valores que são positivos;
//   - A porcentagem de valores negativos;

int qtd = 0, qtdPositivos = 0, qtdNegativos = 0;
double num, soma = 0, media, maior = 0, menor = 0, porcentagemPositiva, porcentagemNegativa;
string resposta;

Console.WriteLine("==== Quantidade de Valores =====");

do
{
    Console.WriteLine("Digite um número: ");
    num = int.Parse(Console.ReadLine()!);

    if (num == 0)
    {
        Console.WriteLine("Número inválido! Insira número negativo ou positivo.");
    }
    else
    {
        if (qtd == 0)
        {
            maior = num;
            menor = num;
        }

        soma += num;
        qtd++;

        if (qtd > 1)
        {
            if (num > maior)
            {
                maior = num;
            }
            if (num < menor)
            {
                menor = num;
            }
        }

        if (num > 0)
        {
            qtdPositivos++;
        }
        else
        {
            qtdNegativos++;
        }
    }

    Console.Write("Deseja continuar? (s/n): ");
    resposta = Console.ReadLine()!.ToLower();

} while (resposta == "s" || resposta == "sim");


media = soma / qtd;
porcentagemPositiva = qtdPositivos * 100 / qtd;
porcentagemNegativa = qtdNegativos * 100 / qtd;

Console.WriteLine($"Total de números: {qtd}");
Console.WriteLine($"Soma: {soma}");
Console.WriteLine($"Média: {media:F2}");
Console.WriteLine($"Maior valor: {maior:F1}");
Console.WriteLine($"Menor valor: {menor:F1}");
Console.WriteLine($"Porcentagem positiva: {porcentagemPositiva:F1}%");
Console.WriteLine($"Porcentagem negativa: {porcentagemNegativa:F1}%");
