using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

public class Towerplacement : MonoBehaviour
{
    public GameObject tower1;
    public GameObject tower2;
    public GameObject tower3;
    public Vector3 lastclicked;
    public GameObject panel;
    public GameObject square;
    public CurrencyManager cm;
    public GameObject moneywarning;
    public float timetarget = 1f;
    bool brokie; 
    // Start is called before the first frame update
    void Start()
    {
        panel.SetActive(false);
        moneywarning.SetActive(false);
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
        if (cm.MoneyNumber >= 1000)
        {
            cm.MoneyNumber -= 1000;
            Instantiate(tower1, lastclicked, transform.rotation);
            Debug.Log("Button1");
            square.SetActive(false);
        }
        else
        {
            moneywarning.SetActive(true);
            brokie = true; 
        }
        panel.SetActive(false);

    }
    public void TowerClick2()
    {
        if (cm.MoneyNumber >= 2500) //only if you have enough money
        {
            cm.MoneyNumber -= 2500; //spend the money
            Instantiate(tower2, lastclicked, transform.rotation);
            Debug.Log("Button2");
            square.SetActive(false);          
        }
        else
        {
            moneywarning.SetActive(true);
            brokie = true;
        }
        panel.SetActive(false);
    }
    public void TowerClick3()
    {
        if (cm.MoneyNumber >= 5000)
        {
            cm.MoneyNumber -= 2500; //spend the money
            Instantiate(tower3, lastclicked, transform.rotation);
            Debug.Log("Button3");
            square.SetActive(false);
        }
        else
        {
            moneywarning.SetActive(true);
            brokie = true;
        }
        panel.SetActive(false);
    }
    // Update is called once per frame
    void Update()
    {
        if (brokie == true)
        {
            timetarget -= Time.deltaTime; 
            if(timetarget <= 0)
            {
                brokie = false;
                timetarget = 1f; 
                moneywarning.SetActive(false);
            }
        }
    }
}
