using System;

class Program
{

    static void Main()

    {
        const string MSG_INPUT_WIDTH = "Enter the width of the rectangle:";
        const string MSG_INPUT_HEIGHT = "Enter the height of the rectangle:";
        const string MSG_RESULT = "The area of the rectangle is:";

        float width, height, area;

        Console.WriteLine(MSG_INPUT_WIDTH);
        width = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine(MSG_INPUT_HEIGHT);
        height = Convert.ToInt32(Console.ReadLine());
        area = width * height;
        Console.WriteLine(MSG_RESULT + " " + area);



    }
}

