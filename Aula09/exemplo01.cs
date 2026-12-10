using System.Numerics; // Biblioteca para usar números complexos
  
double a, b, c, delta; // Variáveis para armazenar os valores de a, b, c e delta
Complex raizDelta, x1, x2; // Variáveis para armazenar a raiz de delta e as raízes da equação 

Console.WriteLine("Digite as constantes a, b e c, " + // Solicita ao usuário que digite os valores de a, b e c
    "separadas pela tecla ENTER: ");
a = double.Parse(Console.ReadLine()); // Lê o valor de a digitado pelo usuário e converte para double

if (a == 0) // Verifica se o valor de a é igual a 0
{
    Console.WriteLine("Uma equacao quadratica " +  // Exibe uma mensagem de erro caso a seja igual a 0
        "necessita que o valor de a " +
        "seja diferente de 0");
    return; // Encerra a execução do programa caso a seja igual a 0
}

b = double.Parse(Console.ReadLine()); // Lê o valor de b digitado pelo usuário e converte para double
c = double.Parse(Console.ReadLine()); // Lê o valor de c digitado pelo usuário e converte para double
 
delta = (b * b) - 4 * a * c; // Calcula o valor de delta usando a fórmula do discriminante
 

raizDelta = Complex.Sqrt(delta); // Calcula a raiz quadrada de delta usando a função Complex.Sqrt
x1 = (-b + raizDelta) / (2 * a); // Calcula a primeira raiz da equação usando a fórmula de Bhaskara
x2 = (-b - raizDelta) / (2 * a); // Calcula a segunda raiz da equação usando a fórmula de Bhaskara
 
if (delta >= 0) // Verifica se delta é maior ou igual a 0, indicando que as raízes são reais
{
    Console.WriteLine($"As raizes para {a}, {b} e {c} " + // Exibe as raízes reais da equação
        $"sao {x1.Real} e {x2.Real}."); 
}
else // Caso delta seja menor que 0, indicando que as raízes são complexas
{
    Console.WriteLine("Voce tem duas raizes complexas"); // Exibe uma mensagem indicando que as raízes são complexas
 
    Console.WriteLine($"As raizes para {a}, {b} e {c} sao:"); // Exibe as raízes complexas da equação
    Console.WriteLine($"x1 = {x1.Real} + {x1.Imaginary}i"); // Exibe a primeira raiz complexa no formato "a + bi"
    Console.WriteLine($"x2 = {x2.Real} - {-x2.Imaginary}i"); // Exibe a segunda raiz complexa no formato "a - bi"
}