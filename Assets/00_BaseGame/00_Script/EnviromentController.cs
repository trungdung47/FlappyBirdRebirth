using UnityEngine;


public class EnviromentController : MonoBehaviour
{
    public Transform background;
    public Transform ground;

    public void Init()
    {
        starPos_G = ground.position;
        starPos_BG = background.position;
    }

    public SpriteRenderer spriteRenderer;
    public Vector2 starPos_BG;
    public Vector2 starPos_G;


    public float speedBG;
    public float speedG;

    void Update()
    {
        GroundMove();
        BgMove();
    }

    private void BgMove()
    {
        background.position += new Vector3(-1 * speedBG * Time.deltaTime, 0, 0);
        if (background.position.x <= -17.29f)
        {
            background.position = starPos_BG;
        }
    }

    private void GroundMove()
    {
        ground.position += new Vector3(-1 * speedG * Time.deltaTime, 0, 0);
        if (ground.position.x <= -10.08f / 3)
        {
            ground.position = starPos_G;
        }
    }
}