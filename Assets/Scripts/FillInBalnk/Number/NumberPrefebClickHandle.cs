using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class NumberPrefebClickHandle : MonoBehaviour
{
    private int pos;

    FillInBalnkNumberHandler letterHandler;

    private void Awake()
    {
        letterHandler = FindObjectOfType<FillInBalnkNumberHandler>();
    }

    private void OnMouseDown()
    {
        if (EventSystem.current.IsPointerOverGameObject()) return;
        transform.DOScale(Vector3.one * 0.8f, 0.2f).SetEase(Ease.InBack).OnComplete(() =>                        
        {
            transform.DOScale(Vector3.one, 0.2f); 
        });
        if(letterHandler.isGameOver()) return;
        if (letterHandler.GetBlankCharPos() == pos)
        {
            letterHandler.GameOver(gameObject);
        }
        else
        {
            letterHandler.Wrong(gameObject);
        }
    }

    public void SetPos(int pos)
    {
        this.pos = pos;
    }

    public int GetPos() {  return this.pos; }
}
