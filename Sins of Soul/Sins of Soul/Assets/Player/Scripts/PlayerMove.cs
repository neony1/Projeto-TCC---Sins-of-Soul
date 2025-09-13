using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float dashSpeed = 20f;
    public float dashTime = 0.5f;   // tempo do dash (curto, como no código inicial)
    public float slowSpeed = 3f;
    public float slowTime = 0.4f;

    private Rigidbody2D rb;
    private Vector2 movement;

    private bool isDashing = false;
    private bool isSlowed = false;
    private bool isRolling = false; // controla se a animação de roll ainda está rodando

    private float dashTimer = 0f;
    private float slowTimer = 0f;
    private float rollTimer = 0f; // controla a duração da animação PlayerRoll

    private Animator animator;
    private Vector3 originalScale;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        originalScale = transform.localScale;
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
            isRolling = true;

            dashTimer = dashTime; // tempo de dash (curto, como no código inicial)

            // pega duração da animação PlayerRoll
            foreach (var clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "PlayerRoll")
                {
                    rollTimer = clip.length;
                    break;
                }
            }

            // toca a animação
            if (Input.GetKey(KeyCode.D))
            {
                animator.Play("PlayerRoll");
                transform.localScale = new Vector3(Mathf.Abs(originalScale.x), originalScale.y, originalScale.z);
            }
            else if (Input.GetKey(KeyCode.A))
            {
                animator.Play("PlayerRoll");
                transform.localScale = new Vector3(-Mathf.Abs(originalScale.x), originalScale.y, originalScale.z);
            }
            else
            {
                animator.Play("PlayerRoll");
            }

            return;
        }

        // controla fim da animação de roll
        if (isRolling)
        {
            rollTimer -= Time.deltaTime;
            if (rollTimer <= 0f)
                isRolling = false; // terminou a animação
        }

        // Só roda animações normais se não estiver rolando
        if (!isDashing && !isRolling)
        {
            if (movement.y > 0)
                animator.Play("PlayerRunUp");
            else if (movement.y < 0)
                animator.Play("PlayerRunDown");
            else if (movement.x != 0)
                animator.Play("PlayerRun");
            else
                animator.Play("PlayerIdle");
        }

        // Inversão horizontal
        if (movement.x > 0)
            transform.localScale = new Vector3(Mathf.Abs(originalScale.x), originalScale.y, originalScale.z);
        else if (movement.x < 0)
            transform.localScale = new Vector3(-Mathf.Abs(originalScale.x), originalScale.y, originalScale.z);
    }

    void FixedUpdate()
    {
        if (isDashing)
        {
            rb.MovePosition(rb.position + movement.normalized * dashSpeed * Time.fixedDeltaTime);

            dashTimer -= Time.fixedDeltaTime;
            if (dashTimer <= 0f)
            {
                isDashing = false;
                isSlowed = true;
                slowTimer = slowTime;
            }
        }
        else if (isSlowed)
        {
            rb.MovePosition(rb.position + movement.normalized * slowSpeed * Time.fixedDeltaTime);

            slowTimer -= Time.fixedDeltaTime;
            if (slowTimer <= 0f)
            {
                isSlowed = false;
            }
        }
        else
        {
            rb.MovePosition(rb.position + movement.normalized * moveSpeed * Time.fixedDeltaTime);
        }
    }
}
