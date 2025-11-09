using UnityEngine;

public class PlayerLossWatcher : MonoBehaviour
{
    public float minScaleToLose = 0.6f;

    void Update()
    {
        if (GameState.I == null || GameState.I.Current != GameState.State.Playing) return;

        float s = transform.localScale.x;
        if (s <= minScaleToLose + 0.0001f)
            GameState.I.Lose();
    }
}
