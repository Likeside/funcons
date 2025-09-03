using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class FlappyBirdClient : MonoBehaviour
{
    static FlappyBirdClient _instance;
    public static FlappyBirdClient Instance {
        get {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<FlappyBirdClient>();
            }
            return _instance;
        }
    }
    
    [SerializeField] Rigidbody2D playerRb;
    [SerializeField] GameObject columnPrefab;
    [SerializeField] Transform columnSpawnT;
    
    [Header("Values")]
    float lastSpawnTime;
    [SerializeField] float spawnDelay;
    [SerializeField] float speedMult;
    public List<GameObject> columns = new();
    [SerializeField] float minColumnY;
    [SerializeField] float maxColumnY;
    public float minColumnX;

    [Header("Stats")]
    public float columnSpeed;

    [Header("Scores")]
    [SerializeField] int score;
    [SerializeField] int deaths;
    [SerializeField] TextMeshProUGUI scoreText;

    void FixedUpdate()
    {
        if (Time.time > lastSpawnTime + spawnDelay)
        {
            lastSpawnTime = Time.time;

            GameObject newColumn = Instantiate(columnPrefab, columnSpawnT);
            newColumn.transform.SetPositionY(Random.Range(minColumnY, maxColumnY));
            columns.Add(newColumn);
        }
    }

    public void AddScore()
    {
        score++;
        scoreText.text = score.ToString();
    }

    public void AddDeath(GameObject goToDestroy)
    {
        deaths++;

        if (goToDestroy != null) Destroy(goToDestroy.gameObject);
    }
}
