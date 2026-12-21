
using UnityEngine;
using UnityEngine.InputSystem;

public class PaddleController : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    private float minX = -2.16f;
    private float maxX = 2.16f;

    private Rigidbody2D squareRigidbody;
    private Vector2 inputVector;

    private void Awake()
    {
        squareRigidbody = GetComponent<Rigidbody2D>();
    }

    public void OnMovement(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            inputVector = context.ReadValue<Vector2>();
        }
        else if (context.canceled)
        {
            inputVector = Vector2.zero;
        }
    }

    private void FixedUpdate()
    {
         Vector2 movement = new Vector2(inputVector.x, 0);

         Vector2 newPosition = squareRigidbody.position +
         movement * speed * Time.fixedDeltaTime;

         newPosition.x = Mathf.Clamp(newPosition.x, minX, maxX);

         squareRigidbody.MovePosition(newPosition);
    }
}
