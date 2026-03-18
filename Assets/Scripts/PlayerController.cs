using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements.Experimental;

public class PlayerController : MonoBehaviour
{
    Rigidbody playerRigidbody;
    public float speed = 8.0f;

    bool isDragging = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerRigidbody = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        if (isDragging)
        {
            Vector3 screenPos = Camera.main.WorldToScreenPoint(transform.position);
            Vector2 touchPos = Pointer.current.position.ReadValue();
            Vector3 worldPos = Camera.main.ScreenToWorldPoint(new Vector3(touchPos.x, touchPos.y, screenPos.z));
            worldPos.y = 1.0f;
            transform.position = Vector3.MoveTowards(transform.position, worldPos, speed * Time.deltaTime);
        }
        else
        {
            // If not dragging, stop the player
            playerRigidbody.linearVelocity = Vector3.zero;
        }

    }

    public void OnMove(InputValue value)
    {
        Vector2 movement = value.Get<Vector2>();

        if (movement != null)
        {
            Vector3 newVelocity = new Vector3(movement.x * speed, 0f, movement.y * speed);
            playerRigidbody.linearVelocity = newVelocity;
        }
    }

    public void Die()
    {
        gameObject.SetActive(false);
        GameManager gm = FindFirstObjectByType<GameManager>();
        gm.EndGame();
    }

    public void OnTouch(InputAction.CallbackContext context)
    {
        if (context.performed) isDragging = true;
        if (context.canceled) isDragging = false;
    }
}
