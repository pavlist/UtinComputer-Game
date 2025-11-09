using UnityEngine;
using System.Collections;

public class EnemyMarker : MonoBehaviour {}

public class EnemyFadeAndDestroy : MonoBehaviour
{
    [Tooltip("Скільки триває згасання, сек.")]
    public float fadeTime = 0.35f;
    [Tooltip("Колір-ціль під час зараження.")]
    public Color targetColor = new Color(1f, 0.85f, 0.1f, 0f); 

    bool running;

    public void PlayAndDestroy()
    {
        if (!running) StartCoroutine(Fade());
    }

    IEnumerator Fade()
    {
        running = true;
        var r = GetComponentInChildren<Renderer>();
        if (!r) { Destroy(gameObject); yield break; }

       
        var mat = r.material;
        Color start = mat.color;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / fadeTime;
            mat.color = Color.Lerp(start, targetColor, t);
            yield return null;
        }
        Destroy(gameObject); 
    }
}