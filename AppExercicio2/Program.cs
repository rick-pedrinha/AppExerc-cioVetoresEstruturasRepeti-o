Double[]salarios = new Double[5];

Console.WriteLine("Digite os salários dos 5 funcionários:" );
for (int i = 0; i < 5; i++)
{
    Console.Write($"Digite o salário {i + 1}");
    salarios[i] = double.Parse(Console.ReadLine());
    if (salarios[i] < 1000)
    {
        salarios[i] = salarios[i] * 1.10;
    }
}

Console.WriteLine("Salários atualizados:");
for (int i = 0; i < 5; i++)
{
    Console.WriteLine($"Salário {i + 1}: {salarios[i]:C}");
}
