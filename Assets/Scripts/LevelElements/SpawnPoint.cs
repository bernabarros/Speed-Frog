using UnityEngine;

public class SpawnPoint : MonoBehaviour
{
    [SerializeField] private GameObject _lightSource;
    private void OnTriggerEnter2D(Collider2D other)
    {
        ICheckpointActivator activator =
            other.GetComponentInParent<ICheckpointActivator>();

        if (activator != null)
        {
            activator.ActivateCheckpoint(gameObject);
        }
    }

    public GameObject GetLightSource()
    {
        return _lightSource;
    }
}
