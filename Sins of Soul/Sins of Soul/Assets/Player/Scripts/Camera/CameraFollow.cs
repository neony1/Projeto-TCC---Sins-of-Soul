using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public float speed = 0.15f;
    private Transform target;

    public bool maxMin = true;
    public float xMin;
    public float xMax;
    public float yMin;
    public float yMax;

    void Start()
    {
        target = GameObject.FindGameObjectWithTag("Player").transform;
        maxMin = true;
    }

    void Update()
    {
        if (target)
        {
            // Segue o player mas mantém o Z da câmera fixo em -10
            Vector3 desiredPosition = new Vector3(target.position.x, target.position.y, -10f);
            transform.position = Vector3.Lerp(transform.position, desiredPosition, speed);

            if (maxMin)
            {
                transform.position = new Vector3(
                    Mathf.Clamp(transform.position.x, xMin, xMax),
                    Mathf.Clamp(transform.position.y, yMin, yMax),
                    -10f  // Mantém Z sempre em -10
                );
            }
        }
    }
}