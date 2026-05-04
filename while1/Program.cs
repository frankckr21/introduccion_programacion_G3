//leer un numero y todos sus antecesores elevados al cubo
using System.Diagnostics.CodeAnalysis;

int numero;

while (true)
{
    Console.Write("ingrese un numero entero: ");
    if(int.TryParse(Console.ReadLine(), out numero))
    {
        break;
    }
    else
    {
        Console.ForegroundColor=ConsoleColor.Red;
        Console.WriteLine("entrada no valida. por favor, ingresa un numero valido.");
        Console.ResetColor();
    }
}

Console.WriteLine("los antecesores elevados al cubo son : ");
int contador=1;
while (contador<numero)
{
    double cubo =Math.Pow(contador, 3);
    Console.WriteLine($"{contador} elevado al cubo: {cubo}");
    contador++; 
}
