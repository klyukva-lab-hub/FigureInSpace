using UnityEngine;

public class Pipe : MonoBehaviour
{
    public float moveSpeed = 2f;
    private float _destroyBoundary;

    void Start()
    {
        _destroyBoundary = Camera.main.ScreenToWorldPoint(Vector3.zero).x - 1f;
    }

    void Update()
    {
        transform.Translate(Vector3.left * moveSpeed *  Time.deltaTime);
        if (transform.position.x < _destroyBoundary)
            Destroy(gameObject);
    }

}
