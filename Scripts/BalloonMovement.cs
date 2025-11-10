using UnityEngine;

public class BalloonMovement : MonoBehaviour
{
    public float speed = 1f;
    private float topLimit;
    private Balloon balloonData;

    void Start()
    {
        // Calculate top of screen in world space
        Camera cam = Camera.main;
        float camHeight = 2f * cam.orthographicSize;
        topLimit = cam.transform.position.y + camHeight / 2f + 0.5f;

        balloonData = GetComponent<Balloon>();
    }

    [System.Obsolete]
    void Update()
    {
        transform.Translate(Vector3.up * speed * Time.deltaTime);

        // Check if the balloon goes off the top
        if (transform.position.y > topLimit)
        {
            HandleMiss();
        }
    }

    [System.Obsolete]
    void HandleMiss()
    {
        // Only reduce health if this is NOT a dark balloon
        if (balloonData != null && balloonData.scoreValue >= 0)
        {
           if (GameManager.instance != null)
             GameManager.instance.LoseHealth();
        }

        Destroy(gameObject);
    }
}
