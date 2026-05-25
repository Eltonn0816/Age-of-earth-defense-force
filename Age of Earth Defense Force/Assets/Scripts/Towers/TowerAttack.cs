using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using static Unity.VisualScripting.Icons;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class TowerAttack : MonoBehaviour
{
    public class Tower : MonoBehaviour
    {
        public GameObject projectilePrefab;
        public float projectileSpeed = 5f;
        private Collider2D target;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Enemy"))
            {
                target = other;
                StartCoroutine(ShootAtTarget());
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
                GameObject projectile = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
                Vector2 direction = (target.transform.position - transform.position).normalized;
                projectile.GetComponent<Rigidbody2D>().velocity = direction * projectileSpeed;
                yield return new WaitForSeconds(1f); // Adjust the shooting rate
            }
        }
    }
}
   