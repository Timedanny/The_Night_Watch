using System;

namespace The_Night_Watch
{
    public class Player
    {
        Random rng = new Random();
        // properties
        public int Health { get; private set; }
        public int Energy { get; private set; }
        public int X { get; private set; }
        public int Y { get; private set; }


        //constructor
        public Player()
        {
            Health = 100;
            Energy = 100;
            X = 2;
            Y = 2;
        }

        //Methods
        public int RollAttack()
        {
            return rng.Next(10, 21); // Random damage between 10 and 20
        }
        public void TakeDamage(int amount)
        {
            Health -= amount;
            if (Health < 0)
            {
                Health = 0;
            }

            Energy -= 15;
            if (Energy < 0)
            {
                Energy = 0;
            }
        }

        public void Patrol()
        {
            Energy -= 10;
            if (Energy < 0)
            {
                Energy = 0;
            }
        }

        public void Rest()
        {
            Energy += 25;
            if (Energy > 100)
            {
                Energy = 100;
            }
        }

        public void Forage()
        {
            Health += 15;
            if (Health > 100)
            {
                Health = 100;
            }

            Energy -= 10;
            if (Energy < 0)
            {
                Energy = 0;
            }
        }

        public void IncorrectEntry()
        {
            Energy -= 10;
            if (Energy < 0)
            {
                Energy = 0;
            }
        }

        public void Flee(int healthPenalty, int energyPenalty)
        {
            Health -= healthPenalty;
            if (Health < 0)
            {
                Health = 0;
            }
            Energy -= energyPenalty;
            if (Energy < 0)
            {
                Energy = 0;
            }
        }

        //Helper method
        public bool IsDead()
        {
            return Health <= 0 || Energy <= 0;
        }

        // Movement methods
        public void MoveNorth()
        {
            Y -= 1;
            if (Y < 0)
            {
                Y = 0;
            }
        }

        public void MoveSouth()
        {
            Y += 1;
            if (Y > 4)
            {
                Y = 4;
            }
        }

        public void MoveWest()
        {
            X -= 1;
            if (X < 0)
            {
                X = 0;
            }
        }

        public void MoveEast()
        {
            X += 1;
            if (X > 4)
            {
                X = 4;
            }
        }

        public void DrinkPotion()
        {
            Energy += 50;
            if (Energy > 100)
            {
                Energy = 100;
            }
        }
    }
}
