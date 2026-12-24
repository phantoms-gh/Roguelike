using UnityEngine;

public class ExitScript : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Generating.Instance.OnExitEntered();
            Destroy(gameObject);
        }
    }
}