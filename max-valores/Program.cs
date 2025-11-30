//Elabore um programa que armazene no /máximo/ de 20 valores em um vetor. A quantidade de valores a serem armazenador será escolhida pelo usuário. Enviar mensagem de erro, caso a quantidade de valores escolhida esteja fora da faixa possível e solicitar a quantidade novamente. Após a digitação dos valores, criar uma rotina de consulta, onde o usuário digita um número e o programa exibe em qual posição do vetor este número está localizado. Se o número não for encontrado, enviar mensagem "valor não encontrado!". Perguntar ao usuário se deseja ou não fazer uma nova consulta, consistir a reposta e encerrar o programa em caso negativo.

const int max = 20;
int[] n = new int[max];
int qtd;

do
{
    Console.WriteLine($"Digite a quantidade de valores de 1 a {max}: ");
    qtd = Convert.ToInt32(Console.ReadLine()!);

    if (qtd < 1 || qtd > max)
    {
        Console.WriteLine($"Erro: Quantidade errada atingida. Insira quantidade entre 1 a {max}");
    }
} while (qtd < 1 || qtd > max);

Console.WriteLine($"Digite {qtd} de números: ");
for (int i = 0; i < qtd; i++)
{
    Console.WriteLine($"Posição: {i}");
    n[i] = Convert.ToInt32(Console.ReadLine()!);
}

bool novaConsulta;
do
{
    Console.WriteLine("Digite um número para consulta: ");
    int novoN = Convert.ToInt32(Console.ReadLine()!);

    bool encontrado = false;
    Console.WriteLine("Posições encontradas: ");

    for (int i = 0; i < qtd; i++)
    {
        if (n[i] == novoN)
        {
            Console.WriteLine($"Posição {i}");
            encontrado = true;
        }
    }

    if (!encontrado)
    {
        Console.WriteLine("Valor não encontrado.");
    }

    char resposta;
    do
    {
        Console.WriteLine("Deseja fazer uma nova consulta? (S/N)");
        resposta = Console.ReadKey().KeyChar;
        resposta = char.ToUpper(resposta);
        Console.WriteLine();

        if (resposta != 'S' && resposta != 'N')
        {
            Console.WriteLine("Erro: Digite 'S' para sim ou 'N' para Não!");
        }
    } while (resposta != 'S' && resposta != 'N');

    novaConsulta = (resposta == 'S');

} while (novaConsulta);

Console.WriteLine("Programa encerrado!");