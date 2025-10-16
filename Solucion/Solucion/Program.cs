using System;

class Program
{

    static void Main()

    {
        const string MSG_INPUT = "Entter temperature in celsius";
        const string MSG_RESULT = "kELVIN TEMPERATURE";

        float celcius, kelvin;

        Console.WriteLine(MSG_INPUT);
        celcius = Convert.ToSingle(Console.ReadLine());
        kelvin = celcius + 273.15f;
        Console.WriteLine(MSG_RESULT + " " + kelvin);



    }
}

