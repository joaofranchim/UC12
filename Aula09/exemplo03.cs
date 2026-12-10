double a, b; // Declaração de variáveis do tipo double para armazenar os números digitados pelo usuário
string op; // Declaração de variável do tipo string para armazenar a operação digitada pelo usuário

Console.WriteLine("Primeiro número: "); // Solicita ao usuário o primeiro número
a = double.Parse(Console.ReadLine()); // Lê o primeiro número digitado pelo usuário e converte para double
Console.Write("Operação (+ - * /): "); // Solicita ao usuário a operação desejada
op = Console.ReadLine(); // Lê a operação digitada pelo usuário
Console.WriteLine("Segundo número: "); // Solicita ao usuário o segundo número
b = double.Parse(Console.ReadLine()); // Lê o segundo número digitado pelo usuário e converte para double

switch (op) // Inicia uma estrutura de decisão baseada na operação digitada pelo usuário
{
    case "+": // Caso a operação seja adição
        Console.WriteLine($"Resultado: {a + b}"); // Realiza a soma e exibe o resultado
        break; // Encerra o caso da adição
    case "-": // Caso a operação seja subtração
        Console.WriteLine($"Resultado: {a - b}"); // Realiza a subtração e exibe o resultado
        break; // Encerra o caso da subtração
    case "*": // Caso a operação seja multiplicação
        Console.WriteLine($"Resultado: {a * b}"); // Caso a operação seja multiplicação, realiza a multiplicação e exibe o resultado
        break; // Encerra o caso da multiplicação
    case "/": // Caso a operação seja divisão
        if (b == 0) // Verifica se o divisor é zero
        {
            Console.WriteLine("Não existe divisão por zero."); // Exibe uma mensagem de erro caso o divisor seja zero
        }
        else // Caso o divisor não seja zero
        {
            Console.WriteLine($"Resultado: {a / b}"); // Caso a operação seja divisão, realiza a divisão e exibe o resultado
        }
        break; // Encerra o caso da divisão
    default: // Caso a operação digitada não seja válida
        Console.WriteLine("Operação inválida."); // Exibe uma mensagem de erro caso a operação digitada não seja válida
        break; // Encerra o caso padrão
} 