using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveRight_ForTesting : MonoBehaviour
{
    public Rigidbody2D rb;
    public float movespeedright;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        rb.velocity = new Vector2(movespeedright, 0);
    }
}
