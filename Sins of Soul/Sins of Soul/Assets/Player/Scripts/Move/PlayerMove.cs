using UnityEngine;
using System.Collections;

public class PlayerMove : MonoBehaviour
{

    public StaminaSystem staminaSystem;
    public float attackCost = 20f;
    public float rollCost = 30f;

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

    public int maxHealth = 5;
    public int currentHealth;

    // Sistema com 2 GameObjects por coração
    public GameObject[] heartFull;  // Corações cheios
    public GameObject[] heartEmpty; // Corações vazios (na MESMA posição dos cheios)

    private Animator animator;
    private Vector3 originalScale;

    public Animator swordAnimator;

    private bool isAttacking = false;
    private float attackTimer = 0f;

    private bool isInvulnerable = false;
    public float invulnerabilityTime = 1f;

    void Start()
    {
        staminaSystem = FindAnyObjectByType<StaminaSystem>();
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        originalScale = transform.localScale;
        currentHealth = maxHealth;

        if (heartFull == null || heartEmpty == null)
        {
            Debug.LogError("Arrays de corações não estão configurados!");
            return;
        }

        // Inicializa corações
        UpdateHearts();
    }

    void Update()
    {
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");

        // ataque
        if (Input.GetMouseButtonDown(0) && !isDashing && !isRolling && !isAttacking)
        {
            if (staminaSystem == null || !staminaSystem.HasStamina(attackCost)) return;

            staminaSystem.UseStamina(attackCost);
            isAttacking = true;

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


        if (isAttacking)
        {
            attackTimer -= Time.deltaTime;
            if (attackTimer <= 0f)
            {
                isAttacking = false;
                swordAnimator.Play("SwordIdle");
            }
        }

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

        if (isRolling)
        {
            rollTimer -= Time.deltaTime;
            if (rollTimer <= 0f)
            {
                isRolling = false;
            }
        }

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

        if (movement.x > 0)
            transform.localScale = new Vector3(Mathf.Abs(originalScale.x), originalScale.y, originalScale.z);
        else if (movement.x < 0)
            transform.localScale = new Vector3(-Mathf.Abs(originalScale.x), originalScale.y, originalScale.z);


        //stamina

        // rolamento
        if (Input.GetKeyDown(KeyCode.Space) && movement != Vector2.zero && !isDashing && !isSlowed)
        {
            if (staminaSystem == null || !staminaSystem.HasStamina(rollCost)) return;

            staminaSystem.UseStamina(rollCost);
            isDashing = true;
            isRolling = true;
            dashTimer = dashTime;
        }


    }

    public void TakeDamage(int damage)
    {
        if (isInvulnerable)
        {
            Debug.Log("Player está invulnerável!");
            return;
        }

        currentHealth -= damage;
        if (currentHealth < 0)
            currentHealth = 0;

        Debug.Log($"Dano recebido! Vida: {currentHealth}/{maxHealth}");

        UpdateHearts();

        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            StartCoroutine(InvulnerabilityCoroutine());
        }
    }

    void UpdateHearts()
    {
        Debug.Log($"=== Atualizando UI dos Corações ===");
        Debug.Log($"Vida atual: {currentHealth}/{maxHealth}");

        for (int i = 0; i < heartFull.Length && i < heartEmpty.Length; i++)
        {
            if (heartFull[i] == null || heartEmpty[i] == null)
            {
                Debug.LogError($"Coração {i} está nulo!");
                continue;
            }

            if (i < currentHealth)
            {
                // Mostrar coração CHEIO
                heartFull[i].SetActive(true);
                heartEmpty[i].SetActive(false);
                Debug.Log($"Coração {i}: CHEIO (Full=ON, Empty=OFF)");
            }
            else
            {
                // Mostrar coração VAZIO
                heartFull[i].SetActive(false);
                heartEmpty[i].SetActive(true);
                Debug.Log($"Coração {i}: VAZIO (Full=OFF, Empty=ON)");
            }
        }
    }

    IEnumerator InvulnerabilityCoroutine()
    {
        isInvulnerable = true;

        SpriteRenderer sprite = GetComponent<SpriteRenderer>();
        if (sprite != null)
        {
            for (int i = 0; i < 5; i++)
            {
                sprite.enabled = false;
                yield return new WaitForSeconds(invulnerabilityTime / 10f);
                sprite.enabled = true;
                yield return new WaitForSeconds(invulnerabilityTime / 10f);
            }
        }
        else
        {
            yield return new WaitForSeconds(invulnerabilityTime);
        }

        isInvulnerable = false;
    }

    void Die()
    {
        Debug.Log("Player morreu!");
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

    public void Slow(float newSpeed, float duration)
    {
        StopAllCoroutines();
        StartCoroutine(SlowCoroutine(newSpeed, duration));
    }

    private IEnumerator SlowCoroutine(float newSpeed, float duration)
    {
        float originalMoveSpeed = moveSpeed;
        float originalSlowSpeed = slowSpeed;

        moveSpeed = newSpeed;
        slowSpeed = newSpeed;
        isSlowed = true;

        yield return new WaitForSeconds(duration);

        moveSpeed = originalMoveSpeed;
        slowSpeed = originalSlowSpeed;
        isSlowed = false;
    }
}