using BBG;
using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameObject MainPanel;
    public GameObject FindLetterGame;
    public GameObject FindNumberGame;
    public GameObject MatchCardGame;
    public GameObject MatchLetterGame;
    public GameObject FillInBlankLetterGame;
    public GameObject FillInBlankNumberGame;
    public GameObject CountObjectGame;
    public GameObject ABCTracingPanel;
    public GameObject NumberTracingPanel;
    public GameObject LoadingPanel;
    public GameObject ExitPanel;
    public GameObject AdsLoadingPanel;

    private string nextPanelName = "";

    public string GetNextPanelName()
    {
        return nextPanelName;
    }


    public void HandlePanel(string panelName)
    {
        LoadNextPanel(LoadingPanel.name);
        nextPanelName = panelName;
    }

    public void LoadNextPanel(string panelname)
    {
        MainPanel.SetActive(panelname.Equals(MainPanel.name));
        FindLetterGame.SetActive(panelname.Equals(FindLetterGame.name));
        FindNumberGame.SetActive(panelname.Equals(FindNumberGame.name));
        MatchCardGame.SetActive(panelname.Equals(MatchCardGame.name));
        MatchLetterGame.SetActive(panelname.Equals(MatchLetterGame.name));
        FillInBlankLetterGame.SetActive(panelname.Equals(FillInBlankLetterGame.name));
        FillInBlankNumberGame.SetActive(panelname.Equals(FillInBlankNumberGame.name));
        CountObjectGame.SetActive(panelname.Equals(CountObjectGame.name));
        ABCTracingPanel.SetActive(panelname.Equals(ABCTracingPanel.name));
        NumberTracingPanel.SetActive(panelname.Equals(NumberTracingPanel.name));
        LoadingPanel.SetActive(panelname.Equals(LoadingPanel.name));
        ExitPanel.SetActive(panelname.Equals(ExitPanel.name));
    }

    public void ShowExitPanel()
    {
        ExitPanel.SetActive(true);
    }

    public void ClickOnExitGame()
    {
        ShowExitPanel();
    }
}
