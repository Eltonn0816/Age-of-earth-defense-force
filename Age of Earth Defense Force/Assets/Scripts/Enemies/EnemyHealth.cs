using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public int MaxHealth;
    [SerializeField] protected int CurrentHealth;

    public virtual void TakeDamage(int damage)
    {
        CurrentHealth -= damage;
        if(CurrentHealth <= 0)
        {
            Die();
        }
    }

    protected virtual void Die()
    {
        Debug.Log($"{gameObject.name} has died.");
        Destroy(gameObject);
    }
    
   
}

public class NormalEnemy : EnemyHealth
{
    private void Start()
    { 
        CurrentHealth = MaxHealth;
    }
}

public class HealthyEnemy : EnemyHealth 
{
    private void Start()
    {
        CurrentHealth = MaxHealth; 
    }
    public override void TakeDamage(int damage)
    {
        damage = Mathf.FloorToInt(damage * 0.5f); //Healthy enemies take less damage
        base.TakeDamage(damage);
    }
}
