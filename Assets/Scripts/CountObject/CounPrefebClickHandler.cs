using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CounPrefebClickHandler : MonoBehaviour
{
    CountObjectHandler countObjectHandler;

    private void Awake()
    {
        countObjectHandler = FindObjectOfType<CountObjectHandler>();
    }

    private void OnMouseDown()
    {
        countObjectHandler.ClickOnItem(gameObject);
    }
}
