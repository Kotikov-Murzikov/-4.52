
Console.Write("Введите двузначное число: ");
double a = Convert.ToDouble(Console.ReadLine());
//Console.Write("Введите цифру n: ");
//double b = Convert.ToDouble(Console.ReadLine());

double i;
i = a / 100;
double r;
r = a / 10;
double o;
o = r % 10;
double w;
w = a % 10;

if (i == 6 || r == 6 || w == 6)
{
    Console.WriteLine($"Одно из цифр равно 6.");
}
else
{
    Console.WriteLine($"Ничто.");
}