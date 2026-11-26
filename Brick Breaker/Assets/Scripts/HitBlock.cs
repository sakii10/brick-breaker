using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HitBlock : MonoBehaviour
{
    public int health;
    private Color[] colors = {
        new Color(1, 1, 0, 1),
        new Color(1, 0.5f, 0, 1),
        new Color(1, 0, 0, 1)
    };

    void Start()
    {
        //GetComponent<Renderer>().material.color = Random.ColorHSV();
        GetComponent<Renderer>().material.color = colors[health - 1];
    }
    
    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.name == "Ball")
        {
            health--;
            if(health == 0)
                Destroy(gameObject);
            if (health > 0)
                GetComponent<Renderer>().material.color = colors[health - 1];
        }
    }
}