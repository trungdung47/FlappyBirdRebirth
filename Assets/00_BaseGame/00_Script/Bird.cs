using System;
using UnityEngine;


public class Bird : MonoBehaviour
{
    public float jumpForce = 5f;
    public float rotationMultiplier = 5f;
    public float maxUpRotation = 45f;
    public float maxDownRotation = -90f;

    public Rigidbody2D rb;
    public SpriteRenderer sr;
    public PipeController pipe;
    public BirdName BirdName;
    
    public Animator  anim;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            Jump();
        }
        
        RotateBird();
    }

    void Jump()
    {
        rb.velocity = Vector2.zero;
        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
    }

    void RotateBird()
    {
        float angle = Mathf.Clamp(rb.velocity.y * rotationMultiplier, maxDownRotation, maxUpRotation);
        transform.rotation = Quaternion.Euler(0, 0, angle);
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        
    }
}