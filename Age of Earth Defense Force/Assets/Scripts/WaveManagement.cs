using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class WaveManagement : MonoBehaviour
{
    public int Wave = 1;
    [SerializeField] private EnemySpawner spawner;
    public TextMeshProUGUI WaveText; 
    public bool IsRoundOver = false;
    // Start is called before the first frame update
    void Start()
    {
        spawner = GameObject.Find("EnemySpawner").GetComponent<EnemySpawner>();
    }

    // Update is called once per frame
    void Update()
    {
        WaveText.text = Wave.ToString();
    }
}
