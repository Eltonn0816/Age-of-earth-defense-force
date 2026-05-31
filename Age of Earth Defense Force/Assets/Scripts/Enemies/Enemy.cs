using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public class enemy
    {
        public float HP;
        public float movespeed;

        public enemy(float HP, float movespeed)
        {
            this.HP = HP;
            this.movespeed = movespeed;
        }
        private void OnCollisionEnter2D(Collider2D other)
        {
            if (other.CompareTag("Projectile"))
            {
                TakeDamage(1);
            }          
        }
        public virtual void Move()
        {
            //Movement here
            Debug.Log("This enemy is moving ik its crazy");
        }
        public virtual void TakeDamage(float damageReduction)
        {
            Debug.Log("OW!");
            HP -= damageReduction; 
        }
    }

    public class TankEnemy : enemy
    {
        public TankEnemy() : base(30, 2)
        {

        }
        public override void Move()
        {
            //Slower movement here
        }
        public override void TakeDamage(float damageReduction)
        {
            base.TakeDamage(damageReduction * 0.5f);
        }
    }
    public class FastEnemy : enemy
    {
        public FastEnemy() : base(10, 5)
        {

        }
        public override void Move()
        {
            //Faster movement here
        }
    }
    public class Enemyspawner : MonoBehaviour
    {
        private List<enemy> enemies = new List<enemy>();
        void Start()
        {
            enemies.Add(new TankEnemy());
            enemies.Add(new FastEnemy());

                foreach(var enemy in enemies)
                {
                    enemy.Move();
                }

        }
    }
    
   
    
    // Update is called once per frame
    void Update()
    {
        
    }
}
