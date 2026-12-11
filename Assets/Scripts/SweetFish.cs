using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SweetFish : MonoBehaviour
{
    private static GameObject sweetFish;
    public AudioSource sF;
    public float delayTime;
    void Start()
    {
        if(sweetFish != null)
        {
            DestroyImmediate(gameObject);
        } else
        {
            sweetFish = gameObject;
        }


        DontDestroyOnLoad(gameObject);

        StartCoroutine(playSweetFish(delayTime));
    }

    void Update()
    {
        if (SceneManager.GetActiveScene().name == "Island")
        {
            Destroy(gameObject);
        }

        if (SceneManager.GetActiveScene().name == "Endless")
        {
            Destroy(gameObject);
        }
    }

    private IEnumerator playSweetFish(float delay)
    {
        yield return new WaitForSeconds(delay);
        sF.Play();
    }    
}
