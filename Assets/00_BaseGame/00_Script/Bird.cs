using System.Collections;
using UnityEngine;

public class Bird : MonoBehaviour
{
    public float jumpForce = 5f;
    public float rotationMultiplier = 5f;
    public float maxUpRotation = 45f;
    public float maxDownRotation = -90f;

    public Rigidbody2D rb;
    public BirdName BirdName;

    public Animator anim;
    private AudioSource audioSource;
    public AudioClip wingFly;
    public AudioClip Die;
    public AudioClip Point;

    private bool isDead = false;
    private int point;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

    private void Update()
    {
        if (isDead) return; // 🛑 Nếu chết rồi thì bỏ qua input

        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            Jump();
        }

        RotateBird();
    }

    void Jump()
    {
        if (wingFly != null) audioSource.PlayOneShot(wingFly);
        rb.velocity = Vector2.zero;
        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
    }

    void RotateBird()
    {
        float angle = Mathf.Clamp(rb.velocity.y * rotationMultiplier, maxDownRotation, maxUpRotation);
        transform.rotation = Quaternion.Euler(0, 0, angle);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isDead) return;

        // ✅ bất cứ cái gì Bird đụng vào (Ground, Pipe) đều coi là chết
        Debug.Log("Va cham voi: " + collision.gameObject.name);
        BirdDie();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isDead) return;

        // ✅ bất cứ trigger nào Bird đi qua cũng tăng điểm
        if (Point != null) audioSource.PlayOneShot(Point);
        point++;
        Debug.Log("Point: " + point);
        GamePlayController.Instance.AddScore(1);
    }

    private void BirdDie()
    {
        isDead = true;

        // Tắt physics
        rb.velocity = Vector2.zero;
        rb.bodyType = RigidbodyType2D.Kinematic;

        // Play sound Die
        if (Die != null) audioSource.PlayOneShot(Die);

        // Gọi GameOver
        GamePlayController.Instance.GameOver();
    }
}
