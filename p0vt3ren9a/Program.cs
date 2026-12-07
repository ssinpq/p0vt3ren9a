using System.Text;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;

Console.WriteLine("-- Змінні та типи даних --");

short myShort = 78;
byte myByte = 12;
int a = 7;
long myLong = 345;
float myFloat = 23.6F;
double myDouble = 45.7;
decimal myDecimal = 34.8M;
char myChar = 'o';
string str = "Слава Україні!";
bool myBool = true;

Console.WriteLine("short: " + myShort);
Console.WriteLine("double: " + myDouble);
Console.WriteLine("string: " + str);

Console.WriteLine("\n-- Арифметика --");
int b = 2;
Console.WriteLine("a + b = " + (a + b));
Console.WriteLine("a / b = " + (a / b));   
Console.WriteLine("a % b = " + (a % b));  
a += b;                                     
Console.WriteLine("a після += : " + a);

Console.WriteLine("\n-- Умовні оператори --");
Console.WriteLine("Як вас звати?");
string name = Console.ReadLine();
Console.WriteLine("Вітаємо Вас " + name);

int len = name.Length;
if (len < 2)
{
    Console.WriteLine("Дуже коротке ім'я");
}
else if (len >= 2 && len < 20)
{
    Console.WriteLine("Нормальне ім'я");
}
else
{
    Console.WriteLine("Щось не стандартне :(");
}

Console.WriteLine("\n-- Логічні оператори --");
Console.WriteLine("Скільки вам років?");
int age = int.Parse(Console.ReadLine());
if (age < 6 || age > 18)
{
    Console.WriteLine("Ви дитина або дорослий");
}
else
{
    Console.WriteLine("Ви підліток");
}

Console.WriteLine("\n-- switch --");
switch (age)
{
    case 18:
        Console.WriteLine("Вітаємо з повноліттям!");
        break;
    default:
        Console.WriteLine("Вік: " + age);
        break;
}