using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class LoadingPanelHandler : MonoBehaviour
{
    public Image fillImage;

    private float fillSpeed = 0.2f;

    GameManager gameManager;

    private void Awake()
    {
        gameManager = FindObjectOfType<GameManager>();
    }

    private void Update()
    {
        fillImage.fillAmount += fillSpeed * Time.deltaTime;
        if (fillImage.fillAmount == 1)
        {
            gameManager.LoadNextPanel(gameManager.GetNextPanelName());
            fillImage.fillAmount = 0;
        }
    }

}
