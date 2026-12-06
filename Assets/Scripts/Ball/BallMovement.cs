using UnityEngine;

public class BallMovement : MonoBehaviour
{
    [Header("Ball Settings")]
    [SerializeField] private float startingSpeed = 6f;
    [SerializeField] private float maximumSpeed = 12f;
    [SerializeField] private float speedIncrease = 0.5f;

    private Rigidbody2D rb;
    private float currentSpeed;

    [SerializeField] private float restartDelay = 1f;
    private bool isWaitingToLaunch;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        LaunchBall();
    }

    public void RestartBall()
    {
        if (!isWaitingToLaunch)
        {
            StartCoroutine(RestartAfterDelay());
        }
    }

    private System.Collections.IEnumerator RestartAfterDelay()
    {
        isWaitingToLaunch = true;
        yield return new WaitForSeconds(restartDelay);
        LaunchBall();
        isWaitingToLaunch = false;
    }

    private void LaunchBall()
    {
        currentSpeed = startingSpeed;
        float randomY = Random.Range(-0.6f, 0.6f);
        float directionX = Random.value < 0.5f ? -1f : 1f;
        Vector2 direction = new Vector2(directionX, randomY).normalized;
        rb.linearVelocity = direction * currentSpeed;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        GameObject player = collision.gameObject;
        if (!player.CompareTag("Player"))
        {
            player = collision.transform.root.gameObject;
        }

        if (!player.CompareTag("Player"))
        {
            return;
        }

        currentSpeed = Mathf.Min(currentSpeed + speedIncrease, maximumSpeed);

        PowerShot powerShot = collision.collider.GetComponentInParent<PowerShot>();
        if (powerShot == null)
        {
            powerShot = player.GetComponentInChildren<PowerShot>();
        }

        if (powerShot != null)
        {
            currentSpeed = Mathf.Min(
                currentSpeed * powerShot.ConsumePowerShot(),
                maximumSpeed);
        }

        Vector2 direction = rb.linearVelocity.normalized;
        direction.x = -direction.x;
        rb.linearVelocity = direction * currentSpeed;
    }
}