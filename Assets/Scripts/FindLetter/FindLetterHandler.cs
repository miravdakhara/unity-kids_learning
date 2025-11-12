using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using DG.Tweening;
using System.Linq;
using BBG;

public class FindLetterHandler : MonoBehaviour
{
    public List<Sprite> sprites;
    public List<GameObject> ballonsPosition;
    public List<Sprite> successSprite;
    private string[] successString = new string[]
    {
        "Apple", "Ball", "Cat", "Dog", "Elephant", "Fish", "Graps", "Hen", "Icecream", "Joker",
        "Kite", "Lion", "Monkey", "Nest", "Owl", "Penguin", "Queen", "Rabbit", "Sun", "Train",
        "Umbrella", "Violin", "Watermelon", "Xman", "Yak", "Zebra"
    };

    [Header("<---- Game Objects ---->")]
    public GameObject ballonsParent;
    public GameObject ballonPrefeb;
    public GameObject ballonTouchEffect;
    public GameObject successDialog;
    public GameObject movePosition;
    public GameObject successImage;
    public GameObject celebrationEffect;
    public TextMeshPro letterText;
    public TextMeshPro successText;

    [Header("<---- UI Objects ---->")]
    public GameObject FindPanel;
    public GameObject letterTitle;
    public GameObject gameClose;
    public GameObject nextButton;

    [Header("<---- Audio Clips ---->")]
    public AudioSource audioSource;
    public AudioClip SelectLetter;
    public AudioClip forClip;
    public List<AudioClip> LetterListAudio;
    public List<AudioClip> LetterMeaningAudio;

    private List<GameObject> ballonPostfeb = new List<GameObject>();
    private bool isGameOver = false;
    private GameObject celebrationEffectObject;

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
        FindPanel.SetActive(false);
    }

    void StartGame()
    {
        isGameOver = false;
        FindPanel.SetActive(true);
        foreach (GameObject item in ballonPostfeb)
        {
            Destroy(item);
        }
        ballonPostfeb.Clear();
        ballonPostfeb = new List<GameObject>();
        DestroyCelebtationEffect();
        nextButton.SetActive(false);
        successDialog.SetActive(false);
        successText.gameObject.SetActive(false);
        letterTitle.SetActive(true);
        CreateNewBallons();
    }

    void CreateNewBallons()
    {
        List<int> alreadyHave = new List<int>();

        int randomValueForSelect = Random.Range(1, 4);

        for (int i = 0; i < ballonsPosition.Count; i++) 
        {
            int randomForAlphabet = GetRandomValue(alreadyHave, sprites);
            GameObject ballon = Instantiate(ballonPrefeb, ballonsPosition[i].transform);
            ballon.transform.SetParent(ballonsParent.transform);
            ballon.GetComponent<FindLetterBallonHandler>().SetSprite(sprites[randomForAlphabet]);
            ballon.GetComponent<FindLetterBallonHandler>().SetBallonPos(randomForAlphabet);
            ballonPostfeb.Add(ballon);

            if (randomValueForSelect == i)
            {
                letterText.text = "Find Letter : " + GetAlphabetFromPosition(randomForAlphabet);
                letterText.color = Color.white;
                selectPos = randomForAlphabet;
            }

            Vector3 endPos = ballon.transform.position;
            ballon.transform.position = new Vector3(ballon.transform.position.x,-6f);
            ballon.transform.DOMove(endPos,1f);
        }
        PlaySelectLetterSound();
    }

    public char GetAlphabetFromPosition(int position)
    {
        if (position < 0 || position > 25)
        {
            return ' ';
        }
        return (char)('A' + position);
    }

    public int GetSelectedPos()
    {
        return selectPos;
    }

    public void CreateBallonTouchEffect(Transform pos)
    {
        GameObject effect = Instantiate(ballonTouchEffect,pos);
        effect.transform.position = new Vector3(pos.position.x,pos.position.y,-1f);
        Destroy(effect,2f);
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
        letterTitle.SetActive(false);
        game.transform.DOMove(movePosition.transform.position, 1f).SetEase(Ease.Linear).OnComplete(() =>
        {
            successText.text = GetAlphabetFromPosition(selectPos) + " : " + successString[selectPos];
            successText.color = Color.black;
            successText.gameObject.SetActive(true);
           
        });

        game.transform.DOScale(new Vector3(0.7f, 0.7f, 0.7f),0.7f);

        successDialog.GetComponent<SpriteRenderer>().DOFade(0, 0f);
        successDialog.SetActive(true);
        successImage.GetComponent<SpriteRenderer>().DOFade(0, 0f);
        successDialog.GetComponent<SpriteRenderer>().DOFade(1, 0.7f).OnComplete(() =>
        {
            DestroyCelebtationEffect();
            celebrationEffectObject = Instantiate(celebrationEffect);
            successImage.GetComponent<SpriteRenderer>().sprite = successSprite[selectPos];
            successImage.gameObject.SetActive(true);
            successImage.GetComponent<SpriteRenderer>().DOFade(1, 0.5f);
            PlayMeaningSound();
            return;
        });
    }

    public void PlayMeaningSound()
    {
        StartCoroutine(PlayMeaningSequence());
    }

    IEnumerator PlayMeaningSequence()
    {
        audioSource.clip = LetterListAudio[selectPos];
        audioSource.Play();
        // Wait until the clip finishes playing
        yield return new WaitForSeconds(audioSource.clip.length);
        audioSource.clip = forClip;
        audioSource.Play();
        // Wait until the clip finishes playing
        yield return new WaitForSeconds(audioSource.clip.length);
        audioSource.clip = LetterMeaningAudio[selectPos];
        audioSource.Play();
        // Wait until the clip finishes playing
        yield return new WaitForSeconds(audioSource.clip.length);
        SoundManager.Instance.Play("level_complete");
        nextButton.SetActive(true);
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
        audioSource.clip = SelectLetter;
        audioSource.Play();
        // Wait until the clip finishes playing
        yield return new WaitForSeconds(audioSource.clip.length);

        // Play the second clip
        audioSource.clip = LetterListAudio[selectPos];
        audioSource.Play();
        // Wait until the clip finishes playing
        yield return new WaitForSeconds(audioSource.clip.length);

    }
}
