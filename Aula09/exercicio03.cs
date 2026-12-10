string nome; 
int ano, idade;

Console.Write("Seu nome: ");
nome = Console.ReadLine();
Console.Write("Ano de nascimento: ");
ano = int.Parse(Console.ReadLine());

idade = 2026 - ano; 
Console.WriteLine($"Olá, {nome}! Você faz {idade} anos em 2026.");

