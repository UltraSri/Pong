using UnityEngine;
using UnityEngine.AI;

public class ShieldBarrier : MonoBehaviour
{
    [SerializeField] private EnergyShield shieldOwner;
    [SerializeField] private int playerNumber;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(!other.CompareTag("Ball"))
        return;

        if(shieldOwner == null || !shieldOwner.IsActive)
        return;

        Rigidbody2D ballRb = other.GetComponent<Rigidbody2D>();

        if(ballRb != null)
        {
            Vector2 velocity = ballRb.linearVelocity;

            if(playerNumber == 1) velocity.x = Mathf.Abs(velocity.x);
            else velocity.x = -Mathf.Abs(velocity.x);

            ballRb.linearVelocity = velocity;
        }

        shieldOwner.DeactivateShield();

        Debug.Log("Player " + playerNumber + "'s shield blocked the ball");
    }
}
