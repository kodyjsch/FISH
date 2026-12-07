using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DayCounter : MonoBehaviour
{

    private FishList fL;
    private TextMeshProUGUI dayTxt;

    // Start is called before the first frame update
    void Start()
    {
        fL = GameObject.FindWithTag("list").GetComponent<FishList>();
        dayTxt = gameObject.GetComponent<TextMeshProUGUI>();
        StartCoroutine(setInactive());
    }

    // Update is called once per frame
    void Update()
    {
        dayTxt.text = fL.dayCount;
    }

    private IEnumerator setInactive()
    {
        yield return new WaitForSeconds(3.0f);
        gameObject.SetActive(false);
    }
}
