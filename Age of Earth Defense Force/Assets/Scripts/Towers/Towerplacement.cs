using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Towerplacement : MonoBehaviour
{
    public GameObject tower1;
    public GameObject tower2;
    public GameObject tower3;
    public Vector3 lastclicked;
    public GameObject panel;
    // Start is called before the first frame update
    void Start()
    {
        panel.SetActive(false);
    }
    private void OnMouseOver()
    {
        if (Input.GetMouseButtonDown(0)) //0 is left click, 1 is right click, 2 is mouse button
        {
            panel.SetActive(true);
        }
    }
    public void TowerClick1()
    {
        Instantiate(tower1, lastclicked, transform.rotation);
        panel.SetActive(false);
        Debug.Log("Button1");
    }
    public void TowerClick2()
    {
        Instantiate(tower2, lastclicked, transform.rotation); 
        panel.SetActive(false);
        Debug.Log("Button2");
    }
    public void TowerClick3()
    {
        Instantiate(tower3, lastclicked, transform.rotation);
        panel.SetActive(false);
        Debug.Log("Button3");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
