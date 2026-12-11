int N, soma;
soma = 0;

Console.Write("N: ");
N = int.Parse(Console.ReadLine());

for (int i = 1; i <= N; i++)
{
    soma += i;
}
Console.WriteLine($"Soma de 1 até {N}: {soma}");