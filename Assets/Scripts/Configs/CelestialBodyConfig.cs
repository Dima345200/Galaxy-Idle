using UnityEngine;

[CreateAssetMenu(menuName = "Idle/CelestialBodyConfig")]
public class CelestialBodyConfig : ScriptableObject
{
    public CelestialBodyType type;
    public float baseRate;        // MP/сек за штуку
    public float basePrice;       // стартовая цена
    public float growthRate;      // коэффициент роста цены
    public float incomeGrowth;
    public int unlockThreshold;   // сколько предыдущих нужно для разблокировки
}