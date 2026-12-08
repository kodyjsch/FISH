using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ShopTrigger : MonoBehaviour
{
    private bool inRange;
    [SerializeField] private GameObject shopUI;
    [SerializeField] private GameObject floatingText;
    private PauseMenu pM;
    private GameObject caster;
    private PlayerFishing pF;
    private Music mP;

    public bool shopMan;

    private void Start()
    {
        shopMan = false;
        inRange = false;
        shopUI.SetActive(false);
        pM = GameObject.FindWithTag("list").GetComponent<PauseMenu>();
        mP = GameObject.FindWithTag("music").GetComponent<Music>();

    }

    private void OnTriggerEnter(Collider other)
    {

        if (other.CompareTag("Player"))
        {
            floatingText.SetActive(true);
            inRange = true;
            caster.SetActive(false);
        }
    }

    private void OnTriggerExit(Collider other)
    {

        if (other.CompareTag("Player"))
        {
            floatingText.SetActive(false);
            inRange = false;
            
            if(shopMan == false)
            {
               caster.SetActive(true);
            }
            
        }
    }

    private void Update()
    {
        if (SceneManager.GetActiveScene().name == "Win")
        {
            Destroy(gameObject);
        }

        if (caster == null)
        {
            caster = GameObject.FindWithTag("caster");
        }

        if(pF == null)
        {
            pF = caster.GetComponent<PlayerFishing>();
        }

        if(mP == null)
        {
            mP = GameObject.FindWithTag("music").GetComponent<Music>();
        }


        if (Input.GetKeyDown(KeyCode.Return) && inRange == true && pF.casted == false && pF.ssUP == false)
        {
            mP.mainLoop.Pause();
            shopUI.SetActive(true);
            pM.Pause(false);
            pM.dialogue = true;
        }
    }
}
