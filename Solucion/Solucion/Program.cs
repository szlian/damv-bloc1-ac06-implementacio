using System;
using static System.Runtime.InteropServices.JavaScript.JSType;

class Program
{

    static void Main()

    {
        const float EXCHANGE_RATE = 1.12f;
        const string MSG_INPUT = "Enter amount in euros:";
        const string MSG_RESULT = "Amount in dollars:";


        float euros, dollars;

        Console.WriteLine(MSG_INPUT);
        euros = Convert.ToSingle(Console.ReadLine());

        dollars = euros * EXCHANGE_RATE;
         
        Console.WriteLine(MSG_RESULT + " " + dollars);



    }
}

