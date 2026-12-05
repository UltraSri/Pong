using UnityEngine;

public class Goal : MonoBehaviour
{
    [SerializeField] private int playerWhoScores;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Ball"))
        {
            return;
        }

        if (GameMananger.Instance == null)
        {
            Debug.LogError("Goal hit, but there is no GameMananger in the scene.");
            return;
        }

        GameMananger.Instance.AddPoint(playerWhoScores);
        other.transform.position = Vector3.zero;

        Rigidbody2D ballRb = other.attachedRigidbody;
        if (ballRb != null)
        {
            ballRb.linearVelocity = Vector2.zero;
        }

        BallMovement ballMovement = other.GetComponent<BallMovement>();

        if(ballMovement != null)
        {
            ballMovement.SendMessage("RestartBall", SendMessageOptions.DontRequireReceiver);
        }
    }
}
