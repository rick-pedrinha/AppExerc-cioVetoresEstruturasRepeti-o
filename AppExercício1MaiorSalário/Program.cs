Double[] salarios = new Double[10];
double maiorSalario = 0;
for (int i = 0; i < salarios.Length; i++)
{
    Console.WriteLine($"Digite o salário do funcionário {i + 1}:");
    salarios[i] = Convert.ToDouble(Console.ReadLine());
    if (salarios[i] > maiorSalario)
    {
        maiorSalario = salarios[i];
    }
}

Console.WriteLine($"O maior salário é: {maiorSalario}");
