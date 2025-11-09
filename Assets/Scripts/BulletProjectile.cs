using UnityEngine;

[RequireComponent(typeof(Collider), typeof(Rigidbody))]
public class BulletProjectile : MonoBehaviour
{
    [Tooltip("Максимальний час існування кулі, сек.")]
    public float maxLifetime = 6f;

    bool _done;

    void OnEnable()
    {
        Destroy(gameObject, maxLifetime); 
    }

    void OnCollisionEnter(Collision collision)
    {
        if (_done) return;
        _done = true;

        Destroy(gameObject); 
    }
}