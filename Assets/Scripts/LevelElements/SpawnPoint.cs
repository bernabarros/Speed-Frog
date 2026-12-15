using UnityEngine;

public class SpawnPoint : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        ICheckpointActivator activator =
            other.GetComponentInParent<ICheckpointActivator>();

        if (activator != null)
        {
            activator.ActivateCheckpoint(gameObject);
        }
    }
}
