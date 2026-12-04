using UnityEngine;

public class PaddleMovement : MonoBehaviour
{
   [Header("Movement Settings")]
   [SerializeField]private float moveSpeed = 8f;

   [Header("Controls")]
   [SerializeField] private KeyCode moveUp;
   [SerializeField] private KeyCode moveDown;

   private Rigidbody2D rb;
   private float moveInput;
   private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        moveInput = 0f;

        if(Input.GetKey(moveUp))
        {
            moveInput = 1f;
        }
        else if(Input.GetKey(moveDown))
        {
            moveInput = -1f;
        }
    }
    
    private void FixedUpdate()
    {
         Vector2 newPosition = rb.position +
         Vector2.up * moveInput * moveSpeed * Time.fixedDeltaTime;

        newPosition.y = Mathf.Clamp(newPosition.y, -3.5f, 3.5f);

        rb.MovePosition(newPosition);
    }
}
