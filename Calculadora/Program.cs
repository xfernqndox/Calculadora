// See https://aka.ms/new-console-template for more information
Console.Write("Ingrese el numero:");
int numerito = int.Parse(Console.ReadLine());

for (int i = 1; i <=10; i++)
{
    System.Console.WriteLine(numerito + "x" + i + "="+ (numerito *i));
}
