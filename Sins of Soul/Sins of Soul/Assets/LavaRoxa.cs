using UnityEngine;

public class LavaRoxa : MonoBehaviour
{
    [Header("Configurações de Dano")]
    public int damagePerTick = 1;  // Dano causado por tick
    public float damageInterval = 1f;  // Intervalo entre cada dano (1 segundo)

    [Header("Configurações de Lentidão")]
    public float slowSpeed = 2f;  // Velocidade quando está na lava
    public bool applySlowEffect = true;  // Se deve deixar o player lento

    private float damageTimer = 0f;
    private PlayerMove playerInLava = null;
    private bool isPlayerInLava = false;

    void Update()
    {
        // Se o player está na lava, conta o tempo para dar dano
        if (isPlayerInLava && playerInLava != null)
        {
            damageTimer += Time.deltaTime;

            // A cada X segundos, causa dano
            if (damageTimer >= damageInterval)
            {
                playerInLava.TakeDamage(damagePerTick);
                damageTimer = 0f;  // Reseta o timer
                Debug.Log("Lava causou dano ao player!");
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Verifica se é o player
        if (other.CompareTag("Player"))
        {
            playerInLava = other.GetComponent<PlayerMove>();

            if (playerInLava != null)
            {
                isPlayerInLava = true;
                damageTimer = damageInterval;  // Causa dano imediato ao entrar

                // Aplica lentidão se configurado
                if (applySlowEffect)
                {
                    playerInLava.Slow(slowSpeed, 999f);  // Dura enquanto estiver na lava
                }

                Debug.Log("Player entrou na lava!");
            }
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        // Verifica se é o player saindo
        if (other.CompareTag("Player"))
        {
            if (playerInLava != null && applySlowEffect)
            {
                // Remove o efeito de lentidão
                playerInLava.Slow(playerInLava.moveSpeed, 0f);
            }

            isPlayerInLava = false;
            playerInLava = null;
            damageTimer = 0f;

            Debug.Log("Player saiu da lava!");
        }
    }

    void OnTriggerStay2D(Collider2D other)
    {
        // Garante que o player continua registrado mesmo que algo dê errado
        if (other.CompareTag("Player") && playerInLava == null)
        {
            playerInLava = other.GetComponent<PlayerMove>();
            isPlayerInLava = true;
        }
    }
}