
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using BBG;
public class CreateAlphabetForDialog : MonoBehaviour
{
    public GameObject itemPrefeb;

    public GameObject parentForA;
    public GameObject parentFora;

    public GameObject scrollA;
    public GameObject scrolla;

    public GameObject TracingPanel;

    GameManager gameManager;

    private void Awake()
    {
        gameManager = FindObjectOfType<GameManager>();
    }

    void Start()
    {
        BBG.SoundManager.Instance.Play("select_letter");


        string[] list = Constants.alphabetList;
        for (int i = 0; i < list.Length; i++)
        {
            GameObject gameObjectA = Instantiate(itemPrefeb);
            gameObjectA.transform.SetParent(transform, false);
            gameObjectA.transform.SetParent(parentForA.transform);

            gameObjectA.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = list[i].ToUpper();
            gameObjectA.transform.GetChild(0).GetComponent<TextMeshProUGUI>().color = Color.black;
            int level = i;

            gameObjectA.GetComponent<Button>().onClick.RemoveAllListeners();
            gameObjectA.GetComponent<Button>().onClick.AddListener(() => OnGridItemClick(level,"A"));

            //For small a

            GameObject gameObjecta = Instantiate(itemPrefeb);
            gameObjecta.transform.SetParent(transform, false);
            gameObjecta.transform.SetParent(parentFora.transform);

            gameObjecta.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = list[i].ToLower();
            gameObjecta.transform.GetChild(0).GetComponent<TextMeshProUGUI>().color = Color.black;

            gameObjecta.GetComponent<Button>().onClick.RemoveAllListeners();
            gameObjecta.GetComponent<Button>().onClick.AddListener(() => OnGridItemClick(level,"a"));

        }

    }

    void OnGridItemClick(int i,string type)
    {
        SoundManager.Instance.Play("btn-click");
        Constants.tracingNumber = i;
        Constants.tracingType = type;
        gameObject.SetActive(false);
        TracingPanel.SetActive(true);
    }

    public void ClickOnA()
    {
        scrollA.SetActive(true);
        scrolla.SetActive(false);
    }
    public void ClickOna()
    {
        scrolla.SetActive(true);
        scrollA.SetActive(false);
    }

    public void ClickOnClose()
    {
        gameManager.ShowExitPanel();
    }
}
