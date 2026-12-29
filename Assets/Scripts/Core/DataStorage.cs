using System;

[Serializable]
public class DataStorage
{
    public BigNumber matterPoints = new(0f, 0);

    public BigNumber entropyPoints = new(0f, 0);

    public int[] ownedCounts = new int[6];
    public int GetOwnedCount(int index) => ownedCounts[index];

    public int expansionCount = 0;
    public int bigBangCount = 0;

    // Время
    public double leftTime;

    // Настройки
    public float saveInterval = 5f;
}
