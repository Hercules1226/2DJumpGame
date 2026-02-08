using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackLoop : MonoBehaviour
{
    private float width;
    // Start is called before the first frame update

    private void Awake()
    {
        BoxCollider2D backCol = GetComponent<BoxCollider2D>();
        width = backCol.size.x;
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(transform.position.x <= -width)
        {
            ReGround();
        }
    }

    private void ReGround()
    {
        Vector2 offset = new Vector2(width * 2f, 0);
        transform.position = (Vector2)transform.position + offset;
    }
}
