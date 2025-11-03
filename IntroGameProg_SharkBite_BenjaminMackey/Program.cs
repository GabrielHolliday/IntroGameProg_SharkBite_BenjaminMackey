using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace IntroGameProg_SharkBite_BenjaminMackey
{
    internal class Shark
    {
        internal string name;
        internal (int, int) pos;
        internal ConsoleColor color;
    }

    internal class Program
    {
        static bool isPlaying = true;


        static List<Shark> sharks = new List<Shark>();

        static Random rand = new Random();

        static int xInput = 0;
        static int yInput = 0;

        static int xPos = 0;
        static int yPos = 0;

        static string killedBy;

        static (int, int) bounds = (30,30);

        static int tickSpeed = 1;
        static int sharkStep = 10; //they only move once every 100 ticks

        static int countDownOfDemise = 500;

        static string[] names = {
            "Liam", "Olivia", "Noah", "Emma", "Oliver", "Ava", "Elijah", "Charlotte",
            "James", "Sophia", "William", "Amelia", "Benjamin", "Isabella", "Lucas",
            "Mia", "Henry", "Evelyn", "Theodore", "Harper", "Jane", "John", "Paul",
            "Ringo", "George", "Mahesh", "Mike", "Raj", "Praveen", "Dinesh", "David",
            "Sarah", "Chris", "Alex", "Jordan", "Taylor", "Morgan", "Casey", "Kim",
            "Tracy", "Pat", "Terry", "Stacy", "Jamie", "Drew", "Jaden", "Parker",
            "Angel", "Kelly", "Ryan", "Shannon", "Kyle", "Megan", "Cody", "Brittany",
            "Justin", "Lauren", "Ethan", "Hannah", "Christian", "Rachel", "Dylan",
            "Madison", "Nicholas", "Ashley", "Brandon", "Alexis", "Samuel", "Grace",
            "Tyler", "Elizabeth", "Zachary", "Chloe", "Kevin", "Victoria", "Brian",
            "Anna", "Eric", "Samantha", "Sean", "Lauren", "Connor", "Jasmine", "Rose",
            "Lily", "Sunflower"
        };


        static int Clamp(int num, int maxNum, int minNum)
        {
            if (num > maxNum) return maxNum;
            else if(num < minNum) return minNum;
            return num;
        }

        static void prep()
        {
            Console.CursorVisible = false;
            Console.SetWindowSize(bounds.Item1, bounds.Item2);
            MakeShark();
        }



        static void Input()
        {
            xInput = 0;
            yInput = 0; 
            if (!Console.KeyAvailable) return;

            ConsoleKey key = Console.ReadKey(true).Key;

            if (key == ConsoleKey.A) xInput += 1;
            if (key == ConsoleKey.D) xInput -= 1;
            if (key == ConsoleKey.S) yInput -= 1;
            if (key == ConsoleKey.W) yInput += 1;

        }

        static void Update()
        {
            xPos -= xInput;
            xPos = Clamp(xPos, bounds.Item1, 0);
            yPos -= yInput;
            yPos = Clamp(yPos, bounds.Item2, 0);
            //shark stuff
            if(sharkStep <= 0)
            {
                for (int i = 0; i < sharks.Count; i++)
                {
                    sharks[i].pos = (sharks[i].pos.Item1 - Clamp(sharks[i].pos.Item1 - xPos, 1, -1), sharks[i].pos.Item2 - Clamp(sharks[i].pos.Item2 - yPos, 1, -1));
                    if (sharks[i].pos.Item1 == xPos && sharks[i].pos.Item2 == yPos)
                    {
                        isPlaying = false;
                        killedBy = sharks[i].name;
                    }
                    Debug.WriteIf(true, sharks[i].pos);
                }
                sharkStep = 10;
            }
            sharkStep-=1;
            

            if(countDownOfDemise <= 0)
            {
                MakeShark();
                countDownOfDemise = 500;
            }
            countDownOfDemise--;
            

            //
        }

        static void MakeShark()
        {
            Shark newShark = new Shark();
            newShark.name = names[rand.Next(0, names.Length)];
            newShark.pos = (5, 5);
            while (newShark.color == ConsoleColor.Blue)
            {
                newShark.color = (ConsoleColor)rand.Next(0, 16);
             
            }
            sharks.Add(newShark);
        }
        static void Draw()
        {

            Console.BackgroundColor = ConsoleColor.Blue;  
            
            for (int i = 2; i < bounds.Item1; i++)
            {
                for (int j = 2; j < bounds.Item2; j++)
                {
                    Console.SetCursorPosition(i, j);
                    //check for plr
                    if (xPos == i - 2 && yPos == j - 2)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.Write(0);
                    }

                    for (int k = 0; k < sharks.Count; k++)
                    {
                        if (sharks[k].pos.Item1 == i - 2 && sharks[k].pos.Item2 == j - 2)
                        {
                            Console.ForegroundColor = sharks[k].color;
                            Console.Write("^");
                        }
                    }

                    if(i == bounds.Item1 - 1 || i == 2)
                    {
                        Console.Write("||");
                    }
                    if(j == bounds.Item2 - 1 || j == 2)
                    {
                        Console.Write("=");
                    }
                    else
                    {
                        Console.Write(" ");
                    }
                        



                }
            }

        }

        static void Run()
        {
            while (isPlaying)
            {
                Input();
                Update();
                Draw();
                Thread.Sleep(tickSpeed);
            }
        }

        static void Main(string[] args)
        {
            prep();
            Run();


            Thread.Sleep(100);
            Console.SetWindowSize(100, 100);
            Console.BackgroundColor = ConsoleColor.Black;

            Console.Clear();

            Console.ForegroundColor = ConsoleColor.Red;
            Console.SetCursorPosition(bounds.Item1 / 2, bounds.Item2 / 2);
            Console.Write($"Gah! {killedBy} ate you!");
            Thread.Sleep(10000);
        }
    }
}
