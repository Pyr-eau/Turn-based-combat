using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
/* 
 * Just something that was in the tutorial i'm going through
 * Great refresher about strings and int and operators
 * 
int testNumber = 5;
int OtherNumber = 11;
string testString = "test";

//testNumber = 3;
string testoStringu = "lalalala";

Console.Write(testString + testoStringu); Console.WriteLine(testNumber *= OtherNumber );
Console.Read();
*/
namespace Turnbased_combat_game
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random rnd = new Random();
            //setting up player and enemy health vars
            int pHealth = 20;
            int eHealth = 20;
            int diceroll = rnd.Next(1, 20);

            Console.ForegroundColor = ConsoleColor.Green;
            while (pHealth > 0 && eHealth > 0)
            {
                Console.WriteLine("Player:" + pHealth + "hp");
                Console.WriteLine("Enemy:" + eHealth + "hp");
                Console.WriteLine("Type 'attack' to attack or 'block' to block the enemy attack");


                int eDmg = rnd.Next(1, 5);
                string choice = Console.ReadLine();
                if (choice == "attack")
                {
                    Console.ForegroundColor = ConsoleColor.DarkGreen;
                    Console.WriteLine("ATTACK"); eHealth -= rnd.Next(2, 7);
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine("HIT"); pHealth -= eDmg;
                }
                Console.ForegroundColor = ConsoleColor.Green;
                if (choice == "block")
                {
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("BLOCKED");
                    Console.ForegroundColor = ConsoleColor.DarkCyan;
                    Console.WriteLine("NEGATED " + eDmg + "dmg");
                    Console.ForegroundColor = ConsoleColor.Green;


                }
                while (eHealth == 0)
                {
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.WriteLine("You did it!");
                    Console.WriteLine(pHealth + "hp");
                }
                if (eHealth <= -1)
                {
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine("OVERKILL!");
                    Console.WriteLine(pHealth + "hp");
                }
                        if (pHealth < 0)
                        {
                            Console.ForegroundColor = ConsoleColor.DarkRed;
                            Console.WriteLine("DEAD!");
                            Console.WriteLine(eHealth + "hp");
                        }
                    }
                }
            }
        }
