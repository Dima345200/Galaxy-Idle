using System;
using UnityEngine;

[Serializable]
public struct BigNumber
{
    public float mantissa;
    public int exponent;

    public BigNumber(float m, int e) { mantissa = m; exponent = e; Normalize(); }

    public void Normalize()
    {
        if (mantissa == 0f) { exponent = 0; return; }
        while (Mathf.Abs(mantissa) >= 10f) { mantissa /= 10f; exponent++; }
        while (Mathf.Abs(mantissa) < 1f) { mantissa *= 10f; exponent--; }
    }

    public static BigNumber operator +(BigNumber a, BigNumber b) 
    {
        if (a.mantissa == 0f) return b;
        if (b.mantissa == 0f) return a;

        if (a.exponent < b.exponent)
            (a, b) = (b, a);

        int diff = a.exponent - b.exponent;
        if (diff > 7) return a;

        float m = a.mantissa + b.mantissa / Mathf.Pow(10f, diff);
        return new BigNumber(m, a.exponent);
    }

    public static BigNumber operator -(BigNumber a, BigNumber b) 
    {
        if (b.mantissa == 0f) return a;
        if (a.mantissa == 0f) return new BigNumber(-b.mantissa, b.exponent);

        if (a.exponent < b.exponent)
            (a, b) = (b, a);

        int diff = a.exponent - b.exponent;
        if (diff > 7) return a;

        float m = a.mantissa - b.mantissa / Mathf.Pow(10f, diff);
        return new BigNumber(m, a.exponent);
    }

    public static BigNumber operator *(BigNumber a, float b)
    {
        return new BigNumber(a.mantissa * b, a.exponent);
    }

    public static BigNumber operator *(BigNumber a, BigNumber b)
    {
        if (a.mantissa == 0f || b.mantissa == 0f)
            return new BigNumber(0f, 0);

        return new BigNumber(a.mantissa * b.mantissa, a.exponent + b.exponent);
    }

    public static BigNumber Pow(BigNumber baseValue, float exponent)
    {
        if (baseValue.mantissa == 0f) return new BigNumber(0f, 0);
        if (exponent == 1f) return baseValue;

        double log10 = exponent * (Math.Log10(baseValue.mantissa) + baseValue.exponent);
        int exp = (int)Math.Floor(log10);
        float mant = (float)Math.Pow(10, log10 - exp);
        return new BigNumber(mant, exp);
    }

    public static BigNumber Pow(float baseValue, int exponent)
    {
        double log10 = exponent * Math.Log10(baseValue);
        int exp = (int)Math.Floor(log10);
        float mant = (float)Math.Pow(10, log10 - exp);
        return new BigNumber(mant, exp);
    }

    public static bool operator >=(BigNumber a, BigNumber b)
    {
        if (a.exponent != b.exponent) return a.exponent > b.exponent;
        return a.mantissa >= b.mantissa;
    }

    public static bool operator <=(BigNumber a, BigNumber b) => b >= a;

    public string ToDisplayString()
    {
        if (mantissa == 0f) return "0";

        if (exponent < 9)
        {
            double value = mantissa * Math.Pow(10, exponent);
            return (value.ToString("N0"));
        }

        return $"{mantissa:F2}e{exponent}";
    }
}