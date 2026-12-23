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

            total += new BigNumber(configs[i].baseRate, 0) * owned;
        }

        return total; // позже: * мета-множитель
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
        Debug.Log("Покупка");
        return true;
    }
}
