using UnityEngine;

public class CameraFollowWithBounds : MonoBehaviour
{
    [Header("Alvo")]
    public Transform target;  // O player

    [Header("Suavização")]
    public float smoothSpeed = 0.125f;
    public bool useSmoothFollow = true;

    [Header("Offset da Câmera")]
    public Vector3 offset = new Vector3(0, 0, -10);

    [Header("Limites do Mapa - Configure Manualmente")]
    public float minX = -10f;
    public float maxX = 10f;
    public float minY = -10f;
    public float maxY = 10f;

    [Header("OU - Detectar Automaticamente")]
    public bool autoDetectFromBorders = false;
    public string borderTag = "Border";  // Tag dos GameObjects das bordas
    public GameObject bordersParent;  // Ou arraste o GameObject pai "Bordas" aqui

    private Camera cam;
    private float cameraHalfWidth;
    private float cameraHalfHeight;

    void Start()
    {
        cam = GetComponent<Camera>();

        // Calcula metade do tamanho da câmera
        cameraHalfHeight = cam.orthographicSize;
        cameraHalfWidth = cameraHalfHeight * cam.aspect;

        // Se auto-detectar está ativo
        if (autoDetectFromBorders)
        {
            CalculateBoundsFromBorders();
        }

        // Se não tem target, tenta encontrar o player automaticamente
        if (target == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                target = player.transform;
                Debug.Log("Player encontrado automaticamente!");
            }
            else
            {
                Debug.LogWarning("Target não configurado e Player não encontrado!");
            }
        }
    }

    void CalculateBoundsFromBorders()
    {
        BoxCollider2D[] allBorders = null;

        // Se tem um GameObject pai configurado, pega só os filhos dele
        if (bordersParent != null)
        {
            allBorders = bordersParent.GetComponentsInChildren<BoxCollider2D>();
            Debug.Log($"Encontrados {allBorders.Length} colliders nas bordas do objeto {bordersParent.name}");
        }
        // Senão, procura por tag
        else if (!string.IsNullOrEmpty(borderTag))
        {
            GameObject[] borderObjects = GameObject.FindGameObjectsWithTag(borderTag);
            if (borderObjects.Length > 0)
            {
                allBorders = new BoxCollider2D[borderObjects.Length];
                for (int i = 0; i < borderObjects.Length; i++)
                {
                    allBorders[i] = borderObjects[i].GetComponent<BoxCollider2D>();
                }
                Debug.Log($"Encontrados {allBorders.Length} objetos com tag {borderTag}");
            }
        }

        if (allBorders == null || allBorders.Length == 0)
        {
            Debug.LogWarning("Nenhuma borda encontrada! Configure manualmente ou arraste o GameObject pai das bordas.");
            return;
        }

        // Calcula os limites extremos de todas as bordas (LADO INTERNO)
        float leftmost = float.MinValue;
        float rightmost = float.MaxValue;
        float topmost = float.MaxValue;
        float bottommost = float.MinValue;

        foreach (BoxCollider2D border in allBorders)
        {
            if (border == null) continue;

            Bounds bounds = border.bounds;
            Vector2 center = bounds.center;
            Vector2 size = bounds.size;

            // Detecta qual borda é baseado na posição/tamanho
            // Borda ESQUERDA (vertical, lado esquerdo do mapa)
            if (size.y > size.x && center.x < 0)
            {
                float innerEdge = bounds.max.x;  // Lado direito do collider (dentro do mapa)
                if (innerEdge > leftmost) leftmost = innerEdge;
                Debug.Log($"Borda ESQUERDA detectada em X={innerEdge:F2}");
            }
            // Borda DIREITA (vertical, lado direito do mapa)
            else if (size.y > size.x && center.x > 0)
            {
                float innerEdge = bounds.min.x;  // Lado esquerdo do collider (dentro do mapa)
                if (innerEdge < rightmost) rightmost = innerEdge;
                Debug.Log($"Borda DIREITA detectada em X={innerEdge:F2}");
            }
            // Borda SUPERIOR (horizontal, topo do mapa)
            else if (size.x > size.y && center.y > 0)
            {
                float innerEdge = bounds.min.y;  // Lado de baixo do collider (dentro do mapa)
                if (innerEdge < topmost) topmost = innerEdge;
                Debug.Log($"Borda SUPERIOR detectada em Y={innerEdge:F2}");
            }
            // Borda INFERIOR (horizontal, embaixo do mapa)
            else if (size.x > size.y && center.y < 0)
            {
                float innerEdge = bounds.max.y;  // Lado de cima do collider (dentro do mapa)
                if (innerEdge > bottommost) bottommost = innerEdge;
                Debug.Log($"Borda INFERIOR detectada em Y={innerEdge:F2}");
            }
        }

        // Define os limites da câmera (ajustando para o tamanho da câmera)
        minX = leftmost + cameraHalfWidth;
        maxX = rightmost - cameraHalfWidth;
        minY = bottommost + cameraHalfHeight;
        maxY = topmost - cameraHalfHeight;

        Debug.Log($"=== LIMITES DA CÂMERA CALCULADOS ===");
        Debug.Log($"X: {minX:F2} até {maxX:F2}");
        Debug.Log($"Y: {minY:F2} até {maxY:F2}");
    }

    void LateUpdate()
    {
        if (target == null) return;

        // Posição desejada da câmera (seguindo o player)
        Vector3 desiredPosition = target.position + offset;

        // Limita a posição da câmera dentro dos bounds
        float clampedX = Mathf.Clamp(desiredPosition.x, minX, maxX);
        float clampedY = Mathf.Clamp(desiredPosition.y, minY, maxY);

        Vector3 boundedPosition = new Vector3(clampedX, clampedY, desiredPosition.z);

        // Aplica suavização se estiver ativado
        if (useSmoothFollow)
        {
            Vector3 smoothedPosition = Vector3.Lerp(transform.position, boundedPosition, smoothSpeed);
            transform.position = smoothedPosition;
        }
        else
        {
            transform.position = boundedPosition;
        }
    }

    // Função auxiliar para visualizar os limites no Editor
    void OnDrawGizmosSelected()
    {
        if (cam == null) cam = GetComponent<Camera>();

        // Recalcula o tamanho da câmera para visualização
        float camHeight = cam.orthographicSize;
        float camWidth = camHeight * cam.aspect;

        Gizmos.color = Color.red;

        // Desenha os limites ajustados
        Vector3 topLeft = new Vector3(minX, maxY, 0);
        Vector3 topRight = new Vector3(maxX, maxY, 0);
        Vector3 bottomLeft = new Vector3(minX, minY, 0);
        Vector3 bottomRight = new Vector3(maxX, minY, 0);

        Gizmos.DrawLine(topLeft, topRight);
        Gizmos.DrawLine(topRight, bottomRight);
        Gizmos.DrawLine(bottomRight, bottomLeft);
        Gizmos.DrawLine(bottomLeft, topLeft);

        // Desenha área da câmera atual
        Gizmos.color = Color.green;
        Vector3 camPos = transform.position;
        Vector3 camTopLeft = new Vector3(camPos.x - camWidth, camPos.y + camHeight, 0);
        Vector3 camTopRight = new Vector3(camPos.x + camWidth, camPos.y + camHeight, 0);
        Vector3 camBottomLeft = new Vector3(camPos.x - camWidth, camPos.y - camHeight, 0);
        Vector3 camBottomRight = new Vector3(camPos.x + camWidth, camPos.y - camHeight, 0);

        Gizmos.DrawLine(camTopLeft, camTopRight);
        Gizmos.DrawLine(camTopRight, camBottomRight);
        Gizmos.DrawLine(camBottomRight, camBottomLeft);
        Gizmos.DrawLine(camBottomLeft, camTopLeft);
    }
}