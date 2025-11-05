using UnityEngine;

public class TeleportDoor : MonoBehaviour
{
    public Transform teleportTarget; // onde o player vai aparecer
    public string playerTag = "Player"; // tag do player

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(playerTag))
        {
            other.transform.position = teleportTarget.position;
        }
    }
}
