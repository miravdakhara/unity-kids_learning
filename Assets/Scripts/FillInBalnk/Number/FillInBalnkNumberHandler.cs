using BBG;
using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class FillInBalnkNumberHandler : MonoBehaviour
{
    [Header("<---- Game Objects ---->")]
    public List<Sprite> numberSprites;
    public List<GameObject> topPos;
    public List<GameObject> bottomPos;
    public GameObject numberPrefeb;
    public GameObject numberPostfeb;
    public GameObject gameOverEffect;
    public GameObject topPanel;
    public GameObject bottomPanel;

    [Header("<---- UI Objects ----->")]
    public GameObject FillInBlankNumberPanel;
    public GameObject nextButton;

    public GameObject AdsLoadingPanel;
    private bool isShowAds = false;

    private List<GameObject> prefebList = new List<GameObject>();
    private List<GameObject> postfebList = new List<GameObject>();
    private GameObject gameOverObject;
    private int blankCharcterPos;
    private GameObject blankCharcterObject;

    private void OnEnable()
    {
        StartGame();
    }

    private void OnDisable()
    {
        DestroyGameOverEffect();
        FillInBlankNumberPanel.SetActive(false);
        nextButton.SetActive(false);
    }

    void StartGame()
    {
        nextButton.SetActive(false);
        FillInBlankNumberPanel.SetActive(true);
        DestroyGameOverEffect();
        foreach (GameObject item in prefebList)
        {
            Destroy(item);
        }
        prefebList.Clear();
        prefebList = new List<GameObject>();
        foreach (GameObject item in postfebList)
        {
            Destroy(item);
        }
        postfebList.Clear();
        postfebList= new List<GameObject>();
        SetAllTextInGame();
        SetAllSpriteInGame();
        SoundManager.Instance.Play("missing_number");
    }

    private void SetAllTextInGame()
    {
        int randomForBlank = Random.Range(0, 4);
        int randomForAlphabet = Random.Range(1, numberSprites.Count + 1);
        if (randomForAlphabet > numberSprites.Count - 3)
        {
            randomForAlphabet = numberSprites.Count - 3;
        }

        for (int i = 0; i < topPos.Count; i++)
        {
            GameObject textObject = Instantiate(numberPrefeb, topPos[i].transform.position,Quaternion.identity);
            textObject.transform.SetParent(topPanel.transform);

            TextMeshPro text = textObject.GetComponent<TextMeshPro>();

            if (randomForBlank == i)
            {
                text.text = "?";
                blankCharcterPos = randomForAlphabet;
                blankCharcterObject = textObject;
                randomForAlphabet++;
            }
            else
            {
                text.text = randomForAlphabet.ToString();
                randomForAlphabet++;
            }
            if (randomForAlphabet > numberSprites.Count)
            {
                randomForAlphabet = 0;
            }
            else if (randomForAlphabet < 0)
            {
                randomForAlphabet = numberSprites.Count - 1;
            }
            prefebList.Add(textObject);
        }
        StartCoroutine(AnimatePopups(prefebList));
    }

    private IEnumerator AnimatePopups(List<GameObject> list)
    {
        foreach (GameObject go in list)
        {
            go.transform.localScale = Vector3.zero;
        }
        foreach (GameObject go in list)
        {
            go.transform.DOScale(1f, 0.5f).SetEase(Ease.OutFlash);
            yield return new WaitForSeconds(0.25f);
        }
    }

    void SetAllSpriteInGame()
    {
        List<int> alreadyHave = new List<int>();
        int randomValueForSelectLetter = Random.Range(0, 4);

        for (int i = 0; i < bottomPos.Count; i++)
        {
            GameObject spriteObject = Instantiate(numberPostfeb, bottomPos[i].transform.position,Quaternion.identity);
            spriteObject.transform.SetParent(bottomPanel.transform);

            if (randomValueForSelectLetter == i)
            {
                spriteObject.GetComponent<SpriteRenderer>().sprite = numberSprites[blankCharcterPos - 1];
                spriteObject.GetComponent<NumberPrefebClickHandle>().SetPos(blankCharcterPos);
                postfebList.Add(spriteObject);
                alreadyHave.Add(blankCharcterPos - 1);
            }
            else
            {
                int randomForAlphabet = GetRanodmCharNumber(numberSprites,alreadyHave);
                if (blankCharcterPos == randomForAlphabet)
                {
                    i--;
                    Destroy(spriteObject);
                }
                else
                {
                    spriteObject.GetComponent<SpriteRenderer>().sprite = numberSprites[randomForAlphabet- 1];
                    spriteObject.GetComponent<NumberPrefebClickHandle>().SetPos(randomForAlphabet);
                    postfebList.Add(spriteObject);
                }
            }
        }
        StartCoroutine(SetSpriteAnimation(postfebList));
    }

    private int GetRanodmCharNumber(List<Sprite> chars, List<int> list)
    {
        int random;
        do
        {
            random = Random.Range(1, chars.Count + 1);
        } while (list.Contains(random));
        list.Add(random);
        return random;
    }

    private IEnumerator SetSpriteAnimation(List<GameObject> list)
    {
        foreach (GameObject go in list)
        {
            go.transform.localScale = Vector3.zero;
        }
        foreach (GameObject go in list)
        {
            Vector2 endPos = go.transform.position;
            go.transform.position = new Vector3(endPos.x, endPos.y - 6f);
            go.transform.DOMove(endPos, 0.5f).SetEase(Ease.InFlash);
            go.transform.DOScale(1f, 0.5f).SetEase(Ease.InFlash);
            yield return new WaitForSeconds(0.2f);
        }
    }

    public int GetBlankCharPos()
    {
        return blankCharcterPos;
    }
    
    public bool isGameOver()
    {
        if (blankCharcterObject != null)
        {
            if (!blankCharcterObject.GetComponent<TextMeshPro>().text.Equals("?"))
            {
                return true;
            }
            return false;
        }
        return false;
    }

    public void GameOver(GameObject selectedObject)
    {
        //Game Over
        SoundManager.Instance.Play("perfect");
        nextButton.SetActive(true);
        DestroyGameOverEffect();
        gameOverObject = Instantiate(gameOverEffect);
        blankCharcterObject.GetComponent<TextMeshPro>().text = blankCharcterPos.ToString();
        blankCharcterObject.transform.localScale = Vector3.zero;
        blankCharcterObject.transform.DOScale(1f, 0.2f);
        SoundManager.Instance.Play("level_complete");
    }
    
    public void Wrong(GameObject selectedObject)
    {
        SoundManager.Instance.Play("wrong");
    }
    
    private void DestroyGameOverEffect()
    {
        if (gameOverObject != null)
            Destroy(gameOverObject);
    }

    public void ClickOnNext(GameObject AdsLoadingPanel)
    {
        isShowAds = true;
        StartGame();
    }

}
