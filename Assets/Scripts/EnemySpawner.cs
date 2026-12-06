using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private float spawnInterval = 2f;
    [SerializeField] private float spawnMargin = 1f;
    [SerializeField] private float verticalMargin = 0.6f;

    private Camera mainCamera;
    private float timer = 0f;

    void Start()
    {
        mainCamera = Camera.main;
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnEnemy();
            timer = 0f;
        }
    }

    void SpawnEnemy()
    {
        float halfHeight = mainCamera.orthographicSize;
        float halfWidth = halfHeight * mainCamera.aspect;

        Vector3 center = mainCamera.transform.position;

        float x = center.x + halfWidth + spawnMargin;

        float y = Random.Range(
            center.y - halfHeight + verticalMargin,
            center.y + halfHeight - verticalMargin
        );

        Vector3 position = new Vector3(x, y, 0f);

        Instantiate(
            enemyPrefab,
            position,
            Quaternion.identity
        );
    }
}
