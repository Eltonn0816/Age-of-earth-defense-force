using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEditor.Timeline;
using UnityEngine;
using static Unity.VisualScripting.Icons;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class TowerAttack : MonoBehaviour
{ 
        public GameObject projectilePrefab;
        public float projectileSpeed = 5f;
        private Collider2D target;
        public int Damage;
        public float atspd;
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Enemy"))  
            {
                target = other;
                StartCoroutine(ShootAtTarget());
                Debug.Log("Enemy spotted");
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag("Enemy"))
            {
                target = null;
                StopCoroutine(ShootAtTarget());
            }
        }
        
        private IEnumerator ShootAtTarget()
        {
            while (target != null)
            {
                GameObject projectile = Instantiate(projectilePrefab, transform.position, transform.rotation);
                Vector2 direction = (target.transform.position - transform.position).normalized;
                projectile.GetComponent<Rigidbody2D>().velocity = direction * projectileSpeed;
                yield return new WaitForSeconds(atspd); //shooting rate
            }
        }
    
}
   