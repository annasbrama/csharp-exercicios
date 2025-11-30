//Exibir o seguinte seletor de opções e em função de uma escolha, solicitar os dados necessários para o cálculo da respectiva área. Enviar mensagem de erro se o usuário escolher uma opção inexistente. Encerrar o programa somente quando selecionada a opção de finalização.
// 1 -Triângulo, 2-Quadrado, 3-Retângulo, 4-Círculo, 5-Fim de processo


Console.WriteLine("Digite 1 para Triângulo, 2 para Quadrado, 3 para Retângulo, 4 para Círculo e 5 para o fim do programa: ");
int resposta = Convert.ToInt32(Console.ReadLine()!);

if (resposta >= 1 || resposta <= 5)
{
    switch (resposta)
    {
        case 1:
            {
                Console.WriteLine("Agora digite a base do triângulo para o cálculo: ");
                double b = Convert.ToDouble(Console.ReadLine()!);
                Console.WriteLine("Agora digite a altura do triângulo para o cálculo: ");
                double a = Convert.ToDouble(Console.ReadLine()!);
                double valor = (b * a) / 2;
                Console.WriteLine($"A área total do triângulo é de {valor}");
            }
            break;
        case 2:
            {
                Console.WriteLine("Agora digite a lado do quadrado para o cálculo: ");
                double lado = Convert.ToDouble(Console.ReadLine()!);
                double valor = lado * lado;
                Console.WriteLine($"A área total do quadrado é {valor}");
            }
            break;
        case 3:
            {
                Console.WriteLine("Agora digite a base do retângulo para o cálculo: ");
                double b = Convert.ToDouble(Console.ReadLine()!);
                Console.WriteLine("Agora digite a altura do retângulo para o cálculo: ");
                double a = Convert.ToDouble(Console.ReadLine()!);
                double valor = b * a;
                Console.WriteLine($"A área total do retângulo é {valor}");
            }
            break;
        case 4:
            {
                Console.WriteLine("Agora digite o raio do círculo para o cálculo: ");
                double r = Convert.ToDouble(Console.ReadLine()!);
                double area = Math.PI * r * r;
                Console.WriteLine($"A área do círculo é {area:F2}");
            }
            break;
        case 5:
            Console.WriteLine("Fim");
            break;
    }

}
else
{
    Console.WriteLine("Digite um número certo! (1 a 5)");
}