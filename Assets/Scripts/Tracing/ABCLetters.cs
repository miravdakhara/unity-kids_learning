using BBG;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ABCLetters : MonoBehaviour
{
    public GameObject buttons;
    public GameObject DialogPanel;

    public List<GameObject> Letters_A;
    public List<GameObject> Letters_a;
    public List<AudioClip> LetterAudio;
    public List<AudioClip> LetterAudioFinish;
    public AudioClip AudioClipFor;
    public AudioSource audioSource;

    [Header("<---- Game Over Effect ---->")]
    public GameObject gameOverEffect;

    public float transitionDuration = 0.5f;

    private List<GameObject> alphabetList = new List<GameObject>();
    private int currentSelectedLetter = 0;
    private GameObject selectedGameObjectLetter;
    private GameObject gameOverEffectObject;

    private void OnEnable()
    {
        selectedGameObjectLetter = null;
        if (Constants.tracingType.Equals("a"))
        {
            alphabetList = Letters_a;
        }
        else
        {
            alphabetList = Letters_A;
        }
        currentSelectedLetter = Constants.tracingNumber;
        PlayAudioClip(LetterAudio[currentSelectedLetter]);
        StartCoroutine(ReplaceObjectCoroutineForward());
    }

    private void OnDisable()
    {
        if (selectedGameObjectLetter != null)
        Destroy(selectedGameObjectLetter);
    }

    public void ActivateButtons(bool isActivate)
    {
        buttons.SetActive(isActivate);
    }

    public void LoadNextLetter(GameObject AdsLoadingPanel)
    {
        currentSelectedLetter++;
        if (currentSelectedLetter >= alphabetList.Count)
        {
            currentSelectedLetter = 0;
        }
        PlayAudioClip(LetterAudio[currentSelectedLetter]);
        StartCoroutine(ReplaceObjectCoroutineForward());
    }

    private IEnumerator ReplaceObjectCoroutineForward()
    {
        ActivateButtons(false);
        if (selectedGameObjectLetter != null)
        {
            Vector3 exitPosition = new Vector3(-Screen.width / 2, selectedGameObjectLetter.transform.localPosition.y, selectedGameObjectLetter.transform.localPosition.z);
            StartCoroutine(MoveObject(selectedGameObjectLetter, exitPosition, transitionDuration));
        }

        GameObject newObject = Instantiate(alphabetList[currentSelectedLetter], transform);
        newObject.transform.localPosition = new Vector3(Screen.width /2, 0, 0);
        newObject.transform.SetParent(gameObject.transform);
        Vector3 enterPosition = new Vector3(0, newObject.transform.localPosition.y, newObject.transform.localPosition.z);
        StartCoroutine(MoveObject(newObject, enterPosition, transitionDuration));

        yield return new WaitForSeconds(transitionDuration);

        if (selectedGameObjectLetter != null)
        {
            Destroy(selectedGameObjectLetter);
        }
        selectedGameObjectLetter = newObject;
    }

    public void LoadPreviousLetter(GameObject AdsLoadingPanel)
    {
        currentSelectedLetter--;
        if (currentSelectedLetter < 0)
        {
            currentSelectedLetter = alphabetList.Count - 1;
        }
        PlayAudioClip(LetterAudio[currentSelectedLetter]);
        StartCoroutine(ReplaceObjectCoroutineBackword());

    }

    private IEnumerator ReplaceObjectCoroutineBackword()
    {
        ActivateButtons(false);
        if (selectedGameObjectLetter != null)
        {
            Vector3 exitPosition = new Vector3(Screen.width / 2, selectedGameObjectLetter.transform.localPosition.y, selectedGameObjectLetter.transform.localPosition.z);
            StartCoroutine(MoveObject(selectedGameObjectLetter, exitPosition, transitionDuration));
        }

        GameObject newObject = Instantiate(alphabetList[currentSelectedLetter], transform);
        newObject.transform.localPosition = new Vector3(-Screen.width / 2, 0, 0);
        newObject.transform.SetParent(gameObject.transform);
        Vector3 enterPosition = new Vector3(0, newObject.transform.localPosition.y, newObject.transform.localPosition.z);
        StartCoroutine(MoveObject(newObject, enterPosition, transitionDuration));

        yield return new WaitForSeconds(transitionDuration);

        if (selectedGameObjectLetter != null)
        {
            Destroy(selectedGameObjectLetter);
        }
        selectedGameObjectLetter = newObject;
    }

    private IEnumerator MoveObject(GameObject obj, Vector3 targetPosition, float duration)
    {
        if (obj == null || targetPosition == null) yield break;
        Vector3 startPosition = obj.transform.localPosition;
        float elapsedTime = 0;

        while (elapsedTime < duration)
        { 
            obj.transform.localPosition = Vector3.Lerp(startPosition, targetPosition, elapsedTime / duration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        if (obj != null && targetPosition != null)
            obj.transform.localPosition = targetPosition;
    }

    public void ClickOnClose()
    {
        gameObject.SetActive(false);
        DialogPanel.SetActive(true);
    }

    public void PlayAudioClip(AudioClip clip)
    {
        if (clip == null) return;
        AudioSource.PlayClipAtPoint(clip,Camera.main.transform.position,1f);
    }

    public void PlayFinishSound()
    {
        StartCoroutine(PlayAudioClipsInSequence());
    }

    IEnumerator PlayAudioClipsInSequence()
    {
        AudioClip clip2 = AudioClipFor;

        audioSource.clip = LetterAudio[currentSelectedLetter];
        audioSource.Play();
        // Wait until the clip finishes playing
        yield return new WaitForSeconds(audioSource.clip.length);

        // Play the second clip
        audioSource.clip = clip2;
        audioSource.Play();
        // Wait until the clip finishes playing
        yield return new WaitForSeconds(clip2.length);

        // Play the third clip
        audioSource.clip = LetterAudioFinish[currentSelectedLetter];
        audioSource.Play();
        // Wait until the clip finishes playing
        yield return new WaitForSeconds(audioSource.clip.length);

        SoundManager.Instance.Play("part_complete");
    }

    public void StartGameOverEffect()
    {
        DestroyGameOverEffect();
        gameOverEffectObject = Instantiate(gameOverEffect);
    }

    public void DestroyGameOverEffect()
    {
        if (gameOverEffectObject != null)
        {
            Destroy(gameOverEffectObject);
        }
    }
}
