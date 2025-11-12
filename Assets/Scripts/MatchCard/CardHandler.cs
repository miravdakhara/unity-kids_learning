using BBG;
using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class CardHandler : MonoBehaviour
{
    public float flipDuration = 0.5f;

    private bool isFlipped = false;

    public GameObject cardfClickEffect;

    MatchCardHandler matchCardHandler;

    private void Awake()
    {
        matchCardHandler = FindObjectOfType<MatchCardHandler>();
    }

    private void OnMouseDown()
    {
        if (EventSystem.current.IsPointerOverGameObject()) return;

        if (matchCardHandler.isFliping || isFlipped)
            return;
        matchCardHandler.isFliping = true;
        GameObject backSide = transform.GetChild(0).gameObject;
        GameObject frontSide = transform.GetChild(1).gameObject;
        SoundManager.Instance.Play("card_open");
        transform.DORotate(new Vector3(0f, 90f, 0f), flipDuration / 2, RotateMode.FastBeyond360)
          .SetEase(Ease.InOutQuad)
          .OnComplete(() =>
          {
              frontSide.SetActive(isFlipped);
              backSide.SetActive(!isFlipped);
              backSide.transform.localScale = new Vector3(-1f, 1f, 1f);

              transform.DORotate(new Vector3(0f, 180f, 0f), flipDuration / 2, RotateMode.FastBeyond360)
                  .SetEase(Ease.InOutQuad)
                  .OnComplete(() =>
                  {
                      matchCardHandler.isFliping = false;
                      isFlipped = !isFlipped;
                      transform.eulerAngles = new Vector3(0f, isFlipped ? 180f : 0f, 0f);
                      matchCardHandler.CheckGameStatus(gameObject);
                  });
          });
    }

    public void ReverseCardRotation(GameObject moveObject)
    {
        GameObject backSide = moveObject.transform.GetChild(0).gameObject;
        GameObject frontSide = moveObject.transform.GetChild(1).gameObject;

        transform.DORotate(new Vector3(0f, 90f, 0f), flipDuration / 2, RotateMode.FastBeyond360)
                .SetEase(Ease.InOutQuad)
                .OnComplete(() =>
                {
                    frontSide.transform.localScale = new Vector3(1f, 1f, 1f);

                    // Swap visibility of sides at halfway point
                    frontSide.SetActive(true);
                    backSide.SetActive(false);

                    // Continue rotation to 0 degrees to complete the reverse flip
                    transform.DORotate(new Vector3(0f, 0f, 0f), flipDuration / 2, RotateMode.FastBeyond360)
                        .SetEase(Ease.InOutQuad)
                        .OnComplete(() =>
                        {
                            isFlipped = false; // Update card state
                        });
                });
    }

    public bool GetFlipValue()
    {
        return isFlipped;
    }
}
