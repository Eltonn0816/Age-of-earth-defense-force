using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class EnemiesKilled : MonoBehaviour
{
    public int enemiesKilled;
    public TextMeshProUGUI KillCountText;
    string path;
    private void Start()
    {
        path = Path.Combine(Application.persistentDataPath, "enemiesKilled.txt");
        LoadValue();
        
    }
  
    public void Addenemykilled()
    {
        enemiesKilled += 1; 
    }
    void LoadValue()
    {
        if (File.Exists(path))
        {
            string value = File.ReadAllText(path);
            enemiesKilled = int.Parse(value);
            Debug.Log("Value loaded: " + enemiesKilled);
        }
        else
        {
            enemiesKilled = 0;
            Debug.Log("No saved value found, starting with 0!");
        }
    }
    void Savevalue()
    {
        File.WriteAllText(path, enemiesKilled.ToString());
        Debug.Log("Value saved: " + enemiesKilled);
    }
    private void Update()
    {
        Savevalue();
        KillCountText.text = enemiesKilled.ToString();
    }
}
