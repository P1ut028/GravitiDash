using UnityEngine;
using System.Collections;

public class ObstacleSpawner : MonoBehaviour
{
    private float baseSpeed = 4f;
    private float currentSpeed;
    private float speedIncreaseInterval = 5f;
    private float speedIncreaseAmount = 0.1f;
    private float spawnX = 8f;
    private float groundY = -2.5f;

    private float spawnTimer;
    private float nextSpawnTime;
    private float speedTimer;

    void Start()
    {
        currentSpeed = baseSpeed;
        nextSpawnTime = Random.Range(1.5f, 2.5f);
    }

    void Update()
    {
        if (GameManager.Instance.CurrentState != GameManager.GameState.Playing) return;

        spawnTimer += Time.deltaTime;
        speedTimer += Time.deltaTime;

        if (speedTimer >= speedIncreaseInterval)
        {
            speedTimer = 0f;
            currentSpeed += speedIncreaseAmount;
        }

        if (spawnTimer >= nextSpawnTime)
        {
            spawnTimer = 0f;
            nextSpawnTime = Random.Range(1.5f, 2.5f);
            SpawnObstacle();
        }
    }

    void SpawnObstacle()
    {
        bool isTall = Random.value > 0.5f;
        float height = isTall ? 1.4f : 0.8f;
        float width = 0.6f;

        GameObject obs = new GameObject("Obstacle");
        obs.tag = "Obstacle";

        SpriteRenderer sr = obs.AddComponent<SpriteRenderer>();
        sr.sprite = CreateSquareSprite();
        sr.color = Color.red;
        obs.transform.localScale = new Vector3(width, height, 1f);

        float yPos = groundY + height * 0.5f;
        obs.transform.position = new Vector3(spawnX, yPos, 0f);

        BoxCollider2D col = obs.AddComponent<BoxCollider2D>();
        col.isTrigger = true;

        Obstacle obsScript = obs.AddComponent<Obstacle>();
        obsScript.Init(currentSpeed);
    }

    Sprite CreateSquareSprite()
    {
        Texture2D tex = new Texture2D(1, 1);
        tex.SetPixel(0, 0, Color.white);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
    }
}