using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace turn_based_combat_game
{
    internal class Program
    {
        private static int enemyChoice;

        static void Main(string[] args)
        {
            int playerHp = 40;
            int enemyHp = 20;

            int playerAttack = 5;
            int enemyAttack = 7;

            int healAmount = 5;

            Random random = new Random();

            while (playerHp > 0 && enemyHp > 0)
            {
                // Player Turn
                Console.WriteLine("--Player turn--");
                Console.WriteLine($"Player HP: {playerHp} | Enemy HP: {enemyHp}");
                Console.Write("Enter 'a' to attack or 'h' to heal: ");

                string choice = Console.ReadLine();

                if (choice == "a")
                {
                    enemyHp -= playerAttack;
                    Console.WriteLine($"You attacked the enemy and dealt {playerAttack} damage!");
                }
                else if (choice == "h")
                {
                    playerHp += healAmount;
                    Console.WriteLine($"You healed yourself for {healAmount} HP!");
                }
                else
                {
                    Console.WriteLine("Invalid choice. Please try again.");
                    continue; // restart loop without enemy turn
                }

                // Enemy Turn (only if enemy is still alive)
                if (enemyHp > 0)
                {
                    Console.WriteLine("--Enemy turn--");
                    int enemyChoice = random.Next(0, 2); // 0 = attack, 1 = heal

                    if (enemyChoice == 0)
                    {
                        playerHp -= enemyAttack;
                        Console.WriteLine($"Enemy attacks and deals {enemyAttack} damage!");
                    }
                    else
                    {
                        enemyHp += healAmount;
                        Console.WriteLine($"Enemy heals for {healAmount} HP!");
                    }
                }

                Console.WriteLine(); // spacing for readability
            }

            // Game Over message
            if (playerHp > 0)
            {
                Console.WriteLine("🎉 Congratulations, you won!");
            }
            else
            {
                Console.WriteLine("💀 Oh no, you lost...");
            }
        }
    }
}