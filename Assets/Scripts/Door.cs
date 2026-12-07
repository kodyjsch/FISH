using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class Door : MonoBehaviour
{
    [SerializeField] private GameObject textCanvas;
    [SerializeField] private TextMeshProUGUI fishText;

    [SerializeField] private GameObject transOut;
    private FishList fL;
    private GameObject shop;

    private bool inside = false;
    private bool enough = false;
    [SerializeField] private GameObject sparkles;

    void Start()
    {
        fL = GameObject.FindWithTag("list").GetComponent<FishList>();
        shop = GameObject.FindWithTag("cube");
    }

    // Update is called once per frame
    void Update()
    {
        if(fL.fishCaught >= 5)
        {
            enough = true;
            fishText.text = ("<color=#006880>Press ENTER to end the day.</color>");
            sparkles.SetActive(true);

        } else
        {
            enough = false;
            fishText.text = ((5-fL.fishCaught) + "<color=#FF5400> more fish needed.</color>");
            sparkles.SetActive(false);
        }

        if(Input.GetKeyDown(KeyCode.Return) && inside == true && enough == true)
        {
            if(fL.day2 == false)
            {
                fL.dayCount = "Day Two";
                fL.inScene = false;
                fL.fishCaught = fL.fishCaught - 5;
                StartCoroutine(islandTrans());

            } else
            {
                fL.dayCount = "Day Three";
                fL.inScene = false;
                fL.dialogueSprite = fL.merman;
                fL.dialogueSplash = fL.mermanSplash;
                fL.ShopTrig(false);
                fL.fishCaught = 0;
                StartCoroutine(islandTrans());
            }            
        }

    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            textCanvas.SetActive(true);
            inside = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            textCanvas.SetActive(false);
            inside = false;
        }
    }

    private IEnumerator islandTrans()
    {
        textCanvas.SetActive(false);
        transOut.SetActive(true);
        yield return new WaitForSeconds(0.85f);
        SceneManager.LoadScene("Transition");
    }
}
