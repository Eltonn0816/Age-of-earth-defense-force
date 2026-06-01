using System.Collections;
using System.Collections.Generic;
using System.Threading;
using TMPro;
using UnityEngine;

public class CurrencyManager : MonoBehaviour
{
    public int MoneyNumber;
    public TextMeshProUGUI MoneyValue;
    public float targetTime = 0;
    public int increase;
    // Start is called before the first frame update
    void Start()
    {
        MoneyNumber = 1000; 
    }

    // Update is called once per frame
    void Update()
    {
        targetTime -= Time.deltaTime;
        if (targetTime <= 0)
        {
            MoneyNumber += increase;
            targetTime = 0.15f;
        }
        MoneyValue.text = MoneyNumber.ToString();
    }
}
