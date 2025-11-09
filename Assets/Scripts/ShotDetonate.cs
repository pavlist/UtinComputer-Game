using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(Collider), typeof(Rigidbody))]
public class ShotDetonate : MonoBehaviour
{
    public LayerMask obstaclesMask;
    public float radiusK = 1.4f;
    public float maxLifetime = 6f;

    bool exploded;

    void OnEnable() => Destroy(gameObject, maxLifetime); 

    void OnCollisionEnter(Collision c)
    {
        if (exploded) return;
        exploded = true;

        float r = radiusK * transform.localScale.x;
        var hits = Physics.OverlapSphere(transform.position, r, obstaclesMask, QueryTriggerInteraction.Ignore); 

        var unique = new HashSet<GameObject>();
        foreach (var h in hits)
        {
            var marker = h.GetComponentInParent<EnemyMarker>();
            if (marker) unique.Add(marker.gameObject);
            else if (h.attachedRigidbody) unique.Add(h.attachedRigidbody.gameObject);
            else unique.Add(h.gameObject);
        }

        foreach (var go in unique)
        {
            var fx = go.GetComponent<EnemyFadeAndDestroy>();
            if (fx) fx.PlayAndDestroy(); else Destroy(go); 
        }

        Destroy(gameObject); 
    }
}