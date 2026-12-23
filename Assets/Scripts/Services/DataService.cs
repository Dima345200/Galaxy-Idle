using UnityEngine;

[DefaultExecutionOrder(-250)]
public class DataService : MonoBehaviour
{
    public static DataService Instance { get; private set; }

    // Весь прогресс живёт здесь.
    public DataStorage data = new();

    public BigNumber MatterPoints => data.matterPoints;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        bool result = SaveService.Instance.LoadInto();

        if (!result)
        {
            data.matterPoints = new BigNumber(1f, 0);
        }
    }

    public void AddMatterPoints(float m, int e)
    {
        data.matterPoints += new BigNumber(m, e);
    }

    public void AddOwned(int index, int amount) => data.ownedCounts[index] += amount;

    public bool TrySubtractMatterPoints(float m, int e)
    {
        BigNumber cost = new BigNumber(m, e);
        if (!IsGreaterOrEqual(data.matterPoints, cost)) return false;
        data.matterPoints -= cost;
        return true;
    }

    private static bool IsGreaterOrEqual(BigNumber a, BigNumber b)
    {
        if (a.exponent != b.exponent) return a.exponent > b.exponent;
        return a.mantissa >= b.mantissa;
    }
}
