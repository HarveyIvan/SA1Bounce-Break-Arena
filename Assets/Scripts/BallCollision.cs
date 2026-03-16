using UnityEngine;

public class BallCollision : MonoBehaviour
{
    public int targetScore = 10;
    public float minSpeedThreshold = 0.2f;
    public float resetDelay = 1.5f;

    private Rigidbody2D rb;
    private BallLauncher launcher;
    private float slowTimer = 0f;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        launcher = GetComponent<BallLauncher>();
    }

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.gameOver) return;
        if (launcher == null || !launcher.IsLaunched()) return;

        if (rb.linearVelocity.magnitude <= minSpeedThreshold)
        {
            slowTimer += Time.deltaTime;

            if (slowTimer >= resetDelay)
            {
                launcher.ResetBall();
                slowTimer = 0f;
            }
        }
        else
        {
            slowTimer = 0f;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (GameManager.Instance != null && GameManager.Instance.gameOver) return;

        if (other.CompareTag("Target"))
        {
            GameManager.Instance.AddScore(targetScore);
            Destroy(other.gameObject);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (GameManager.Instance != null && GameManager.Instance.gameOver) return;

        if (collision.gameObject.CompareTag("Hazard"))
        {
            GameManager.Instance.LoseLife(1);

            if (!GameManager.Instance.gameOver && launcher != null)
            {
                launcher.ResetBall();
            }
        }
    }
}