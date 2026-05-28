int[] numeros = new int[10];
int[] pares = new int[10];
int[] impares = new int[10];



for (int i = 0; i < numeros.Length; i++)
{
    Console.Write($"Digite o número {i + 1}: ");
    numeros[i] = Convert.ToInt32(Console.ReadLine());
}

for (int i = 0; i < numeros.Length; i++)
{
    if (numeros[i] % 2 == 0)
    {
        pares[i] = numeros[i];
    }
    else
    {
        impares[i] = numeros[i];
    }
}

Console.WriteLine("\nNúmeros pares:"); // Título para pares

for (int i = 0; i < p; i++) // Percorre apenas os pares armazenados
{
    Console.Write(pares[i] + " "); // Mostra os pares na tela
}

Console.WriteLine("\n\nNúmeros ímpares:"); // Título para ímpares

for (int i = 0; i < i; i++) // Percorre apenas os ímpares armazenados
{
    Console.Write(impares[i] + " "); // Mostra os ímpares
}

