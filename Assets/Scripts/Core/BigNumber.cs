using System;
using System.Runtime.CompilerServices;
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

    public string ToDisplayString()
    {
        // Ноль
        if (mantissa == 0f) return "0";

        // До 1e9 — обычное число
        if (exponent < 9)
        {
            double value = mantissa * Math.Pow(10, exponent);
            return value.ToString("N0"); // "999,999,999"
        }

        // От 1e9 — экспонента
        return $"{mantissa:F2}e{exponent}"; // "1.00e9"
    }

    public static BigNumber operator *(BigNumber a, float b)
    {
        return new BigNumber(a.mantissa * b, a.exponent);
    }
}