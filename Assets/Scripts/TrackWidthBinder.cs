using UnityEngine;
#if UNITY_AI_NAVIGATION
using Unity.AI.Navigation; 
#endif

public class TrackWidthBinder : MonoBehaviour
{
    [Header("Links")]
    public Transform playerSphere;  
    public Transform trackCube;     

    [Header("Scale mapping")]
    public float basePlayerScale = 1f;  
    public float baseTrackWidth = 3.5f; 
    public float minTrackWidth = 1.2f;  
    public float maxTrackWidth = 6.0f;   

#if UNITY_AI_NAVIGATION
    NavMeshSurface surface;             
#endif
    float lastAppliedWidth;

    void Awake()
    {
#if UNITY_AI_NAVIGATION
        surface = trackCube ? trackCube.GetComponent<NavMeshSurface>() : null;
#endif
        if (playerSphere) basePlayerScale = playerSphere.localScale.x;
        if (trackCube)    baseTrackWidth  = trackCube.localScale.x;
        lastAppliedWidth = baseTrackWidth;
    }

    void LateUpdate()
    {
        if (!playerSphere || !trackCube) return;

        float k = playerSphere.localScale.x / Mathf.Max(0.0001f, basePlayerScale);

        float newWidth = Mathf.Clamp(baseTrackWidth * k, minTrackWidth, maxTrackWidth);

        var s = trackCube.localScale;
        if (Mathf.Abs(s.x - newWidth) > 0.001f)
        {
            s.x = newWidth;
            trackCube.localScale = s;
            lastAppliedWidth = newWidth;

#if UNITY_AI_NAVIGATION
            if (surface) surface.BuildNavMesh(); 
#endif
        }
    }
}
