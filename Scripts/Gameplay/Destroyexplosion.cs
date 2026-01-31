using UnityEngine;

public class Destroyexplosion : MonoBehaviour
{
    public float lifetime = 0.5f;

    private void Start()
    {
        Destroy(gameObject, lifetime);
    }
}
