using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Traffic_Lights
{
    internal class Program
    {
        static void DrawTopL() // Red On the left
        {
            int xpos = 5;
            int ypos = 2;

            Console.BackgroundColor = ConsoleColor.Red;
            for (int i = 0; i < 10; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    Console.SetCursorPosition(xpos + i, ypos + j);
                    Console.Write(" ");
                }
            }
            Console.BackgroundColor = ConsoleColor.Black;
        }
        static void DrawTopR() // Red on the right
        {
            int xpos = 27;
            int ypos = 2;
            Console.BackgroundColor = ConsoleColor.Red;
            for (int i = 0; i < 10; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    Console.SetCursorPosition(xpos + i, ypos + j);
                    Console.Write(" ");
                }
            }
            Console.BackgroundColor = ConsoleColor.Black;
        }
        static void DrawMidL() // Amber on the left
        {
            int xpos = 5;
            int ypos = 9;
            Console.BackgroundColor = ConsoleColor.DarkYellow;
            for (int i = 0; i < 10; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    Console.SetCursorPosition(xpos + i, ypos + j);
                    Console.Write(" ");
                }
            }
            Console.BackgroundColor = ConsoleColor.Black;
        }
        static void DrawMidR() // Amber on the right
        {
            int xpos = 27;
            int ypos = 9;
            Console.BackgroundColor = ConsoleColor.DarkYellow;
            for (int i = 0; i < 10; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    Console.SetCursorPosition(xpos + i, ypos + j);
                    Console.Write(" ");
                }
            }
            Console.BackgroundColor = ConsoleColor.Black;
        }
        static void DrawLowL() // Green on the left
        {
            int xpos = 5;
            int ypos = 16;
            Console.BackgroundColor = ConsoleColor.Green;
            for (int i = 0; i < 10; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    Console.SetCursorPosition(xpos + i, ypos + j);
                    Console.Write(" ");
                }
            }
            Console.BackgroundColor = ConsoleColor.Black;
        }
        static void DrawLowR() // Green on the right
        {
            int xpos = 27;
            int ypos = 16;
            Console.BackgroundColor = ConsoleColor.Green;
            for (int i = 0; i < 10; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    Console.SetCursorPosition(xpos + i, ypos + j);
                    Console.Write(" ");
                }
            }
            Console.BackgroundColor = ConsoleColor.Black;
        }
        static void Main(string[] args)
        {
            while (true) // makes it loop infinitely
            {
                for (int i = 0; i < 6; i++)
                {
                    switch (i) // checks which colours to output
                    {
                        case 0:
                            DrawTopL();
                            DrawLowR();
                            break;
                        case 1:
                            DrawTopL();
                            DrawMidR();
                            break;
                        case 2:
                            DrawTopL();
                            DrawMidL();
                            DrawTopR();
                            break;
                        case 3:
                            DrawLowL();
                            DrawTopR();
                            break;
                        case 4:
                            DrawMidL();
                            DrawTopR();
                            break;
                        case 5:
                            DrawTopL();
                            DrawTopR();
                            DrawMidR();
                            break;
                    }
                    Thread.Sleep(2000);
                    Console.Clear();
                }
            }
            //drawtopl(); // testing the colours
            //drawtopr();
            //drawmidl();
            //drawmidr();
            //drawlowl();
            //drawlowr();

        }
    }
}
