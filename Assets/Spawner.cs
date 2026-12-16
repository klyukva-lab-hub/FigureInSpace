using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject pipePrefab;
    public float spawnInterval = 2f;
    public float minX = -2.5f;
    public float minY = -2.5f;

    private float _timer;

    void Update()
    {
        _timer += Time.deltaTime;
        if (_timer >= spawnInterval)
        {
            _timer = 0f;
            float randomY = Random.Range(minX, minY);
            Vector3 pos = new Vector3(transform.position.x, randomY, 0f);
            Instantiate(pipePrefab, pos, Quaternion.identity);
        }
    }
}
