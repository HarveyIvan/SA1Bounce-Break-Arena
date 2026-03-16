using UnityEngine;

public class BallLauncher : MonoBehaviour
{
    public Transform launchPoint;
    public float launchForce = 10f;

    private Rigidbody2D rb;
    private bool launched = false;
    private Camera mainCam;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        mainCam = Camera.main;
        ResetBall();
    }

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.gameOver) return;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            ResetBall();
            return;
        }

        if (!launched)
        {
            if (launchPoint != null)
            {
                transform.position = launchPoint.position;
            }

            if (Input.GetMouseButtonDown(0))
            {
                LaunchToMouse();
            }
        }
    }

    void LaunchToMouse()
    {
        Vector3 mouseScreenPos = Input.mousePosition;
        Vector3 mouseWorldPos = mainCam.ScreenToWorldPoint(mouseScreenPos);
        mouseWorldPos.z = 0f;

        Vector2 direction = (mouseWorldPos - transform.position).normalized;

        launched = true;
        rb.AddForce(direction * launchForce, ForceMode2D.Impulse);
    }

    public void ResetBall()
    {
        launched = false;

        if (rb == null) rb = GetComponent<Rigidbody2D>();

        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;

        if (launchPoint != null)
        {
            transform.position = launchPoint.position;
        }
    }

    public bool IsLaunched()
    {
        return launched;
    }
}