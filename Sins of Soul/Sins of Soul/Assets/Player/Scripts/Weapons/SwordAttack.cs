using UnityEngine;

public class SwordAttack : MonoBehaviour
{
    public Collider2D hitbox;   // arrasta o collider da hitbox aqui no inspector
    public float attackDuration = 0.1f; // tempo que a hitbox fica ativa
    private float attackTimer;
    private bool isAttacking;

    void Update()
    {
        // Ataca com clique esquerdo
        if (Input.GetMouseButtonDown(0) && !isAttacking)
        {
            isAttacking = true;
            attackTimer = attackDuration;
            hitbox.enabled = true; // ativa a hitbox
        }

        // controla duração
        if (isAttacking)
        {
            attackTimer -= Time.deltaTime;
            if (attackTimer <= 0f)
            {
                isAttacking = false;
                hitbox.enabled = false; // desativa a hitbox
            }
        }

    }
}
