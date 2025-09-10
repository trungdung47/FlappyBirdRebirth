using UnityEngine;


public class EnviromentController : MonoBehaviour
{
    public Transform background;
    public Transform ground;

    public SpriteRenderer spriteRenderer;
    public Vector2 startPosBG;
    public Vector2 startPosG;

    public float speedBG = 1f;
    public float speedG = 2f;

    private bool isRunning = false;

    public void Init()
    {
        startPosBG = background.position;
        startPosG = ground.position;
        isRunning = true; // bắt đầu chạy khi Init được gọi
    }

    public void Stop()
    {
        isRunning = false;
        // reset về vị trí gốc nếu muốn
        background.position = startPosBG;
        ground.position = startPosG;
    }

    void Update()
    {
        if (!isRunning) return;

        MoveBackground();
        MoveGround();
    }

    private void MoveBackground()
    {
        background.position += Vector3.left * (speedBG * Time.deltaTime);
        if (background.position.x <= -17.29f) // tuỳ giá trị map của bạn
        {
            background.position = startPosBG;
        }
    }

    private void MoveGround()
    {
        ground.position += Vector3.left * (speedG * Time.deltaTime);
        if (ground.position.x <= -10.08f) // chỉnh lại cho đúng chiều rộng sprite
        {
            ground.position = startPosG;
        }
    }
}