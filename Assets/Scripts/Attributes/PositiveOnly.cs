using System;
using UnityEngine;

[AttributeUsage(AttributeTargets.Field)]
public class PositiveOnly : PropertyAttribute
{
    public bool IsDelayed { get; }

    public PositiveOnly(bool isDelayed = false)
    {
        IsDelayed = isDelayed;
    }
}
