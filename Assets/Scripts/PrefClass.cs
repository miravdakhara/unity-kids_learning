using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PrefClass
{ 
    public static void setIntValue(string key,int level)
    {
        PlayerPrefs.SetInt(key, level);
    }

    public static int GetIntValue(string key,int defaultValue)
    {
        if (PlayerPrefs.HasKey(key))
        {
            return PlayerPrefs.GetInt(key);
        }
        return defaultValue;
    }
}
