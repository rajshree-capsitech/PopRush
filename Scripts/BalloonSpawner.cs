using UnityEngine;

public class BalloonSpawner : MonoBehaviour
{
    [System.Serializable]
    public class BalloonTypeData
    {
        public string name;           // label (e.g. "1pt Balloon")
        public GameObject prefab;     // prefab reference
        public Color color;           // fixed color for this type
        public int scoreValue;        // points (+ve or -ve)
        public int weight;            // chance to spawn
    }

    public BalloonTypeData[] balloonTypes; // assign 5 elements in Inspector

    public float spawnInterval = 2f;
    public float minScale = 0.8f, maxScale = 1.2f;
    public float baseSpeed = 1f;

    private float timer = 0f;
    //b.balloonType = data.name; // assuming "data.name" = "1pt", "dark", "firstAid", etc.


    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnBalloon();
            timer = 0f;
        }
    }

    void SpawnBalloon()
{
    BalloonTypeData data = GetWeightedType();
    if (data == null)
    {
        Debug.LogError("No balloon type data found!");
        return;
    }

    GameObject balloon = Instantiate(data.prefab);

    // --- Calculate screen bounds ---
    Camera cam = Camera.main;
    float camHeight = 2f * cam.orthographicSize;
    float camWidth = camHeight * cam.aspect;

    // Spawn near bottom, slightly off-screen
    float spawnX = Random.Range(-camWidth / 2f + 0.5f, camWidth / 2f - 0.5f);
    float spawnY = -camHeight / 2f - 0.5f;  // just below screen bottom

    balloon.transform.position = new Vector3(spawnX, spawnY, 0f);

    // --- Random scale ---
    float scale = Random.Range(minScale, maxScale);
    balloon.transform.localScale = new Vector3(scale, scale, 1f);

    // --- Apply fixed color ---
    SpriteRenderer sr = balloon.GetComponentInChildren<SpriteRenderer>();
    //if (sr != null)
        //sr.color = data.color;

    // --- Assign score ---
    Balloon b = balloon.GetComponent<Balloon>();
        if (b != null)
            b.scoreValue = data.scoreValue;
            b.balloonType = data.name;

    // --- Set upward speed ---
    BalloonMovement move = balloon.GetComponent<BalloonMovement>();
    if (move != null)
        move.speed = baseSpeed * Random.Range(0.9f, 1.1f);

    Debug.Log("Spawned " + data.name + " at " + balloon.transform.position);
}


    BalloonTypeData GetWeightedType()
    {
        int totalWeight = 0;
        foreach (var t in balloonTypes)
            totalWeight += t.weight;

        if (totalWeight == 0) return null;

        int randomValue = Random.Range(0, totalWeight);
        int sum = 0;

        foreach (var t in balloonTypes)
        {
            sum += t.weight;
            if (randomValue < sum)
                return t;
        }

        return balloonTypes[0];
    }
}

