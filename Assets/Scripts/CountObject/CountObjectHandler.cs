using BBG;
using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class CountObjectHandler : MonoBehaviour
{
    [Header("<---- Game Objects ---->")]
    public List<Sprite> spriteOfObjects;
    public GameObject itemPrefeb;
    public GameObject gameOverEffect;
    public GameObject countTitle;
    public GameObject objectsParent;

    [Header("<---- UI Objects ---->")]
    public GameObject CountObjectPanel;
    public GameObject nextButton;

    [Header("<---- Adio Clips ---->")]
    public List<AudioClip> numberAudioClips;

    public int maxColumns = 5;
    private float padding = 0.5f;

    private int currentObjectCount = 1;
    private int currentText = 0;

    private List<GameObject> spawnedObjects = new List<GameObject>();
    private GameObject gameOverEffectObject;

    private void OnEnable()
    {
        StartGame();
    }

    private void OnDisable()
    {
        DestroyGameOverEffect();
        CountObjectPanel.SetActive(false);
    }

    void StartGame()
    {
        CountObjectPanel.SetActive(true);
        nextButton.SetActive(false);
        currentObjectCount = 1;
        LoadNextObject();
        SoundManager.Instance.Play("count_object");
    }

    void LoadNextObject()
    {
        countTitle.GetComponent<TextMeshPro>().text = "Count Object : " + currentObjectCount;
        foreach (GameObject obj in spawnedObjects)
        {
            Destroy(obj);
        }
        spawnedObjects.Clear();
        spawnedObjects = new List<GameObject>();
        currentText = 0;
        if (currentObjectCount > spriteOfObjects.Count)
        {
            StartGame();
            return;
        }

        float panelWidth = objectsParent.GetComponent<SpriteRenderer>().bounds.size.x - 1;
        float panelHeight = objectsParent.GetComponent<SpriteRenderer>().bounds.size.y - 1;

        int rows = Mathf.CeilToInt((float)currentObjectCount / maxColumns);
        int columns = Mathf.Min(currentObjectCount, maxColumns);

        float maxObjectWidth = (panelWidth - (padding * (maxColumns - 1))) / columns;
        float maxObjectHeight = (panelHeight - (padding * (rows - 1))) / rows;

        Sprite prefabRect = spriteOfObjects[currentObjectCount - 1];
        float prefabWidth = prefabRect.bounds.size.x;
        float prefabHeight = prefabRect.bounds.size.y;
        float scaleFactor = Mathf.Min(maxObjectWidth / prefabWidth, maxObjectHeight / prefabHeight);

        float totalGridWidth = (columns * maxObjectWidth) + ((columns - 1) * padding);
        float totalGridHeight = (rows * maxObjectHeight) + ((rows - 1) * padding);

        float startX = -totalGridWidth / 2 + maxObjectWidth / 2;
        float startY = totalGridHeight / 2 - maxObjectHeight / 2;

        for (int i = 0; i < currentObjectCount; i++)
        {
            GameObject newObject = Instantiate(itemPrefeb, objectsParent.transform);
            newObject.name = "GameObject_" + (i + 1);

            newObject.GetComponent<SpriteRenderer>().sprite = spriteOfObjects[currentObjectCount - 1];

            newObject.transform.localScale = new Vector3(scaleFactor, scaleFactor, 1);

            int row = i / maxColumns;
            int column = i % maxColumns;
            float offsetX = startX + column * (maxObjectWidth + padding);
            float offsetY = startY - row * (maxObjectHeight + padding);

            newObject.transform.localPosition = new Vector3(offsetX, offsetY, 0);

            spawnedObjects.Add(newObject);
        }
        StartCoroutine(AnimatePopups(spawnedObjects));
    }

    private IEnumerator AnimatePopups(List<GameObject> gameObjects)
    {
        List<Vector3> allPos = new List<Vector3>();
        foreach (GameObject item in gameObjects)
        {
            allPos.Add(item.transform.localScale);
            item.transform.localScale = Vector3.zero;
        }
        for (int i = 0; i < gameObjects.Count; i++)
        {
            gameObjects[i].transform.DOScale(allPos[i], 0.5f).SetEase(Ease.InFlash);
            yield return new WaitForSeconds(0.20f);
        }
    }

    public void ClickOnItem(GameObject item)
    {
        if (EventSystem.current.IsPointerOverGameObject()) return;
        TextMeshPro textMeshPro = item.transform.GetChild(0).GetComponent<TextMeshPro>();
        if (textMeshPro != null && textMeshPro.text.Equals(""))
        {
            currentText++;
            PlayAudioClip(numberAudioClips[currentText-1]);
            Color color = item.GetComponent<SpriteRenderer>().color;
            color.a = 0.7f;
            item.GetComponent<SpriteRenderer>().color = color;
            textMeshPro.text = currentText.ToString();
            textMeshPro.gameObject.SetActive(true);
            if (currentText == currentObjectCount)
            {
                GameOver();
                SoundManager.Instance.Play("level_complete");
            }
        }
    }

    void GameOver()
    {
        DestroyGameOverEffect();
        gameOverEffectObject = Instantiate(gameOverEffect);
        nextButton.SetActive(true);
    }

    void DestroyGameOverEffect()
    {
        if (gameOverEffectObject != null)
        {
            Destroy(gameOverEffectObject);
        }
    }

    public void ClickOnNext(GameObject AdsLoadingPanel)
    {
        nextButton.SetActive(false);
        DestroyGameOverEffect();
        currentObjectCount++;
        LoadNextObject();

    }

    private void PlayAudioClip(AudioClip clip)
    {
        if (clip == null) return;
        AudioSource.PlayClipAtPoint(clip, Camera.main.transform.position, 1f);
    }
}
