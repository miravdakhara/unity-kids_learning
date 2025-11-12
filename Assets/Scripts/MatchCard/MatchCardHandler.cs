using BBG;
using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class MatchCardHandler : MonoBehaviour
{

    [Header("<---- Game Objects ---->")]
    public List<GameObject> listOfCardPos;
    public GameObject cardPrefeb;
    public GameObject cardParent;
    public GameObject selectCardEffect;
    public GameObject gameOverEffect;

    [Header("<---- UI Objects ---->")]
    public GameObject MatchCardPanel;
    public GameObject nextButton;

    private List<GameObject> listOfCards = new List<GameObject>();

    public bool isFliping = false;

    private GameObject selectedGameObject;
    private GameObject gameOverEffectobject;

    private void OnEnable()
    {
        StartGame();
    }

    private void OnDisable()
    {
        DestroyCelebtationEffect();
        MatchCardPanel.SetActive(false);
    }

    void StartGame()
    {
        MatchCardPanel.SetActive(true);
        nextButton.SetActive(false);
        foreach (GameObject item in listOfCards)
        {
            Destroy(item);
        }
        listOfCards.Clear();
        listOfCards = new List<GameObject>();
        if (gameOverEffectobject != null)
            Destroy(gameOverEffectobject);
        List<char> chars = new List<char>();
        List<char> alreadyHave = new List<char>();
        for (int i = 0; i < 3; i++)
        {
            char ch = GetRandomAlphabet(alreadyHave);
            chars.Add(ch);
            chars.Add(ch);
        }
        ShuffleList(chars);

        for (int i = 0; i < listOfCardPos.Count; i++)
        {
            GameObject card = Instantiate(cardPrefeb, listOfCardPos[i].transform.position, Quaternion.identity);
            card.transform.SetParent(cardParent.transform);
            TextMeshPro textMeshProUGUI = card.transform.Find("Front").GetChild(0).GetComponent<TextMeshPro>();
            textMeshProUGUI.text = chars[i].ToString().ToUpper();

            listOfCards.Add(card);
        }
        SoundManager.Instance.Play("tap_card");
        StartCoroutine(AnimatePopups(listOfCards));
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

    char GetRandomAlphabet(List<char> alreadyHave)
    {
        string alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        int randomIndex = Random.Range(0, alphabet.Length);
        if (alreadyHave.Contains(alphabet[randomIndex]))
        {
            return GetRandomAlphabet(alreadyHave);
        }
        alreadyHave.Add(alphabet[randomIndex]);
        return alphabet[randomIndex];
    }

    void ShuffleList(List<char> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            char temp = list[i];
            int randomIndex = Random.Range(i, list.Count);
            list[i] = list[randomIndex];
            list[randomIndex] = temp;
        }
    }

    public void CheckGameStatus(GameObject game)
    {
        if (selectedGameObject == null)
        {
            selectedGameObject = game;
        }
        else
        {
            TextMeshPro selectedAlphabet = selectedGameObject.transform.Find("Front").GetChild(0).GetComponent<TextMeshPro>();

            TextMeshPro currentAlphabet = game.transform.Find("Front").GetChild(0).GetComponent<TextMeshPro>();


            if (currentAlphabet.text.Equals(selectedAlphabet.text))
            {
                // Success
                SoundManager.Instance.Play("correct");
                PlayEffectWhenCardSame(game);
                PlayEffectWhenCardSame(selectedGameObject);
                if (CheckGameOver())
                {
                    //Game Over
                    PlayGameOverEffect();
                    nextButton.SetActive(true);
                    SoundManager.Instance.Play("level_complete");
                }
            }
            else
            {
                SoundManager.Instance.Play("card_close");
                game.GetComponent<CardHandler>().ReverseCardRotation(game);
                selectedGameObject.GetComponent<CardHandler>().ReverseCardRotation(selectedGameObject);
            }
            selectedGameObject = null;
        }
    }
    
    void PlayEffectWhenCardSame(GameObject gameObject)
    {
        GameObject effect = Instantiate(selectCardEffect,gameObject.transform);
        effect.transform.SetParent(gameObject.transform);
        effect.transform.position = new Vector3(gameObject.transform.position.x, gameObject.transform.position.y, -1f);
        Destroy(effect,2f);
    }
    
    void PlayGameOverEffect()
    {
         DestroyCelebtationEffect();
         gameOverEffectobject = Instantiate(gameOverEffect);
    }

    void DestroyCelebtationEffect()
    {
        if (gameOverEffectobject != null)
        {
            Destroy(gameOverEffectobject);
        }
    }

    public bool CheckGameOver()
    {
        if (listOfCards.Count > 0)
        {
            foreach (GameObject game in listOfCards)
            {
                if (!game.GetComponent<CardHandler>().GetFlipValue())
                {
                    return false;
                }
            }
            return true;
        }
        else
        {
            return false;
        }

    }

    public void ClickOnNext(GameObject AdsLoadingPanel)
    {
        StartGame();
    }

}
