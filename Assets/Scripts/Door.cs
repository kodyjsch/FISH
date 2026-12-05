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
            fishText.text = (fL.fishCaught + "<color=#006880>/5 Fish needed.\n\nPress ENTER to end the day.</color>");
        } else
        {
            enough = false;
            fishText.text = (fL.fishCaught + "<color=#FF5400>/5 Fish needed.</color>");
        }

        if(Input.GetKeyDown(KeyCode.Return) && inside == true && enough == true)
        {
            if(fL.day2 == false)
            {
                fL.inScene = false;
                fL.fishCaught = fL.fishCaught - 5;
                StartCoroutine(islandTrans());

            } else
            {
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
        yield return new WaitForSeconds(0.55f);
        SceneManager.LoadScene("Transition");
    }
}
