using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MatchLetterObjectHandler : MonoBehaviour
{
    private int objectPos;

    private bool isGameOver;

    public void SetObjectPos(int pos)
    {
        objectPos = pos;
    }

    public int GetObjectPos() { return objectPos; }

    public void SetGameOverbool(bool isGameOver)
    {
        this.isGameOver = isGameOver;
    }

    public bool GetGameOverbool() { return isGameOver; }

}
