using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f; // Velocidade de movimento
    private Rigidbody2D rb;
    private Vector2 movement;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // Captura entrada WASD
        movement.x = Input.GetAxisRaw("Horizontal"); // A/D ou ←/→
        movement.y = Input.GetAxisRaw("Vertical");   // W/S ou ↑/↓
    }

    void FixedUpdate()
    {
        // Movimento físico do personagem
        rb.MovePosition(rb.position + movement.normalized * moveSpeed * Time.fixedDeltaTime);
    }
}
