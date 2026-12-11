double conta, total, valor;
int pessoas;

Console.Write("Digite o valor da conta: ");
conta = double.Parse(Console.ReadLine());
Console.Write("Digite o número de pessoas: ");
pessoas = int.Parse(Console.ReadLine());

total = conta + (conta * 0.10);  
valor = total / pessoas;

Console.WriteLine($"Total com 10%: {total}");
Console.WriteLine($"Cada pessoa paga: {valor}");
