using UnityEngine;

[DefaultExecutionOrder(-200)]
public class TimeService : MonoBehaviour
{
    public static TimeService Instance { get; private set; }

    public double RealDeltaTime { get; private set; }
    public double GameDeltaTime { get; private set; }
    public double GameTime { get; private set; }

    public double GameTimeScale { get; set; } = 1.0;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Update()
    {
        RealDeltaTime = Time.deltaTime;
        GameDeltaTime = RealDeltaTime * GameTimeScale;
        GameTime += GameDeltaTime;
    }
}
