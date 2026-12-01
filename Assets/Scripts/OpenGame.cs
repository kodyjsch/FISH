using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class OpenGame : MonoBehaviour
{
    public void playGame()
    {
        SceneManager.LoadScene("Island");
    }

    public void Endless()
    {

    }
    public void credits()
    {

    }

    public void die()
    {
        Application.Quit();
    }
}
