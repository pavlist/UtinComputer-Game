using UnityEngine;
using UnityEngine.AI;
using System.Collections.Generic;

public class DoorFormation : MonoBehaviour
{
    [SerializeField] List<Transform> slots = new();
    [SerializeField] float snapRadius = 3f;

    readonly Dictionary<EnemyBlocker, Transform> ownerToSlot = new();
    readonly HashSet<Transform> taken = new();

    public bool TryReserveNearest(EnemyBlocker who, Vector3 from, out Transform slot)
    {
        slot = null;
        float best = float.PositiveInfinity;
        foreach (var s in slots)
        {
            if (!s || taken.Contains(s)) continue;
            if (!NavMesh.SamplePosition(s.position, out _, 0.1f, NavMesh.AllAreas)) continue; // не на NavMesh
            float d = Vector3.SqrMagnitude(s.position - from);
            if (d < best) { best = d; slot = s; }
        }
        if (slot != null)
        {
            taken.Add(slot);
            ownerToSlot[who] = slot;
            return true;
        }
        return false;
    }

    public void Release(EnemyBlocker who)
    {
        if (ownerToSlot.TryGetValue(who, out var s))
        {
            taken.Remove(s);
            ownerToSlot.Remove(who);
        }
    }

#if UNITY_EDITOR
    [ContextMenu("Validate slots on NavMesh")]
    void ValidateSlots()
    {
        foreach (var s in slots)
        {
            if (!s) continue;
            if (NavMesh.SamplePosition(s.position, out var hit, snapRadius, NavMesh.AllAreas))
                s.position = hit.position;
            else
                Debug.LogWarning($"[DoorFormation] {s.name} NOT on NavMesh near {s.position}");
        }
    }
#endif
}