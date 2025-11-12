using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ExitPanelHandler : MonoBehaviour
{
    GameManager gameManager;

    public GameObject HomePanel;

    private void Awake()
    {
        gameManager = FindObjectOfType<GameManager>();
    }

    public void ClickOnYesExit()
    {
        if (HomePanel.activeSelf)
        {
            Application.Quit();
        }
        else
        {
            gameManager.LoadNextPanel("HomePanel");
        }
    }

    public void ClickOnNoExit()
    {
        gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        DisableChildInteractions();
    }

    private void OnDisable()
    {
        EnableChildInteractions();
    }

    public void DisableChildInteractions()
    {
        Collider2D[] all2DColliders = FindObjectsOfType<Collider2D>();
        foreach (Collider2D collider in all2DColliders)
        {
            collider.enabled = false;
        }

        Collider[] all3DColliders = FindObjectsOfType<Collider>();
        foreach (Collider collider in all3DColliders)
        {
            collider.enabled = false;
        }
    }

    // Enable interactions (colliders) of all child objects recursively
    public void EnableChildInteractions()
    {
        Collider2D[] all2DColliders = FindObjectsOfType<Collider2D>();
        foreach (Collider2D collider in all2DColliders)
        {
            collider.enabled = true;
        }

        Collider[] all3DColliders = FindObjectsOfType<Collider>();
        foreach (Collider collider in all3DColliders)
        {
            collider.enabled = true;
        }
    }

}
