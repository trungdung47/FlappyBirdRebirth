using System;
using UnityEngine;

public class Pipe : MonoBehaviour
{
    private float speed;

    public void InitSpeed(float speedParma)
    {
        speed = speedParma;
        
    }

    private void Update()
    {
        transform.position -= Vector3.right * (Time.deltaTime * speed);
        if (transform.position.x < -10)
        {
            SimplePool2.Despawn(gameObject);
        }
    }
}