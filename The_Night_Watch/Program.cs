using System;

namespace The_Night_Watch
{
    class  Program
    {
        static void Main(string[] args)
        {
            // 1. Setup phase: Declare our state variables
            int time = 22; // 10 PM on a 24 hour clock
            Random rng = new Random();
            Player player = new Player();
            Map courtyard = new Map(5, 5); // Create a 5x5 grid map
            int potionX = rng.Next(0, courtyard.Width); // Random X position for the potion
            int potionY = rng.Next(0, courtyard.Height); // Random Y position for the potion
            Enemy monster = new Enemy(); // Create an enemy instance

            // stops a potion from spawning on the player at the start of the game
            while (potionX == player.X && potionY == player.Y)
            {
                potionX = rng.Next(0, courtyard.Width);
                potionY = rng.Next(0, courtyard.Height);
            }

            bool potionCollected = false; // Track if the potion has been collected

            // 2. Display welcome message
            Console.WriteLine("Welcome to The Night Watch!");
            Console.WriteLine("Survive until 6:00am. Don't let your health hit 0.");
            Console.WriteLine("------------------------------------------------------------");

            // 3. Main game loop
            while (player.Health > 0 && time !=6)
            {
                // Print the current status
                Console.WriteLine($"\n--- Time: {time}:00 | Health: {player.Health} | Energy: {player.Energy} | Position: {player.X},{player.Y} ---");
                Console.WriteLine("What will you do? [1] Patrol, [2] Rest, [3] Forage");
                Console.Write("Enter choice: ");

                // Pause and wait for the user input
                string userInput = Console.ReadLine();

                // Resolve action phase
                Console.WriteLine();
                switch (userInput)
                {
                    case "1":
                        Console.WriteLine("You patrol the dark perimeter.");
                        while (player.Energy > 0)
                        {
                            courtyard.Draw(player.X, player.Y, potionX, potionY, potionCollected);
                            Console.WriteLine($"\n[PATROL] Health: {player.Health} | Energy: {player.Energy} | Position: {player.X},{player.Y} ---");
                            Console.WriteLine("Which direction? [N]orth, [S]outh, [W]est, [E]ast, or [Q]uit");
                            string direction = Console.ReadLine();

                            if (direction.Equals("N", StringComparison.OrdinalIgnoreCase))
                            {
                                player.MoveNorth();
                                player.Patrol();
                            }
                            else if (direction.Equals("S", StringComparison.OrdinalIgnoreCase))
                            {
                                player.MoveSouth();
                                player.Patrol();
                            }
                            else if (direction.Equals("W", StringComparison.OrdinalIgnoreCase))
                            {
                                player.MoveWest();
                                player.Patrol();
                            }
                            else if (direction.Equals("E", StringComparison.OrdinalIgnoreCase))
                            {
                                player.MoveEast();
                                player.Patrol();
                            }
                            else if (direction.Equals("Q", StringComparison.OrdinalIgnoreCase))
                            {
                                Console.WriteLine("You end your patrol early.");
                                break;
                            }
                            else
                            {
                                Console.WriteLine("Invalid direction. You stumble around in confusion and waste an hour!");
                                player.IncorrectEntry();
                            }
                            if (player.X == potionX && player.Y == potionY && potionCollected == false)
                            {
                                Console.WriteLine("You found a stamina potion!");
                                player.DrinkPotion();
                                potionCollected = true;
                            }
                            int encounter = rng.Next(1, 11);
                            if (encounter <= 2)
                            {
                                Console.WriteLine("A monster lunges from the shadows!");
                                Enemy currentEnemy = new Enemy(); // Create an enemy instance for this fight

                                while (player.Health > 0 && currentEnemy.IsAlive())
                                {
                                    Console.WriteLine($"[FIGHT] Your Health: {player.Health} | Enemy Health: {currentEnemy.Health}");
                                    Console.WriteLine("Do you want to [A]ttack or [R]un?");
                                    string fightChoice = Console.ReadLine();
                                    if (fightChoice.Equals("A", StringComparison.OrdinalIgnoreCase))
                                    {
                                        Console.WriteLine("You attack the monster!");
                                        currentEnemy.TakeDamage(player.RollAttack());

                                        if (currentEnemy.IsAlive())
                                        {
                                            Console.WriteLine("The monster attacks you!");
                                            player.TakeDamage(currentEnemy.Damage);
                                        }
                                    }
                                    else if (fightChoice.Equals("R", StringComparison.OrdinalIgnoreCase))
                                    {
                                        Console.WriteLine("You run away from the monster!");
                                        // TODO: link to the difficulty state when that has been implemented
                                        //Easy = (healthPenalty: 0, energyPenalty: 10) Normal = (healthPenalty: 10, energyPenalty: 20) Hard = (healthPenalty: 20, energyPenalty: 30)
                                        int tempHealthPenalty = 10; // Placeholder for difficulty state
                                        int tempEnergyPenalty = 20; // Placeholder for difficulty state
                                        player.Flee(tempHealthPenalty, tempEnergyPenalty);
                                        Console.WriteLine($"You lost {tempHealthPenalty} health and {tempEnergyPenalty} energy while fleeing.");
                                        break; // Exit the fight loop
                                    }
                                    else
                                    {
                                        Console.WriteLine("Invalid choice. The monster takes advantage of your hesitation!");
                                        player.TakeDamage(currentEnemy.Damage);
                                    }
                                }
                                if (!currentEnemy.IsAlive())
                                {
                                    Console.WriteLine("You have defeated the monster!");
                                }

                                if (player.IsDead())
                                {
                                    break; // Exit the patrol loop if the player is dead
                                }
                            }
                        }
                        if (player.Energy == 0)
                        {
                            Console.WriteLine("You are too exhausted to continue patrolling and must rest.");
                        }
                        break;
                    case "2":
                        Console.WriteLine("You rest by the fire.");
                        player.Rest();
                        break;
                    case "3":
                        Console.WriteLine("You forage for supplies in the dark.");
                        player.Forage();
                        break;
                    default:
                        Console.WriteLine("Invalid choice. You stumble around in confusion and waste an hour!");
                        player.IncorrectEntry();
                        break;
                }

                // Temp: advance the clock so we don't get stuck in an infinite loop
                time++;

                //Handle midnight wrap-around
                if (time == 24)
                {
                    time = 0;
                }

            }

            // 4. Resolution phase
            Console.WriteLine("\n----------------------------------------------------------");

            //check the win/loss conditions
            if (player.IsDead())
            {
                Console.WriteLine("You have collapsed in the dark. The night watch has ended!");
                Console.WriteLine("GAME OVER!");
            }
            else
            {
                Console.WriteLine("The sun rises. You survived the night!");
                Console.WriteLine("YOU WIN!");
            }

            Console.WriteLine("------------------------------------------------------------");
            Console.ReadLine(); // Wait for user input before closing the console
        }

    }
}
        
