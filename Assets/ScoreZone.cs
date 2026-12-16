using UnityEngine;

public class ScoreZone : MonoBehaviour
{
    private bool _scored;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (_scored) return;
        if (other.CompareTag("Player"))
        {
            _scored = true;
            Debug.Log("+1");
        }
    }
}
