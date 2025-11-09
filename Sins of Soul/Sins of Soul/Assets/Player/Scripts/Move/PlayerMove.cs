using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float dashSpeed = 20f;
    public float dashTime = 0.5f;
    public float slowSpeed = 3f;
    public float slowTime = 0.4f;

    private Rigidbody2D rb;
    private Vector2 movement;

    private bool isDashing = false;
    private bool isSlowed = false;
    private bool isRolling = false;

    private float dashTimer = 0f;
    private float slowTimer = 0f;
    private float rollTimer = 0f;

    public int maxHealth = 5;  // Total de corações
    public int currentHealth;

    private Animator animator;
    private Vector3 originalScale;

    //  novo: referência ao Animator da espada
    public Animator swordAnimator;

    //  novo: controle de ataque da espada
    private bool isAttacking = false;
    private float attackTimer = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        originalScale = transform.localScale;
        currentHealth = maxHealth;
    }

    void Update()
    {


        // Entrada WASD
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");

        if (Input.GetMouseButtonDown(0) && !isDashing && !isRolling && !isAttacking)
        {
            isAttacking = true;

            // pega duração da animação SwordAttack
            foreach (var clip in swordAnimator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "SwordAttack")
                {
                    attackTimer = clip.length;
                    break;
                }
            }

            swordAnimator.Play("SwordAttack");
        }

        // 🔑 controle do tempo de ataque
        if (isAttacking)
        {
            attackTimer -= Time.deltaTime;
            if (attackTimer <= 0f)
            {
                isAttacking = false;
                swordAnimator.Play("SwordIdle"); // sempre volta pro idle no fim
            }
        }

        

        // Dash
        if (Input.GetKeyDown(KeyCode.Space) && movement != Vector2.zero && !isDashing && !isSlowed)
        {
            isDashing = true;
            isRolling = true;

            dashTimer = dashTime;

            foreach (var clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "PlayerRoll")
                {
                    rollTimer = clip.length;
                    break;
                }
            }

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

        // fim da animação roll
        if (isRolling)
        {
            
            rollTimer -= Time.deltaTime;
            if (rollTimer <= 0f)
            {
                isRolling = false;
            }

        }

        // animações de movimento
        if (!isDashing && !isRolling)
        {
            if (movement.y > 0)
            {
                animator.Play("PlayerRunUp");
            }
            else if (movement.y < 0)
            {
                animator.Play("PlayerRunDown");
            }
            else if (movement.x != 0)
            {
                animator.Play("PlayerRun");
            }
            else
            {
                animator.Play("PlayerIdle");

               
                
            }
        }

        // inversão horizontal
        if (movement.x > 0)
            transform.localScale = new Vector3(Mathf.Abs(originalScale.x), originalScale.y, originalScale.z);
        else if (movement.x < 0)
            transform.localScale = new Vector3(-Mathf.Abs(originalScale.x), originalScale.y, originalScale.z);
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            Die();
        }

        Debug.Log("Vida: " + currentHealth);
    }

    void Die()
    {
        Debug.Log("Player morreu!");
        // aqui você pode parar o movimento, mostrar animação, trocar de cena...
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
