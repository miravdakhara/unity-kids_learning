using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using DG.Tweening;
using System.Linq;
using BBG;

public class FindNumberHandler : MonoBehaviour
{
    public List<Sprite> sprites;
    public List<GameObject> numbersPosition;
  
    [Header("<---- Game Objects ---->")]
    public GameObject numbersParent;
    public GameObject numberPrefeb;
    public GameObject numberTouchEffect;
    public GameObject celebrationEffect;

    [Header("<---- UI Objects ---->")]
    public GameObject FindNumberPanel;
    public GameObject numberTitle;
    public TextMeshPro numberText;
    public GameObject gameClose;
    public GameObject nextButton;

    [Header("<---- AudioClip ---->")]
    public AudioSource audioSource;
    public AudioClip SelectNumber;
    public List<AudioClip> AllNuberAudio;

    private List<GameObject> ballonPostfeb = new List<GameObject>();
    private GameObject celebrationEffectObject;
    private bool isGameOver = false;

    private int selectPos = 0;

    GameManager gameManager;

    private void Awake()
    {
        gameManager = FindObjectOfType<GameManager>();
    }

    private void OnEnable()
    {
        StartGame();
    }

    private void OnDisable()
    {
        DestroyCelebtationEffect();
        FindNumberPanel.SetActive(false);
    }

    void StartGame()
    {
        isGameOver = false;
        FindNumberPanel.SetActive(true);
        foreach (GameObject item in ballonPostfeb)
        {
            Destroy(item);
        }
        ballonPostfeb.Clear();
        ballonPostfeb = new List<GameObject>();
        DestroyCelebtationEffect();
        nextButton.SetActive(false);
        numberTitle.SetActive(true);
        CreateNewBallons();
    }

    void CreateNewBallons()
    {
        List<int> alreadyHave = new List<int>();

        int randomValueForSelect = Random.Range(1, 4);

        for (int i = 0; i < numbersPosition.Count; i++)
        {
            int randomForAlphabet = GetRandomValue(alreadyHave, sprites);
            GameObject ballon = Instantiate(numberPrefeb, numbersPosition[i].transform);
            ballon.transform.SetParent(numbersParent.transform);
            ballon.GetComponent<FindNumberPrefebHandler>().SetSprite(sprites[randomForAlphabet]);
            ballon.GetComponent<FindNumberPrefebHandler>().SetBallonPos(randomForAlphabet);
            ballonPostfeb.Add(ballon);

            if (randomValueForSelect == i)
            {
                numberText.text = "Find Number : " + GetAlphabetFromPosition(randomForAlphabet);
                numberText.color = Color.white;
                selectPos = randomForAlphabet;
            }

            Vector3 endPos = ballon.transform.position;
            ballon.transform.position = new Vector3(ballon.transform.position.x,-6f);
            ballon.transform.DOMove(endPos,1f);
        }
        PlaySelectLetterSound();
    }

    public int GetAlphabetFromPosition(int position)
    {
        if (position < 0 || position > 20)
        {
            return 0;
        }
        return position;
    }

    public int GetSelectedPos()
    {
        return selectPos;
    }

    public void CreateBallonTouchEffect(Transform pos)
    {
        GameObject effect = Instantiate(numberTouchEffect,pos);
        effect.transform.position = new Vector3(pos.position.x,pos.position.y,-1f);
        Destroy(effect,1f);
    }

    int GetRandomValue(List<int> alreadyHave,List<Sprite> list)
    {
        int newValue;
        do
        {
            newValue = Random.Range(0, list.Count);
        } while (alreadyHave.Contains(newValue));
        alreadyHave.Add(newValue);
        return newValue;
    }

    public void GameOver(GameObject selectedGameObject)
    {
        if (isGameOver) return;
        isGameOver = true;
        SoundManager.Instance.Play("correct");
        CreateBallonTouchEffect(selectedGameObject.transform);
        foreach (GameObject item in ballonPostfeb.ToList())
        {
            if (item.Equals(selectedGameObject))
            {
                AfterGameOver(item);    
            }
            else
            {
                Destroy(item);
                ballonPostfeb.Remove(item);
            }
        }
    }

    void AfterGameOver(GameObject game)
    {
        SoundManager.Instance.Play("level_complete");
        numberTitle.SetActive(false);
        game.transform.DOScale(new Vector3(1.7f, 1.7f, 1.7f), 1f).SetEase(Ease.OutFlash);
        game.transform.DOMove(transform.position, 1f).SetEase(Ease.Linear).OnComplete(() =>
        {
            nextButton.SetActive(true);
            DestroyCelebtationEffect();
            celebrationEffectObject = Instantiate(celebrationEffect);
        });
    }

    private void DestroyCelebtationEffect()
    {
        if (celebrationEffectObject != null)
        {
            Destroy(celebrationEffectObject);
        }
    }

    public void ClickOnBack()
    {
        gameManager.ShowExitPanel();
    }

    public void ClickOnNext(GameObject AdsLoadingPanel)
    {
        StartGame();
    }

    public void PlaySelectLetterSound()
    {
        StartCoroutine(PlayAudioClipsInSequence());
    }

    IEnumerator PlayAudioClipsInSequence()
    {
        audioSource.clip = SelectNumber;
        audioSource.Play();
        // Wait until the clip finishes playing
        yield return new WaitForSeconds(audioSource.clip.length);

        // Play the second clip
        audioSource.clip = AllNuberAudio[selectPos];
        audioSource.Play();
        // Wait until the clip finishes playing
        yield return new WaitForSeconds(audioSource.clip.length);

    }
}
