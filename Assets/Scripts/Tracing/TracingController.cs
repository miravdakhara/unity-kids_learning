using BBG;
using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TracingController : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    [Header("Paths")]
    public List<GameObject> pathList;
    public GameObject guideImage;

    [Header("Ponter")]
    public GameObject pointer;
    private GameObject handPointer;

    private string tagName = "";
    private int currentPath = 0;

    private Image fillImage;
    private Transform numberPath;
    private bool isDragging = false;

    private Coroutine guideCoroutine;

    ABCLetters lettersList;
    NumberLetters numbersList;

    void Awake()
    {
        lettersList = FindObjectOfType<ABCLetters>();
        numbersList = FindObjectOfType<NumberLetters>();
    }

    private void Start()
    {
        LoadNextAnimation();
        StartClickEnable(true);
    }

    private void StartClickEnable(bool isFirstTime)
    {
        for (int i = 0; i < pathList.Count; i++)
        {
            if (i != currentPath)
            {
                pathList[i].transform.Find("Start").gameObject.SetActive(false);
                if (isFirstTime)
                    pathList[i].transform.GetChild(0).gameObject.SetActive(false);
            }
            else
            {
                pathList[i].transform.Find("Start").gameObject.SetActive(true);
                pathList[i].transform.GetChild(0).gameObject.SetActive(true);
            }
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (pathList[currentPath] != null)
        {
            guideImage.SetActive(false);
            tagName = eventData.pointerCurrentRaycast.gameObject.tag;
            isDragging = true;
            fillImage = pathList[currentPath].transform.GetChild(0).GetComponent<Image>();
            fillImage.color = HexToColor("#1CC01D");
            numberPath = pathList[currentPath].transform.GetChild(1);
            if (handPointer != null)
            {
                Destroy(handPointer);
            }
            handPointer = Instantiate(pointer, eventData.position, Quaternion.identity);
            handPointer.transform.SetParent(gameObject.transform);
        }
    }

    public static Color HexToColor(string hex)
    {
        Color color;
        if (ColorUtility.TryParseHtmlString(hex, out color))
        {
            return color;
        }
        else
        {
            Debug.LogError("Invalid hex code format!");
            return Color.white; // default to white if invalid
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (handPointer != null && isDragging)
        {
            handPointer.transform.position = eventData.position;
        }
        if (tagName.Equals("Start") && isDragging)
        {
            UpdateFillAmount(eventData);
        }
    }

    private void UpdateFillAmount(PointerEventData eventData)
    {
        Vector2 localPoint;
        RectTransform rectTransform = fillImage.GetComponent<RectTransform>();
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, eventData.position, eventData.pressEventCamera, out localPoint))
        {
            float normalizedX = Mathf.InverseLerp(rectTransform.rect.xMin, rectTransform.rect.xMax, localPoint.x);
            float normalizedY = Mathf.InverseLerp(rectTransform.rect.yMin, rectTransform.rect.yMax, localPoint.y);

            if (fillImage.fillMethod == Image.FillMethod.Horizontal)
            {
                if (fillImage.fillOrigin == 0)
                {
                    fillImage.fillAmount = normalizedX;
                }
                else
                {
                    fillImage.fillAmount = 1 - normalizedX;
                }
            }
            else if (fillImage.fillMethod == Image.FillMethod.Vertical)
            {
                if (fillImage.fillOrigin == 0)
                {
                    fillImage.fillAmount = normalizedY;
                }
                else
                {
                    fillImage.fillAmount = 1 - normalizedY;
                }
            }
            else if (fillImage.fillMethod == Image.FillMethod.Radial360)
            {
                float angle = Mathf.Atan2(localPoint.y, localPoint.x) * Mathf.Rad2Deg;
                angle = (angle + 360) % 360;
                switch (fillImage.fillOrigin)
                {
                    case 0: // Bottom
                        angle = (angle + 90) % 360;
                        break;
                    case 1: // Right
                        angle = (angle + 0) % 360;
                        break;
                    case 2: // Top
                        angle = (angle + 270) % 360;
                        break;
                    case 3: // Left
                        angle = (angle + 180) % 360;
                        break;
                }
                if (fillImage.fillClockwise)
                {
                    fillImage.fillAmount = 1 - (angle / 360f);
                }
                else
                {
                    fillImage.fillAmount = angle / 360f;
                }
            }
            else if(fillImage.fillMethod == Image.FillMethod.Radial90)
            {
                float angle = Mathf.Atan2(localPoint.y, localPoint.x) * Mathf.Rad2Deg;
                angle = (angle + 360) % 360; // Normalize angle to [0, 360)

                float fillAmount = 0f;

                switch (fillImage.fillOrigin)
                {
                    case 0: // Bottom Left
                        if (angle >= 0 && angle <= 90)
                        {
                            fillAmount = angle / 90f;
                        }
                        break;
                    case 1: // Top Left
                        if (angle >= 270 && angle <= 360)
                        {
                            fillAmount = (angle - 270) / 90f;
                        }
                        break;
                    case 2: // Top Right
                        if (angle >= 180 && angle <= 270)
                        {
                            fillAmount = (angle - 180) / 90f;
                        }
                        break;
                    case 3: // Bottom Right
                        if (angle >= 90 && angle <= 180)
                        {
                            fillAmount = (angle - 90) / 90f;
                        }
                        break;
                }
                if (fillImage.fillClockwise)
                {
                    fillImage.fillAmount = 1 - fillAmount;
                }
                else
                {
                    fillImage.fillAmount = fillAmount;
                }
            }else if (fillImage.fillMethod == Image.FillMethod.Radial180)
            {
                float fillAmount = 0f;

                float angle = Mathf.Atan2(localPoint.y, localPoint.x) * Mathf.Rad2Deg;
                angle = (angle + 360) % 360;

                switch (fillImage.fillOrigin)
                {
                    case 0: // Bottom
                        fillAmount = Mathf.InverseLerp(0, 180, angle);
                        break;
                    case 1: // Left
                        fillAmount = Mathf.InverseLerp(90, 270, angle);
                        break;
                    case 2: // Top
                        fillAmount = Mathf.InverseLerp(180, 360, angle);
                        break;
                    case 3: // Right
                        fillAmount = Mathf.InverseLerp(270, 450, angle);
                        break;
                }
                if (fillImage.fillClockwise)
                {
                    fillImage.fillAmount = 1 - fillAmount;
                }
                else
                {
                    fillImage.fillAmount = fillAmount;
                }
            }
            if (fillImage.fillAmount > 0.8f)
            {
                OnPointerUp(eventData);
            }
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (isDragging)
        {
            isDragging = false;
            StartCoroutine(SmoothFillToZero());
            if (handPointer != null)
            {
                Destroy(handPointer);
            }
        }
    }

    private IEnumerator SmoothFillToZero()
    {
        if (fillImage.fillAmount <= 0.8f)
        {
            while (fillImage.fillAmount > 0)
            {
                fillImage.fillAmount -= 1f * Time.deltaTime;
                fillImage.fillAmount = Mathf.Max(fillImage.fillAmount, 0);
                yield return null;
            }
            LoadNextAnimation();
        }
        else
        {
            while (fillImage.fillAmount < 1)
            {
                fillImage.fillAmount += 1f * Time.deltaTime;
                fillImage.fillAmount = Mathf.Min(fillImage.fillAmount, 1);
                yield return null;
            }
            LoadNextPath();
        }
        tagName = "";
    }

    private void LoadNextAnimation()
    {
        if (guideCoroutine != null)
        {
            StopCoroutine(guideCoroutine);
            guideCoroutine = null;
        }

        if (currentPath < pathList.Count)
        {
            string parent = pathList[currentPath].transform.Find("Path").gameObject.name;

            Transform[] allTransform = pathList[currentPath].transform.Find("Path").GetComponentsInChildren<Transform>();

            Transform[] points = new Transform[allTransform.Length - 1];

            int index = 0;
            foreach (Transform childTransform in allTransform)
            {
                if (!childTransform.gameObject.name.Equals(parent))
                {
                    points[index] = childTransform;
                    index++;
                }
            }
            if (points.Length > 0)
            {
                guideImage = transform.GetChild(1).gameObject;
                guideImage.transform.position = points[0].transform.position;
                guideCoroutine = StartCoroutine(MoveToPoints(points));
                guideImage.SetActive(true);
            }
        }
        else
        {
            guideImage.SetActive(false);
        }
    }

    private IEnumerator MoveToPoints(Transform[] imagePoints)
    {
        int currentTargetIndex = 0;

        while (true && currentTargetIndex < imagePoints.Length)
        {
            Vector3 targetPosition = imagePoints[currentTargetIndex].transform.localPosition;

            while (Vector3.Distance(guideImage.transform.localPosition, targetPosition) > 0.1f)
            {
                guideImage.transform.localPosition = Vector3.MoveTowards(guideImage.transform.localPosition, targetPosition, 100f * Time.deltaTime);
                yield return null;
            }

            currentTargetIndex = (currentTargetIndex + 1);

            yield return new WaitForSeconds(0.1f);
        }
    }

    private void LoadNextPath()
    {
        numberPath.gameObject.SetActive(false);
        currentPath++;
        if (currentPath < pathList.Count)
        {
            SoundManager.Instance.Play("trace_complete");
            StartClickEnable(false);
            LoadNextAnimation();
        }
        else
        {
            LoadNextAnimation();
            if (lettersList != null)
            {
                lettersList.ActivateButtons(true);
                lettersList.PlayFinishSound();
                lettersList.StartGameOverEffect();
            }
            if (numbersList != null)
            {
                numbersList.ActivateButtons(true);
                numbersList.PlayFinishSound();
                numbersList.StartGameOverEffect();
            }
            ObjectAnimationComplete();
        }
    }

    private void ObjectAnimationComplete()
    {
        float fadeInDuration = 0.3f;
        float fadeOutDuration = 0.5f;
        float delayBetweenFades = 0f;

        CanvasGroup canvasGroup = GetComponent<CanvasGroup>();

        canvasGroup.DOFade(0.3f, fadeInDuration);
        transform.DOScale(Vector3.zero, fadeInDuration).OnComplete(() =>
        {
            // After fading in and scaling up, wait and then fade out and scale down
            DOVirtual.DelayedCall(delayBetweenFades, () =>
            {
                canvasGroup.DOFade(1f, fadeOutDuration);
                transform.DOScale(Vector3.one, fadeOutDuration);
            });
        });
    }

    private void OnDisable()
    {
        if (lettersList != null)
        {
            lettersList.DestroyGameOverEffect();
        }
        if (numbersList != null)
        {
            numbersList.DestroyGameOverEffect();
        }
    }

}
