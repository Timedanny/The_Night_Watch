using System;

namespace The_Night_Watch
{
    public class Enemy
    {
        // properties
        public int Health { get; private set; }
        public int Damage { get; private set; }
        public int EnemyPosX { get; private set; }
        public int EnemyPosY { get; private set; }

        // constructor
        public Enemy()
        {
            Health = 100;
            Damage = 10;
            EnemyPosX = 0;
            EnemyPosY = 0;
        }

        // Methods
        public void TakeDamage(int amount)
        {
            Health -= amount;
            if (Health < 0)
            {
                Health = 0;
            }
        }

        public bool IsAlive()
        {
            return Health > 0;
        }

    }
}

