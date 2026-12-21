using UnityEngine;

// UiSkin.Bump: düğme %90'a iner, 0,15 saniyede eski boyuna döner. Oyun duraklasa da çalışır.
public sealed class Pressable : MonoBehaviour
{
    private const float Duration = 0.15f;
    private float startedAt = -1;

    public void Play() => startedAt = Time.unscaledTime;

    private void Update()
    {
        if (startedAt < 0) return;
        float t = (Time.unscaledTime - startedAt) / Duration;
        if (t >= 1)
        {
            transform.localScale = Vector3.one;
            startedAt = -1;
            return;
        }
        transform.localScale = Vector3.one * Mathf.Lerp(0.9f, 1f, t);
    }
}
