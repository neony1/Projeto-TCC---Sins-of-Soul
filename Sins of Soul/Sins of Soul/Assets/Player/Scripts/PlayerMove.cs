using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    public float moveSpeed = 5f;       // Velocidade normal
    public float dashSpeed = 12f;      // Velocidade do rolamento
    public float dashTime = 0.2f;      // Duração do rolamento
    public float slowSpeed = 3f;       // Velocidade reduzida pós-rolamento
    public float slowTime = 0.4f;      // Duração da lentidão

    private Rigidbody2D rb;
    private Vector2 movement;

    private bool isDashing = false;
    private bool isSlowed = false;

    private float dashTimer = 0f;
    private float slowTimer = 0f;

    private Animator animator;  // Referência ao Animator
    private Vector3 originalScale;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        originalScale = transform.localScale; // guarda a escala inicial
    }

    void Update()
    {
        // Entrada WASD
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");

        // Dash
        if (Input.GetKeyDown(KeyCode.Space) && movement != Vector2.zero && !isDashing && !isSlowed)
        {
            isDashing = true;
            dashTimer = dashTime;
        }

        // Animação
        if (movement != Vector2.zero)
            animator.Play("PlayerRun");
        else
            animator.Play("PlayerIdle");

        // Inverte o sprite horizontalmente sem alterar o tamanho
        if (movement.x > 0)
            transform.localScale = new Vector3(Mathf.Abs(originalScale.x), originalScale.y, originalScale.z);
        else if (movement.x < 0)
            transform.localScale = new Vector3(-Mathf.Abs(originalScale.x), originalScale.y, originalScale.z);
    }


    void FixedUpdate()
    {
        if (isDashing)
        {
            // Movimento rápido
            rb.MovePosition(rb.position + movement.normalized * dashSpeed * Time.fixedDeltaTime);

            dashTimer -= Time.fixedDeltaTime;
            if (dashTimer <= 0f)
            {
                isDashing = false;
                isSlowed = true; // entra no estado lento
                slowTimer = slowTime;
            }
        }
        else if (isSlowed)
        {
            // Movimento lento
            rb.MovePosition(rb.position + movement.normalized * slowSpeed * Time.fixedDeltaTime);

            slowTimer -= Time.fixedDeltaTime;
            if (slowTimer <= 0f)
            {
                isSlowed = false; // volta ao normal
            }
        }
        else
        {
            // Movimento normal
            rb.MovePosition(rb.position + movement.normalized * moveSpeed * Time.fixedDeltaTime);
        }
    }
}
