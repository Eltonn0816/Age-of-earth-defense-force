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
           
        }
    }
    //Instantiate(Projectile, transform.position, transform.rotation);
  
    // Update is called once per frame
    void Update()
    {
        
    }
}
