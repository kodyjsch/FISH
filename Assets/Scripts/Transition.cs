using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Transition : MonoBehaviour
{
    private FishList fL;

    void Start()
    {
        StartCoroutine(delay());     
    }
   
    private IEnumerator delay()
    {
        yield return new WaitForEndOfFrame();

        fL = GameObject.FindWithTag("list").GetComponent<FishList>();

        if (fL.day2 == false)
        {
            fL.day2 = true;
            StartCoroutine(transIsland());
        }
        else if (fL.day2 == true)
        {
            StartCoroutine(transBoss());
        }
    }

    private IEnumerator transIsland()
    {
        yield return new WaitForSeconds(3.25f);
        fL.inScene = true;
        SceneManager.LoadScene("Island");
    }

    private IEnumerator transBoss()
    {
        yield return new WaitForSeconds(4.0f);
        fL.inScene = true;
        SceneManager.LoadScene("BOSS");
    }
   
}
