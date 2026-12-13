using UnityEngine;
using System;

public static class PPExtension
{
    public static void SetVector3(string key, Vector3 value)
    {
        PlayerPrefs.SetFloat(key + "x", value.x);
        PlayerPrefs.SetFloat(key + "y", value.y);
        PlayerPrefs.SetFloat(key + "z", value.z);
    }

    public static void SetVector3(string key, float x, float y, float z)
    {
        PlayerPrefs.SetFloat(key + "x", x);
        PlayerPrefs.SetFloat(key + "y", y);
        PlayerPrefs.SetFloat(key + "z", z);
    }

    public static Vector3 GetVector3(string key)
    {
        float x = PlayerPrefs.GetFloat(key + "x", 0);
        float y = PlayerPrefs.GetFloat(key + "y", 0);
        float z = PlayerPrefs.GetFloat(key + "z", 0);
        return new Vector3(x, y, z);
    }

    public static void SetVector2(string key, Vector2 value)
    {
        PlayerPrefs.SetFloat(key + "x", value.x);
        PlayerPrefs.SetFloat(key + "y", value.y);
    }

    public static void SetVector2(string key, float x, float y)
    {
        PlayerPrefs.SetFloat(key + "x", x);
        PlayerPrefs.SetFloat(key + "y", y);
    }

    public static Vector2 GetVector2(string key)
    {
        float x = PlayerPrefs.GetFloat(key + "x", 0);
        float y = PlayerPrefs.GetFloat(key + "y", 0);
        return new Vector2(x, y);
    }

    public static void SetQuaternionEuler(string key, Vector3 value)
    {
        Quaternion euler = Quaternion.Euler(value);
        PlayerPrefs.SetFloat(key + "x", euler.x);
        PlayerPrefs.SetFloat(key + "y", euler.y);
        PlayerPrefs.SetFloat(key + "z", euler.z);
        PlayerPrefs.SetFloat(key + "w", euler.w);
    }

    public static void SetQuaternionEuler(string key, float x, float y, float z)
    {
        Quaternion euler = Quaternion.Euler(x, y, z);
        PlayerPrefs.SetFloat(key + "x", euler.x);
        PlayerPrefs.SetFloat(key + "y", euler.y);
        PlayerPrefs.SetFloat(key + "z", euler.z);
        PlayerPrefs.SetFloat(key + "w", euler.w);
    }

    public static Quaternion GetQuaternionEuler(string key)
    {
        float x = PlayerPrefs.GetFloat(key + "x", 0);
        float y = PlayerPrefs.GetFloat(key + "y", 0);
        float z = PlayerPrefs.GetFloat(key + "z", 0);
        float w = PlayerPrefs.GetFloat(key + "w", 0);
        return new Quaternion(x, y, z, w);
    }

    public static void SetBool(string key, bool value)
    {
        PlayerPrefs.SetInt(key, Convert.ToInt16(value));
    }

    public static bool GetBool(string key)
    {
        int convertedValue = PlayerPrefs.GetInt(key, 0);
        return convertedValue == 1;
    }
}
