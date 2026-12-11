double meta, mensal, meses, vmes; 

Console.Write("Meta: ");
meta = double.Parse(Console.ReadLine());

Console.Write("Depósito Mensal: ");
mensal = double.Parse(Console.ReadLine());
meses = 0;
vmes = 0;

while (meta > 0)
{
    meta -= mensal;
    meses++;
    vmes = mensal * meses;
}
Console.WriteLine($"Mês {meses}: R${vmes:F2} acumulado.");
Console.WriteLine($"Meta em {meses} meses, com R${mensal:F2} de depósito mensal.");
