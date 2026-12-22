using UnityEngine;

public class TimeService : MonoBehaviour
{
    public static TimeService Instance { get; private set; }

    // Реальное время (не зависит от ускорений)
    public double RealDeltaTime { get; private set; }
    public double RealTime { get; private set; } // секунды с начала сессии

    // Игровое время (с учётом ускорений)
    public double GameDeltaTime { get; private set; }
    public double GameTime { get; private set; }

    // Множитель игрового времени (1 = обычная скорость)
    public double GameTimeScale { get; set; } = 1.0;

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Update()
    {
        RealDeltaTime = Time.deltaTime;
        RealTime += RealDeltaTime;

        GameDeltaTime = RealDeltaTime * GameTimeScale;
        GameTime += GameDeltaTime;
    }
}
