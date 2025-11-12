using BBG;
using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using Unity.Burst.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;

public class MatchLetterHandler : MonoBehaviour
{
    [Header("<---- Game Objects ---->")]
    public List<Sprite> bigAlphaberList;
    public List<Sprite> smallAlphaberList;
    public GameObject allObjectparent;
    public List<GameObject> topPositions;
    public List<GameObject> bottomPositions;
    public GameObject startPrefeb;
    public GameObject endPrefeb;
    public GameObject nextButton;
    public GameObject gameOverEffect;

    [Header("<---- UI Objects ---->")]
    public GameObject MatchLetterPanel;

    [Header("<---- Audio Clip ---->")]
    public List<AudioClip> letterAudioClip;

    private List<GameObject> allObjectList = new List<GameObject>();

    private LineRenderer lineRenderer;
    private bool isDrawing = false;

    private GameObject startLineObject;
    private GameObject gameOverEffectObject;

    private void OnEnable()
    {
        StartGame();
    }

    void StartGame()
    {
        SoundManager.Instance.Play("find_letter");
        MatchLetterPanel.SetActive(true);
        nextButton.SetActive(false);
        DestroyGameOverEffect();
        foreach (GameObject item in allObjectList)
        {
            Destroy(item);
        }
        allObjectList.Clear();
        allObjectList = new List<GameObject>();

        List<int> alreadyHave = new List<int>();

        foreach (GameObject item in topPositions)
        {
            GameObject createdObject = Instantiate(startPrefeb, item.transform.position, Quaternion.identity);
            createdObject.transform.SetParent(allObjectparent.transform);

            int randomValue = GetRandomAlphabet(bigAlphaberList, alreadyHave);
            createdObject.GetComponent<SpriteRenderer>().sprite = bigAlphaberList[randomValue];
            createdObject.GetComponent<MatchLetterObjectHandler>().SetObjectPos(randomValue);
            allObjectList.Add(createdObject);
        }

        ShuffleList(alreadyHave);

        for (int i = 0; i < bottomPositions.Count; i++)
        {
            GameObject createdObject = Instantiate(endPrefeb, bottomPositions[i].transform.position, Quaternion.identity);
            createdObject.transform.SetParent(allObjectparent.transform);

            createdObject.GetComponent<SpriteRenderer>().sprite = smallAlphaberList[alreadyHave[i]];
            createdObject.GetComponent<MatchLetterObjectHandler>().SetObjectPos(alreadyHave[i]);
            allObjectList.Add(createdObject);
        }

        StartCoroutine(AnimatePopups(allObjectList));
    }

    private IEnumerator AnimatePopups(List<GameObject> allObjects)
    {
        foreach (GameObject go in allObjects)
        {
            go.transform.localScale = Vector3.zero;
        }
        foreach (GameObject go in allObjects)
        {
            go.transform.DOScale(1f, 0.5f).SetEase(Ease.OutFlash);
            yield return new WaitForSeconds(0.25f);
        }
    }

    private void OnDisable()
    {
        DestroyGameOverEffect();
        MatchLetterPanel.SetActive(false);
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (EventSystem.current.IsPointerOverGameObject()) return;
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit) && hit.collider.tag.Equals("StartLine"))
            {
                if (isJointSucsess(hit)) return;
                isDrawing = true;
                SetUpLine(hit);
            }
        }

        if (Input.GetMouseButton(0))
        {
            if (isDrawing)
            {
                Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                lineRenderer.SetPosition(1, mousePos);
            }
        }

        if (Input.GetMouseButtonUp(0))
        {
            if (isDrawing)
            {
                Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                RaycastHit hit;
                if (Physics.Raycast(ray, out hit) && hit.collider.tag.Equals("EndLine"))
                {
                    SetSuccessData(hit);
                }
                else
                {
                    lineRenderer.positionCount = 0;
                    startLineObject = null;
                }
                isDrawing = false;
            }
        }
    }

    void SetSuccessData(RaycastHit hit) 
    {
        if (startLineObject != null && hit.transform.gameObject != null)
        {
            int startPos = startLineObject.GetComponent<MatchLetterObjectHandler>().GetObjectPos();
            int endPos = hit.transform.gameObject.GetComponent<MatchLetterObjectHandler>().GetObjectPos();
            PlayAudioClip(letterAudioClip[endPos]);
            if (startPos == endPos)
            {
                lineRenderer.SetPosition(1, hit.collider.transform.position);
                startLineObject.GetComponent<MatchLetterObjectHandler>().SetGameOverbool(true);
                hit.transform.gameObject.GetComponent<MatchLetterObjectHandler>().SetGameOverbool(true);
                lineRenderer.sortingOrder = -1;
                SoundManager.Instance.Play("perfect");
            }
            else
            {
                lineRenderer.positionCount = 0;
            }
            startLineObject = null;
        }
        if (CheckGameIsOver())
        {
            CreateGameOverEffect();
            nextButton.SetActive(true);
            SoundManager.Instance.Play("level_complete");
        }
    }

    private bool isJointSucsess(RaycastHit hit)
    {
        if (hit.transform.gameObject != null)
        {
            return hit.transform.gameObject.GetComponent<MatchLetterObjectHandler>().GetGameOverbool();
        }
        return false;
    }

    private bool CheckGameIsOver()
    {
        foreach (GameObject item in allObjectList)
        {
            if (!item.GetComponent<MatchLetterObjectHandler>().GetGameOverbool()) 
            { 
                return false; 
            }
        }
        return true;
    }

    void CreateGameOverEffect()
    {
        DestroyGameOverEffect();
        gameOverEffectObject = Instantiate(gameOverEffect,transform);
    }

    void DestroyGameOverEffect()
    {
        if (gameOverEffectObject != null)
            Destroy(gameOverEffectObject);
    }

    void SetUpLine(RaycastHit hit)
    {
        startLineObject = hit.collider.gameObject;
        int startPos = startLineObject.GetComponent<MatchLetterObjectHandler>().GetObjectPos();
        PlayAudioClip(letterAudioClip[startPos]);
        lineRenderer = hit.collider.gameObject.GetComponent<LineRenderer>();
        lineRenderer.positionCount = 2;
        lineRenderer.startWidth = 0.1f;
        lineRenderer.endWidth = 0.1f;
        lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
        lineRenderer.startColor = Color.black;
        lineRenderer.endColor = Color.black;
        lineRenderer.numCapVertices = 100;

        lineRenderer.SetPosition(0, hit.collider.gameObject.transform.position);
        lineRenderer.SetPosition(1, hit.collider.gameObject.transform.position);
    }

    void ShuffleList(List<int> list)
    {
        for (int i = list.Count - 1; i >= 0; i--)
        {
            int temp = list[i];
            int randomIndex = Random.Range(i, list.Count);
            list[i] = list[randomIndex];
            list[randomIndex] = temp;
        }
    }

    int GetRandomAlphabet(List<Sprite> list,List<int> alreadyHave)
    {
        int randomIndex = Random.Range(0, list.Count);
        if (alreadyHave.Contains(randomIndex))
        {
            return GetRandomAlphabet(list,alreadyHave);
        }
        alreadyHave.Add(randomIndex);
        return randomIndex;
    }

    public void ClickOnNext(GameObject AdsLoadingPanel)
    {
        StartGame();
    }

    private void PlayAudioClip(AudioClip clip)
    {
        if (clip == null) return;
        AudioSource.PlayClipAtPoint(clip,Camera.main.transform.position,1f);
    }

}
