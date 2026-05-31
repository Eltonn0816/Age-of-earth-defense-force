using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Path : MonoBehaviour
{
    public GameObject[] Waypoints;
    // Start is called before the first frame update
    void Start()
    {
        
    }
    private void OnDrawGizmos()
    {
        if(Waypoints.Length > 0)
        {
            for (int i = 0; i < Waypoints.Length; i++)
            {
                if ( i < Waypoints.Length - 1 )
                {
                    Gizmos.color = Color.red;
                    Gizmos.DrawLine(Waypoints[i].transform.position, Waypoints[i + 1].transform.position);
                    //This all draws a line between the waypoints so the path is more visible
                }
            }
        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
