namespace Calculadora;

public class Calculator(List<double> number, string signal)
{
    public List<double> Number { get; set; } = number;
    public string Signal { get; set; } = signal;

    public double Calc(string signal)
    {
       double result = 0;
        if(signal == "+")
        {
            result = Number.Sum();
    
        }
        else if (signal == "-")
        {
            result = Number[0];
            for (int i = 1; i < Number.Count; i++)
            {
                result -= Number[i];
            }
        }
        else if (signal == "/")
        {
            result = Number[0];
            for (int i = 1; i < Number.Count; i++)
            {
                result /= Number[i];
            }
        }
        else if(signal == "*")
        {
            result = 1;
            foreach (double n in Number)
            {
                result *= n;
            }
        }
        
        return result;
    }
}
