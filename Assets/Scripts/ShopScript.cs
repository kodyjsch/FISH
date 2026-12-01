using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public class ShopScript : MonoBehaviour
{
    [SerializeField] private GameObject[] buttons;
    [SerializeField] private Button[] butts;
    [SerializeField] private GameObject[] exes;
    private PauseMenu pM;
    private FishList fL;

    private static GameObject shop;

    [SerializeField] private TextMeshProUGUI currency;

    private bool butt0 = false;
    private bool butt2 = false;
    private bool butt4 = false;

    private void Start()
    {
        if(shop != null)
        {
            Destroy(gameObject);
        } else
        {
            shop = gameObject;
        }

        pM = GameObject.FindWithTag("list").GetComponent<PauseMenu>();
        fL = GameObject.FindWithTag("list").GetComponent<FishList>();
    }

    private void OnEnable()
    {
        StartCoroutine(SetSelection());
    }

    private void Update()
    {
        currency.text = ("Current Fish: " + fL.fishCaught);


        if (Input.GetKeyDown(KeyCode.Backspace))
        {
            pM.Resume();
            pM.dialogue = false;
            gameObject.SetActive(false);
        }

        if(fL.day2 == true)
        {
            if(butt0 == true)
            {
                buttons[1].SetActive(true);
            }

            if (butt2 == true)
            {
                buttons[3].SetActive(true);
            }

            if (butt4 == true)
            {
                buttons[5].SetActive(true);
            }

        }

    }

    private IEnumerator SetSelection()
    {
        EventSystem.current.SetSelectedGameObject(null);
        yield return new WaitForEndOfFrame();
        EventSystem.current.SetSelectedGameObject(buttons[0].gameObject);
    }

   

    public void ButtonEffect(int butt)
    {
        if(butt == 0)
        {
            exes[butt].SetActive(true);
            butt0 = true;
            fL.AnimatorOverride(fL.V1, 1);
            fL.rod1 = true;
            fL.maxWait = 11;
        }

        if(butt == 1)
        {
            exes[butt].SetActive(true);
            fL.rod2 = true;
            fL.AnimatorOverride(fL.V2, 2);
            fL.maxWait = 6;
        }

        if (butt == 2)
        {
            exes[butt].SetActive(true);
            butt2 = true;
            fL.AnimationSpeed = 2;
            fL.qteLength = 4f;
            fL.rb = fL.puffer;
        }

        if (butt == 3)
        {
            exes[butt].SetActive(true);
            fL.AnimationSpeed = 1;
            fL.qteLength = 6f;
            fL.rb = fL.disco;
        }

        if (butt == 4)
        {
            fL.fishNumber = fL.fishNumber + 15;
            fL.hat1 = true;
            butt4 = true;
            exes[butt].SetActive(true);
        }

        if (butt == 5)
        {
            fL.fishNumber = fL.fishPrefabs.Count;
            fL.hat2 = true;
            exes[butt].SetActive(true);            
        }
    }
}
