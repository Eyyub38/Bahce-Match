using UnityEngine;

// İlerlemeyi cihazda saklar.
public sealed class PlayerPrefsStore : IKeyStore
{
    public int Get(string key, int fallback) => PlayerPrefs.GetInt(key, fallback);

    public void Set(string key, int value)
    {
        PlayerPrefs.SetInt(key, value);
        PlayerPrefs.Save();
    }
}
