using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class EnemiesKilled : MonoBehaviour
{
    public int enemiesKilled;
    public TextMeshProUGUI KillCountText; 

    private void Start()
    {

    }
    public void Addenemykilled()
    {
        enemiesKilled += 1; 
    }
    private void Update()
    {
        KillCountText.text = enemiesKilled.ToString();
    }
}
