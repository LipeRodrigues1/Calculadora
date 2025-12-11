using System.Globalization;
using Calculadora;



Console.WriteLine("Digite a Operação desejada: ");
string op = Console.ReadLine();

List<double> n = [];
while (true)
{
    Console.Write("Digite um número (ou Enter para parar): ");
    string entrada = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(entrada))
        break;

    n.Add(double.Parse(entrada, CultureInfo.InvariantCulture));
}

Calculator calc = new(n, op);

Console.WriteLine($"Resultado: {calc.Calc(op)}");

