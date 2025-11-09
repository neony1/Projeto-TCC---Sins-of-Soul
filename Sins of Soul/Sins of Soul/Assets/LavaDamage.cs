using UnityEngine;
using System.Collections;

public class LavaDamage : MonoBehaviour
{
    [Header("Referências")]
    public PlayerMove player; // arraste o Player aqui no Inspector

    [Header("Configurações")]
    public int damagePerTick = 1;       // dano por "tick"
    public float damageInterval = 1f;   // tempo entre danos
    public float slowSpeed = 2f;        // velocidade reduzida
    public float slowDuration = 0.5f;   // duração do slow

    private bool playerOnLava = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Se o collider que entrou for o Player referenciado
        if (other.gameObject == player.gameObject)
        {
            playerOnLava = true;
            StartCoroutine(DamageOverTime());
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject == player.gameObject)
        {
            playerOnLava = false;
        }
    }

    private IEnumerator DamageOverTime()
    {
        while (playerOnLava && player != null)
        {
            // Dano
            player.TakeDamage(damagePerTick);

            // Lentidão
            player.Slow(slowSpeed, slowDuration);

            // Espera até o próximo dano
            yield return new WaitForSeconds(damageInterval);
        }
    }
}
