using System;

[Serializable]
public class SaveData
{
    // Значения по умолчанию для нового игрока:
    // они же сработают при первом запуске, когда файла ещё нет
    public float meeterPoints_Mantissa = 0f;
    public int meeterPoints_Exponent = 0;

    public float entropyPoints_Mantissa = 0f;
    public int entropyPoints_Exponent = 0;

    public int redDwarfs = 0;
    public int yellowDwarfs = 0;
    public int blueGigants = 0;
    public int redGigants = 0;
    public int neutronStars = 0;
    public int blackHoles = 0;
}
