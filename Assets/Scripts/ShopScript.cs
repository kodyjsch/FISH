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
    private Music mP;

    private bool splash;
    [SerializeField] private AudioSource fishSplash;

    [SerializeField] private TextMeshProUGUI currency;

    private bool butt0 = false;
    private bool butt2 = false;
    private bool butt4 = false;

    private void Start()
    {
        pM = GameObject.FindWithTag("list").GetComponent<PauseMenu>();
        fL = GameObject.FindWithTag("list").GetComponent<FishList>();
        mP = GameObject.FindWithTag("music").GetComponent<Music>();
    }

    private void OnEnable()
    {
        StartCoroutine(SetSelection());
    }

    private void Update()
    {
        currency.text = ("Current Fish: " + fL.fishCaught);

        if(mP == null)
        {
            mP = GameObject.FindWithTag("music").GetComponent<Music>();
        }


        if (Input.GetKeyDown(KeyCode.Backspace) || Input.GetKeyDown(KeyCode.Escape))
        {
            pM.Resume();
            pM.dialogue = false;
            mP.mainLoop.UnPause();

            if(splash == true)
            {
                splash = false;
                fishSplash.Play();
            }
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
            splash = true;
        }

        if(butt == 1)
        {
            exes[butt].SetActive(true);
            fL.rod2 = true;
            fL.AnimatorOverride(fL.V2, 2);
            fL.maxWait = 6;
            splash = true;
        }

        if (butt == 2)
        {
            exes[butt].SetActive(true);
            butt2 = true;
            fL.AnimationSpeed = 2;
            fL.qteLength = 4f;
            fL.rb = fL.puffer;
            splash = true;
        }

        if (butt == 3)
        {
            exes[butt].SetActive(true);
            fL.AnimationSpeed = 1;
            fL.qteLength = 6f;
            fL.rb = fL.disco;
            splash = true;
        }

        if (butt == 4)
        {
            fL.fishNumber = fL.fishNumber + 15;
            fL.hat1 = true;
            butt4 = true;
            exes[butt].SetActive(true);
            splash = true;
        }

        if (butt == 5)
        {
            fL.fishNumber = (fL.fishPrefabs.Count - 1);
            fL.hat2 = true;
            exes[butt].SetActive(true);
            splash = true;
        }
    }
}
