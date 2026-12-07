using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOver : MonoBehaviour
{
    private FishList fL;
    private GameObject FList;
    [SerializeField] private GameObject Out;

    private void Start()
    {
        fL = GameObject.FindWithTag("list").GetComponent<FishList>();
    }
    public void TryAgain()
    {
        StartCoroutine(again());
    }

    public void Quit()
    {
        FList = GameObject.FindWithTag("list");
        Destroy(FList);
        SceneManager.LoadScene("IslandScene");
    }

    private IEnumerator again()
    {
        Out.SetActive(true);
        yield return new WaitForSeconds(1.267f);
        fL.fishCaught = 0;
        fL.inScene = true;
        SceneManager.LoadScene("Boss");
    }
}
