using UnityEngine;

public class Goal : MonoBehaviour
{
    [SerializeField] private int playerWhoScores;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Ball"))
        {
            GameMananger.Instance.AddPoint(playerWhoScores);
            other.transform.position = Vector3.zero;

            Rigidbody2D ballRb = other.GetComponent<Rigidbody2D>();

            if(ballRb != null)
            {
                ballRb.linearVelocity = Vector2.zero;
            }
        }
    }

}
