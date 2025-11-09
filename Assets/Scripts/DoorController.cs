using UnityEngine;

public class DoorController : MonoBehaviour
{
    public Transform wing01Low;
    public float openAngleY = -90f;
    public float openSpeed = 360f;
    public float autoOpenDistance = 5f;
    public Transform player;

    bool opening;
    Quaternion targetRot;

    void Start()
    {
        if (wing01Low)
            targetRot = Quaternion.Euler(wing01Low.localEulerAngles.x, openAngleY, wing01Low.localEulerAngles.z);

        if (!player)
        {
            var p = GameObject.FindWithTag("Player");
            if (p) player = p.transform;
        }
    }

    void Update()
    {
        if (!wing01Low || !player) return;
        if (!opening && Vector3.Distance(player.position, transform.position) <= autoOpenDistance)
            opening = true;

        if (opening)
            wing01Low.localRotation = Quaternion.RotateTowards(wing01Low.localRotation, targetRot, openSpeed * Time.deltaTime);
    }

    void OnTriggerEnter(Collider other)
    {
        if (GameState.I == null || GameState.I.Current != GameState.State.Playing) return;
        if (other.transform == player)
            GameState.I.Win();
    }
}
