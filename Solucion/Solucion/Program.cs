using System;

class Program
{

    static void Main()

    {
        const string MSG_INPUT = "Entter numero entero";
        const string MSG_INPUT2 = "Entter segundo numero entero";

        const string MSG_RESULT = "la suma es";

        int num1, num2, sum;

        Console.WriteLine(MSG_INPUT);
        num1 = Convert.ToInt32(Console.ReadLine());
        num2 = Convert.ToInt32(Console.ReadLine());
        sum = num1 + num2;
        Console.WriteLine(MSG_RESULT + " " + sum);



    }
}

