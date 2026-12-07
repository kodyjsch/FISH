using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class OpenGame : MonoBehaviour
{

    [SerializeField] private GameObject transition;
    public void playGame()
    {
        StartCoroutine(startGame());
    }

    public void Endless()
    {
        SceneManager.LoadScene("Endless");
    }

    public void credits()
    {
        SceneManager.LoadScene("Credits");
    }

    public void die()
    {
        Application.Quit();
    }

    public void MM()
    {
        SceneManager.LoadScene("IslandScene");
    }

    private IEnumerator startGame()
    {
        transition.SetActive(true);
        yield return new WaitForSeconds(1.267f);
        SceneManager.LoadScene("Island");
    }
}
