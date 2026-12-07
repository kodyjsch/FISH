using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DayCountActivator : MonoBehaviour
{
    [SerializeField] private GameObject dC;
    private FishList fL;
    private Music mP;

    void Start()
    {
        fL = GameObject.FindWithTag("list").GetComponent<FishList>();
        mP = GameObject.FindWithTag("music").GetComponent<Music>();
    }

    // Update is called once per frame
    void Update()
    {
        if(fL.tutOver == true && fL.day2 == false)
        {
            StartCoroutine(setDayCount());            
        }
    }

    private IEnumerator setDayCount()
    {
        mP.mainLoop.Pause();
        dC.SetActive(true);
        fL.tutOver = false;
        yield return new WaitForSeconds(2.5f);
        mP.mainLoop.UnPause();
    }
}
