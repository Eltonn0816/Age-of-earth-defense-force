using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float MovementSpeed = 1f;
    [SerializeField] private MovementPath movepath;
    private Vector3 target;
    private int waypoint;
    private void Awake()
    {
        movepath = GameObject.Find("Path").GetComponent<MovementPath>();
    }
    private void OnEnable()
    {
        waypoint = 0; 
        target = movepath.Getposition(waypoint);
    }
    private void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, target, MovementSpeed * Time.deltaTime);
        float distance = (transform.position - target).magnitude;
        if(distance < 0.01f)
        {
            if(waypoint < movepath.Waypoints.Length - 1)
            {
                waypoint += 1;
                target = movepath.Getposition(waypoint);
            }
            else
            {
                gameObject.SetActive(false);
                //damage taken here
            }
        }
    }
}
