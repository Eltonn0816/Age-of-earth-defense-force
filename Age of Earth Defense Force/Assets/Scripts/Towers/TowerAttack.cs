using System.Collections;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class TowerAttack : MonoBehaviour
{
    public int damage;
   // public Transform Enemy;
    //public GameObject Projectile;
 
    // Start is called before the first frame update
    void Start()
    {
        
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
          //  Vector3 direction = Enemy.position - transform.position;
           // Quaternion rotation = Quaternion.LookRotation(direction);
            // transform.rotation = Quaternion.Slerp(transform.rotation, rotation, Time.deltaTime * 5f);
           
        }
    }
    //Instantiate(Projectile, transform.position, transform.rotation);
  
    // Update is called once per frame
    void Update()
    {
        
    }
}
