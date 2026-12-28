using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(PlayerInput))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float padding = 0.5f;
    private Rigidbody2D rb;
    private PlayerInput input; 
    
    private Camera mainCamera;
    private Vector2 minBounds;
    private Vector2 maxBounds;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        input = GetComponent<PlayerInput>();
        
        mainCamera = Camera.main;
        CalculateBounds();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Vector2 targetPos = rb.position + input.MoveDirection * moveSpeed * Time.fixedDeltaTime;
        targetPos.x = Mathf.Clamp(targetPos.x, minBounds.x + padding, maxBounds.x - padding);
        targetPos.y = Mathf.Clamp(targetPos.y, minBounds.y + padding, maxBounds.y - padding);
        rb.MovePosition(targetPos);
    }

    void CalculateBounds()
    {
        minBounds = mainCamera.ViewportToWorldPoint(new Vector2(0, 0));
        maxBounds = mainCamera.ViewportToWorldPoint(new Vector2(1, 1));
    }
}
