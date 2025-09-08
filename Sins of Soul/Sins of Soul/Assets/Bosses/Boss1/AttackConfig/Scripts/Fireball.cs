using UnityEngine;

public class Fireball : MonoBehaviour
{
    public float speed = 5f;

    private Vector3 direction;
    // Adicionamos a referência ao Animator
    private Animator animator;

    void Awake()
    {
        // Obtém o componente Animator no momento em que o objeto é criado
        animator = GetComponent<Animator>();

        // Toca a animação imediatamente, se o Animator existir
        if (animator != null)
        {
            // Troque "FireballAnimation" pelo nome exato do seu estado de animação
            animator.Play("FireBalAnims_0");
        }
    }

    public void Shoot(Vector3 target)
    {
        direction = (target - transform.position).normalized;
    }

    void Update()
    {
        transform.position += direction * speed * Time.deltaTime;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Pode destruir se bater no jogador ou paredes
        if (other.CompareTag("Player") || other.CompareTag("Obstacle"))
            Destroy(gameObject);
    }
}