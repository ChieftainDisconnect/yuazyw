// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
﻿namespace ECommons.MathHelpers;

public static class Bitmask
{
    public static bool IsBitSet(ulong b, int pos)
    {
        return (b & (1UL << pos)) != 0;
    }

    public static void SetBit(ref ulong b, int pos)
    {
        b |= 1UL << pos;
    }

    public static void ResetBit(ref ulong b, int pos)
    {
        b &= ~(1UL << pos);
    }

    public static bool IsBitSet(byte b, int pos)
    {
        return (b & (1 << pos)) != 0;
    }

    public static bool IsBitSet(short b, int pos)
    {
        return (b & (1 << pos)) != 0;
    }
}
