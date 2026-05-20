using System.Collections;
using System.Collections.Generic;
using System.Threading;
using TMPro;
using UnityEngine;

public class CurrencyManager : MonoBehaviour
{
    public int MoneyNumber = 000;
    public TextMeshProUGUI MoneyValue;
    public float targetTime = 0;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
      targetTime -= Time.deltaTime; 
      if(targetTime <= 0)
        {
            MoneyNumber += 1;
            targetTime = 0.15f; 
        }
      MoneyValue.text = MoneyNumber.ToString();
    }
}
