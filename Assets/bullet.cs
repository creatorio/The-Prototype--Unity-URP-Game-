using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float lifeTime = 6f;

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    void OnCollisionEnter(Collision collision)
    {
        Destroy(gameObject, 1f);
    }
}
