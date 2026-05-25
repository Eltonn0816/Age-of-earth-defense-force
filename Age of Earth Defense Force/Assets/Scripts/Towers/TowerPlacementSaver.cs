using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEngine;

public class TowerPlacementSaver : MonoBehaviour
{
    public Towerplacement tp;
    // Start is called before the first frame update
    void Start()
    {
        tp = GetComponent<Towerplacement>();
    }
    private void OnMouseOver()
    {
        if (Input.GetMouseButtonDown(0))
        {
            tp.lastclicked = transform.position;
            Debug.Log("Position saved!!!!!!!!!!!!");
        }
    }

    void Update()
    {
        
    }
}
