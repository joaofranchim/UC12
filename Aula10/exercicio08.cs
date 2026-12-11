double peso, altura, imc;

Console.Write("Peso (kg): ");
peso = double.Parse(Console.ReadLine());
Console.Write("Altura (m): ");
altura = double.Parse(Console.ReadLine());
imc = peso / (altura * altura);

if (imc >= 30)
{
    Console.WriteLine($"Seu IMC é: {imc:F1} - Obesidade");
}
else if (imc >= 25 && imc <= 29.9)
{
    Console.WriteLine($"Seu IMC é: {imc:F1} - Sobrepeso");
}
else if (imc >= 18.5 && imc <= 24.9)
{
    Console.WriteLine($"Seu IMC é: {imc:F1} - Peso normal");
}
else
{
    Console.WriteLine($"Seu IMC é: {imc:F1} - Abaixo do peso");
} 
