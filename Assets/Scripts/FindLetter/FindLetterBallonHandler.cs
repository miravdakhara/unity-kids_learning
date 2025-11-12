using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.EventSystems;
using BBG;

public class FindLetterBallonHandler : MonoBehaviour
{
    public int ballonPos = 0;

    FindLetterHandler ballonHandler;

    private void Awake()
    {
        ballonHandler = FindObjectOfType<FindLetterHandler>();
    }

    public void SetSprite(Sprite sprite)
    {
        transform.GetComponent<SpriteRenderer>().sprite = sprite;
    }

    public void SetBallonPos(int pos)
    {
        ballonPos = pos;
    }

    public int GetBallonPos()
    {
        return ballonPos;
    }

    private void OnMouseDown()
    {
        if (ballonPos == ballonHandler.GetSelectedPos())
        {
            ballonHandler.GameOver(gameObject);
        }
        else
        {
            SoundManager.Instance.Play("wrong");
            Vector3 pos = transform.position;
            transform?.DOShakePosition(0.3f,new Vector3(0.1f, 0.1f, 0.1f),10,90f).SetEase(Ease.InOutSine).OnComplete(() =>
            {
                transform.position = pos;
            });
        }
    }
}
