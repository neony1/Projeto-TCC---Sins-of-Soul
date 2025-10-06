using UnityEngine;

public class SecretTP : MonoBehaviour
{
    public Transform tpPosition; // posição para teleportar
    public Camera mainCamera; // referência à câmera
    private string secretCode = "lucas";
    private string inputBuffer = "";

    void Update()
    {
        foreach (char c in Input.inputString)
        {
            inputBuffer += c;

            if (inputBuffer.Length > secretCode.Length)
            {
                inputBuffer = inputBuffer.Substring(inputBuffer.Length - secretCode.Length);
            }

            if (inputBuffer.ToLower() == secretCode)
            {
                TeleportPlayer();
                inputBuffer = "";
            }
        }
    }

    void TeleportPlayer()
    {
        transform.position = tpPosition.position;

        if (mainCamera != null)
        {
            mainCamera.transform.position = new Vector3(tpPosition.position.x, tpPosition.position.y, mainCamera.transform.position.z);
        }

        Debug.Log("Teleportado!");
    }
}
