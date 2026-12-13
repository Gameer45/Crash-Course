using System;
using UnityEngine;

[AttributeUsage(AttributeTargets.Field)]
public class CustomVector : PropertyAttribute
{
    public string[] AxisNames { get; }
    public bool ShowFoldout { get; }

    public CustomVector(string xName, string yName, string zName = "z", string wName = "w", bool showFoldout = false)
    {
        AxisNames = new []{ xName, yName, zName, wName };
        ShowFoldout = showFoldout;
    }
}
