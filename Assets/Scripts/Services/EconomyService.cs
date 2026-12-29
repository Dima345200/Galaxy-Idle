using System;
using UnityEngine;

[DefaultExecutionOrder(-150)]
public class EconomyService : MonoBehaviour
{
    public static EconomyService Instance { get; private set; }

    [Header("Конфигурация тел (порядок = порядок разблокировки)")]
    public CelestialBodyConfig[] configs;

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
        BigNumber income = CalculateMPPerSecond() * (float)TimeService.Instance.GameDeltaTime;
        if (income.mantissa != 0f)
            DataService.Instance.AddMatterPoints(income.mantissa, income.exponent);
    }

    // ---------- Доход ----------

    public BigNumber CalculateMPPerSecond()
    {
        BigNumber total = new(0f, 0);
        var data = DataService.Instance.data;

        for (int i = 0; i < configs.Length; i++)
        {
            int owned = data.GetOwnedCount(i);
            if (owned == 0) continue;

            BigNumber rate = new BigNumber(configs[i].baseRate, 0) * owned;
            rate *= BigNumber.Pow(configs[i].incomeGrowth, owned);
            total += rate;
        }

        if (total.mantissa == 0f)
            return total;

        // max(total, 1.0)
        BigNumber baseIncome = total;
        if (baseIncome.exponent < 0 ||
            (baseIncome.exponent == 0 && baseIncome.mantissa < 1f))
        {
            baseIncome = new BigNumber(1f, 0);
        }

        float exponent = 1f
            + 0.1f * data.expansionCount
            + 0.5f * data.bigBangCount;

        return BigNumber.Pow(baseIncome, exponent);
    }

    // ---------- Цена ----------

    public BigNumber CalculatePrice(int typeIndex)
    {
        var cfg = configs[typeIndex];
        int owned = DataService.Instance.data.GetOwnedCount(typeIndex);

        double log10 = Math.Log10(cfg.basePrice) + owned * Math.Log10(cfg.growthRate);
        int exp = (int)Math.Floor(log10);
        float mant = (float)Math.Pow(10, log10 - exp);
        return new BigNumber(mant, exp);
    }

    // ---------- Разблокировка ----------

    public bool IsUnlocked(int typeIndex)
    {
        if (typeIndex == 0) return true;
        int prevOwned = DataService.Instance.data.GetOwnedCount(typeIndex - 1);
        return prevOwned >= configs[typeIndex].unlockThreshold;
    }

    // ---------- Покупка ----------

    public bool TryBuy(int typeIndex)
    {
        if (!IsUnlocked(typeIndex)) return false;

        BigNumber price = CalculatePrice(typeIndex);
        if (!DataService.Instance.TrySubtractMatterPoints(price.mantissa, price.exponent))
            return false;

        DataService.Instance.AddOwned(typeIndex, 1);
        return true;
    }

    // ---------- Пороги ----------

    public BigNumber GetExpansionThreshold()
    {
        // 1e5, 1e7, 1e9, 1e11, ...
        int exp = 5 + 2 * DataService.Instance.data.expansionCount;
        return new BigNumber(1f, exp);
    }

    public BigNumber GetBigBangThreshold()
    {
        // 1e30, 1e60, 1e90, ...
        int exp = 30 + 30 * DataService.Instance.data.bigBangCount;
        return new BigNumber(1f, exp);
    }

    // ---------- Расширение ----------

    public bool CanExpansion() =>
        DataService.Instance.MatterPoints >= GetExpansionThreshold();

    public bool CanBigBang() =>
        DataService.Instance.MatterPoints >= GetBigBangThreshold();

    public bool TryExpansion()
    {
        if (!CanExpansion()) return false;
        var data = DataService.Instance.data;
        data.expansionCount++;
        data.ownedCounts = new int[configs.Length];
        data.matterPoints = new BigNumber(1f, 0);
        SaveService.Instance.Save();
        return true;
    }

    public bool TryBigBang()
    {
        if (!CanBigBang()) return false;
        var data = DataService.Instance.data;
        data.bigBangCount++;
        data.expansionCount = 0;
        data.ownedCounts = new int[configs.Length];
        data.matterPoints = new BigNumber(1f, 0);
        SaveService.Instance.Save();
        return true;
    }
}
