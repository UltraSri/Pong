using UnityEngine;
using UnityEngine.InputSystem;

public class PaddleMovement : MonoBehaviour
{
   [Header("Movement Settings")]
   [SerializeField]private float moveSpeed = 8f;
   private float speedMultiplier = 1f;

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

        if(IsKeyPressed(moveUp))
        {
            moveInput = 1f;
        }
        else if(IsKeyPressed(moveDown))
        {
            moveInput = -1f;
        }
    }

    private static bool IsKeyPressed(KeyCode keyCode)
    {
        if (Keyboard.current == null)
        {
            return false;
        }

        Key key = keyCode switch
        {
            KeyCode.W => Key.W,
            KeyCode.S => Key.S,
            KeyCode.UpArrow => Key.UpArrow,
            KeyCode.DownArrow => Key.DownArrow,
            _ => Key.None
        };

        return key != Key.None && Keyboard.current[key].isPressed;
    }
    
    private void FixedUpdate()
    {
         Vector2 newPosition = rb.position +
         Vector2.up * moveInput * moveSpeed * speedMultiplier * Time.fixedDeltaTime;

        newPosition.y = Mathf.Clamp(newPosition.y, -3.5f, 3.5f);

        rb.MovePosition(newPosition);
    }
    public void SetSpeedMultiplier(float multiplier)
    {
        speedMultiplier = multiplier;
    }
}
