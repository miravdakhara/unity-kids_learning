using BBG;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class NumberLetters : MonoBehaviour
{
    public GameObject buttons;
    public float transitionDuration = 0.5f;

    public List<GameObject> numberList;
    public List<AudioClip> NumberAudio;
    private int currentSelectedLetter = 0;
    private GameObject selectedGameObjectLetter;

    [Header("<---- Game Over Effect ---->")]
    public GameObject gameOverEffect;

    private GameObject gameOverEffectObject;

    GameManager gameManager;

    private void Awake()
    {
        gameManager = FindObjectOfType<GameManager>();
    }

    private void OnEnable()
    {
        PlayAudioClip(NumberAudio[currentSelectedLetter]);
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
        if (currentSelectedLetter >= numberList.Count)
        {
            currentSelectedLetter = 0;
        }
        PlayAudioClip(NumberAudio[currentSelectedLetter]);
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

        GameObject newObject = Instantiate(numberList[currentSelectedLetter], transform);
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
            currentSelectedLetter = numberList.Count - 1;
        }
        PlayAudioClip(NumberAudio[currentSelectedLetter]);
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

        GameObject newObject = Instantiate(numberList[currentSelectedLetter], transform);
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

        obj.transform.localPosition = targetPosition;
    }

    public void ClickOnClose()
    {
        gameManager.ShowExitPanel();
    }

    public void PlayAudioClip(AudioClip clip)
    {
        if (clip == null) return;
        AudioSource.PlayClipAtPoint(clip, Camera.main.transform.position, 1f);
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

    public void PlayFinishSound()
    {
        SoundManager.Instance.Play("part_complete");
    }
}
