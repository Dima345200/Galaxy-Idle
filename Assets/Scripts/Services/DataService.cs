using UnityEngine;

public class DataService : MonoBehaviour
{
    public static DataService Instance { get; private set; }

    // Весь прогресс живёт здесь.
    public SaveData data = new();

    // ---------- Очки Материи ----------

    public void SetMeeterPoints(float m, int e)
    {
        data.meeterPoints_Mantissa = m;
        data.meeterPoints_Exponent = e;
        Normalize_MeeterPoints();
    }

    void Normalize_MeeterPoints()
    {
        if (data.meeterPoints_Mantissa == 0f) { data.meeterPoints_Exponent = 0; return; }
        while (Mathf.Abs(data.meeterPoints_Mantissa) >= 10f) { data.meeterPoints_Mantissa /= 10f; data.meeterPoints_Exponent++; }
        while (Mathf.Abs(data.meeterPoints_Mantissa) < 1f) { data.meeterPoints_Mantissa *= 10f; data.meeterPoints_Exponent--; }
    }

    // ---------- Очки Энтропии ----------

    public void SetEntropyPoints(float m, int e)
    {
        data.entropyPoints_Mantissa = m;
        data.entropyPoints_Exponent = e;
        Normalize_EntropyPoints();
    }

    void Normalize_EntropyPoints()
    {
        if (data.entropyPoints_Mantissa == 0f) { data.entropyPoints_Exponent = 0; return; }
        while (Mathf.Abs(data.entropyPoints_Mantissa) >= 10f) { data.entropyPoints_Mantissa /= 10f; data.entropyPoints_Exponent++; }
        while (Mathf.Abs(data.entropyPoints_Mantissa) < 1f) { data.entropyPoints_Mantissa *= 10f; data.entropyPoints_Exponent--; }
    }

    // ---------- Жизненный цикл ----------

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        SaveService.LoadInto(data);
    }
}
