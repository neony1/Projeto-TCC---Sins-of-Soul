using UnityEngine;
using UnityEngine.Tilemaps;

public class PlayerTileDamage : MonoBehaviour
{
    public Tilemap tilemap;         // Tilemap da lava
    public TileBase lavaTile;       // Tile da lava (ex: lavaRoxa1)
    public PlayerMove player;       // Arrastar o Player com o PlayerMove aqui
    public int damage = 1;
    public float damageCooldown = 1f;

    private float damageTimer = 0f;

    void Update()
    {
        damageTimer += Time.deltaTime;

        Vector3Int cellPosition = tilemap.WorldToCell(transform.position);
        TileBase currentTile = tilemap.GetTile(cellPosition);

        if (currentTile == lavaTile)
        {
            Debug.Log("TOCANDO LAVA");

            if (damageTimer >= damageCooldown)
            {
                if (player != null)
                {
                    player.TakeDamage(damage);
                    Debug.Log("🔥 DANO APLICADO! Vida atual: " + player.currentHealth);
                }
                else
                {
                    Debug.LogError("⚠ ERRO: o campo 'player' no Inspector NÃO está preenchido!");
                }

                damageTimer = 0f;
            }
        }
    }
}
