double[] valores = new double[5];
double soma = 0;

Console.WriteLine("Digite 5 valores:");
for (int i = 0; i < valores.Length; i++)
{
    Console.Write($"Valor {i + 1}: ");
    valores[i] = Convert.ToDouble(Console.ReadLine());
    soma += valores[i];
}

double media = soma / 5;

Console.WriteLine($"A média dos valores é: {media}");
