using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Constants : MonoBehaviour
{
    public static String[] alphabetList = new String[] { "A", "B" ,"C","D","E","F","G","H","I","J","K","L","M","N","O","P","Q","R","S","T","U","V","W","X","Y","Z"};
    static int[] numbers = Enumerable.Range(1, 100).ToArray();
    public static string[] stringNumbers = numbers.Select(num => num.ToString()).ToArray();
  
    public static String selectedAlaphabet = "A";

    public static List<GameObject> selectedLetterList = new List<GameObject>();
    public static String tracingType = "A";
    public static int tracingNumber = 0;
}
