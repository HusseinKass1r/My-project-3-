using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject wallPrefab;
    public GameObject enemyPrefab;
    public float spawnInterval = 2.2f;
    public float gapRange = 2.5f;      // how far up/down the wall gap can move
    public float enemyRange = 4f;
    [Range(0f, 1f)] public float enemyChance = 0.6f;

    float timer;

    void Update()
    {
        if (!GameManager.Instance.IsPlaying) return;

        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            timer = 0f;
            float gapY = Random.Range(-gapRange, gapRange);
            Instantiate(wallPrefab, new Vector3(transform.position.x, gapY, 0f), Quaternion.identity);

            // Enemies spawn halfway between walls so they never sit inside one
            if (Random.value < enemyChance)
            {
                float halfSpacing = 3f * spawnInterval * 0.5f; // speed * interval / 2
                float y = Random.Range(-enemyRange, enemyRange);
                Instantiate(enemyPrefab, new Vector3(transform.position.x + halfSpacing, y, 0f), Quaternion.identity);
            }
        }
    }
}