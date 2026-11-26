using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BallLogic : MonoBehaviour
{
    public int speed = 5;
    private Rigidbody rigidbodyComp;

    private void Start()
    {
        speed = 5;
        rigidbodyComp = GetComponent<Rigidbody>();
        rigidbodyComp.AddForce(0, 0, -speed, ForceMode.Impulse);
    }

    private void Update()
    {
        if (transform.position.y < -5) 
            SceneManager.LoadScene("Level1");
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            Vector3 heading = collision.transform.position - transform.position;
            Vector3 direction = -heading / heading.magnitude;
            rigidbodyComp.linearVelocity = direction * speed;
        }
    }
}