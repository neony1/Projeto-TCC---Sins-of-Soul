using UnityEngine;

public class BossSlashAttack : MonoBehaviour
{
    [Header("Configurações do Ataque")]
    [SerializeField] private GameObject slashPrefab; // Prefab do corte
    [SerializeField] private Transform spawnPoint; // Ponto de onde o corte sai
    [SerializeField] private float attackInterval = 3.5f; // Intervalo entre ataques
    [SerializeField] private float slashSpeed = 10f; // Velocidade do corte
    [SerializeField] private float slashDelay = 0.3f; // Delay para lançar o corte após a animação começar

    [Header("Configurações Opcionais")]
    [SerializeField] private bool attackOnStart = true; // Começar atacando ao iniciar
    [SerializeField] private AudioClip slashSound; // Som do ataque (opcional)

    [Header("Animação")]
    [SerializeField] private string attackAnimationName = "Attack"; // Nome da animação de ataque

    private float nextAttackTime;
    private AudioSource audioSource;
    private Transform player;
    private Animator animator;

    void Start()
    {
        // Configura o próximo ataque
        if (attackOnStart)
        {
            nextAttackTime = Time.time + attackInterval;
        }
        else
        {
            nextAttackTime = Time.time + attackInterval * 2; // Espera mais no início
        }

        // Tenta pegar o AudioSource se tiver som configurado
        if (slashSound != null)
        {
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
            }
        }

        // Pega o Animator
        animator = GetComponent<Animator>();
        if (animator == null)
        {
            Debug.LogWarning("Animator não encontrado no Boss! A animação não será tocada.");
        }

        // Encontra o player na cena (opcional - para mirar)
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }
    }

    void Update()
    {
        // Verifica se é hora de atacar
        if (Time.time >= nextAttackTime)
        {
            StartCoroutine(AttackSequence());
            nextAttackTime = Time.time + attackInterval;
        }
    }

    System.Collections.IEnumerator AttackSequence()
    {
        // Toca a animação primeiro
        if (animator != null)
        {
            animator.SetTrigger(attackAnimationName);
        }

        // Aguarda o delay antes de lançar o corte
        yield return new WaitForSeconds(slashDelay);

        // Agora lança o corte sincronizado com a animação
        LaunchSlash();
    }

    void LaunchSlash()
    {
        if (slashPrefab == null)
        {
            Debug.LogWarning("Slash Prefab não configurado no Boss!");
            return;
        }

        // Define a posição de spawn
        Vector3 spawnPosition = spawnPoint != null ? spawnPoint.position : transform.position;

        // Cria o corte
        GameObject slash = Instantiate(slashPrefab, spawnPosition, Quaternion.identity);

        // Calcula a direção do corte
        Vector2 direction = GetSlashDirection();

        // Rotaciona o corte na direção
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        slash.transform.rotation = Quaternion.Euler(0, 0, angle);

        // Adiciona velocidade ao corte
        Rigidbody2D rb = slash.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = direction * slashSpeed;
        }

        // Toca som se configurado
        if (slashSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(slashSound);
        }

        // Destrói o corte após 5 segundos (evita acúmulo na cena)
        Destroy(slash, 5f);
    }

    Vector2 GetSlashDirection()
    {
        // Se tiver player, mira nele
        if (player != null)
        {
            Vector2 direction = (player.position - transform.position).normalized;
            return direction;
        }

        // Senão, atira para a direita (ou direção que o boss está olhando)
        return transform.right;
    }

    // Métodos públicos para controle externo
    public void StartAttacking()
    {
        nextAttackTime = Time.time + attackInterval;
    }

    public void StopAttacking()
    {
        nextAttackTime = float.MaxValue;
    }

    public void SetAttackInterval(float newInterval)
    {
        attackInterval = newInterval;
    }
}