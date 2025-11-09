using UnityEngine;

public class SwordHitbox : MonoBehaviour
{
    public int damage = 10; // dano causado pela espada

    void OnTriggerEnter2D(Collider2D other)
    {
        BossHealth boss = other.GetComponent<BossHealth>();
        if (boss != null)
        {
            boss.TakeDamage(damage);
        }
    }
}
