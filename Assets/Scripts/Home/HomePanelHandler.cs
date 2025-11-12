using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HomePanelHandler : MonoBehaviour
{
    public List<GameObject> list;
    public float popupDuration = 0.7f;
    public float delayBetweenPopups = 0.2f;

    private void OnEnable()
    {
        StartCoroutine(AnimatePopups());
    }

    private void Update()
    {
        BackListner();
    }

    private IEnumerator AnimatePopups()
    {
        foreach (GameObject go in list)
        {
            go.transform.localScale = Vector3.zero;
        }
        foreach (GameObject go in list)
        {
            go.transform.DOScale(1f, popupDuration).SetEase(Ease.OutFlash);
            yield return new WaitForSeconds(0.25f);
        }
    }

    public void BackListner()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            HandleBackButton();
        }
    }

    void HandleBackButton()
    {
       DOTween.KillAll();
       Application.Quit();
    }
}
