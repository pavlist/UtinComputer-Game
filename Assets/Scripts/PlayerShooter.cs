using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooter : MonoBehaviour
{
    [Header("Refs")]
    public GameObject bulletPrefab;
    public Transform targetMarker;

    [Header("Tuning")]
    public float launchSpeed = 22f;
    public float holdGrowRate = 0.7f;
    public float spawnForwardOffset = 0.6f;

    [Header("Sizes")]
    public float playerMinScale = 0.6f;
    public float bulletMinScale = 0.4f;
    public float bulletMaxScale = 2.4f;

    bool isCharging;
    Transform current;
    Rigidbody currentRb;
    Collider playerCol;

    float playerBaseScale;

    void Awake()
    {
        playerCol = GetComponent<Collider>();
        playerBaseScale = transform.localScale.x;
    }

    public void OnCharge(InputAction.CallbackContext ctx)
    {
        if (ctx.started)
        {
            current = Instantiate(bulletPrefab,
                        transform.position + transform.forward * spawnForwardOffset,
                        Quaternion.identity).transform;

            currentRb = current.GetComponent<Rigidbody>();
            if (currentRb) currentRb.isKinematic = true;

            var bulletCol = current.GetComponent<Collider>();
            if (playerCol && bulletCol)
                Physics.IgnoreCollision(bulletCol, playerCol, true);

            float start = Mathf.Min(bulletMinScale, Mathf.Max(0.1f, transform.localScale.x - 0.05f));
            current.localScale = Vector3.one * start;
            isCharging = true;
        }
        else if (ctx.canceled && current)
        {
            if (currentRb) currentRb.isKinematic = false;
            Vector3 dir = (targetMarker.position - current.position).normalized;
            if (currentRb) currentRb.linearVelocity = dir * launchSpeed;

            current = null;
            currentRb = null;
            isCharging = false;
        }
    }

    void Update()
    {
        if (!isCharging || !current) return;

        current.position = transform.position + transform.forward * spawnForwardOffset;

        float grow = holdGrowRate * Time.deltaTime;
        float b = current.localScale.x;
        float p = transform.localScale.x;

        float bNext = Mathf.Min(bulletMaxScale, b + grow);
        float delta = bNext - b;

        float pNext = Mathf.Max(playerMinScale, p - delta);
        if (Mathf.Approximately(pNext, p) && bNext > b)
        {
            bNext = b + Mathf.Max(0f, p - playerMinScale);
            delta = bNext - b;
            pNext = Mathf.Max(playerMinScale, p - delta);
        }

        current.localScale = Vector3.one * bNext;
        transform.localScale = new Vector3(pNext, pNext, pNext);
    }
}
