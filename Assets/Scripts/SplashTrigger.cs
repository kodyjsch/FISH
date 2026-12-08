using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class SplashTrigger : MonoBehaviour
{
    private FishReturn fRet;
    private FishList fList;
    private PlayerFishing plFish;
    private FishDetails fD;

    public Image SplashSprite;
    public TextMeshProUGUI Name;
    public TextMeshProUGUI Zinger;

    public GameObject screen;
    private bool destroy = false;

    public Canvas counter;
    public spawnFish sF;

    public AudioSource aS;

    public Animator arms;
    public Animator splash;

    private GameObject bob;

    private bool mA = false;

    private bool evilBug;

    [SerializeField] private GameObject secondTut;
    private bool second = false;

    private void Start()
    {
        fList = GameObject.Find("FISH LIST (FLIST)").GetComponent<FishList>();
        plFish = GameObject.Find("Caster").GetComponent<PlayerFishing>();
        sF = counter.GetComponent<spawnFish>();

        evilBug = true;
    }

    private void Update()
    {      

        if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Return))
        {

            if (screen.activeInHierarchy)
            {
                StopCoroutine(killFish());
                arms.ResetTrigger("Reel");
                arms.SetTrigger("Idle");
                screen.SetActive(false);
                destroy = false;
                StartCoroutine(Cast());
                plFish.ssUP = false;
            }

            if(mA == true)
            {
                arms.ResetTrigger("Reel");
                arms.SetTrigger("Idle");
                mA = false;
                StartCoroutine(Cast());
            }            
        }

        bob = GameObject.FindWithTag("bobber");

        if(bob != null)
        {
            evilBug = false;
            fRet = bob.GetComponent<FishReturn>();
        } else
        {
            evilBug = true;
        }

    }

    private void OnTriggerEnter(Collider other)
    {        

        if (plFish.reel.isPlaying)
        {
            plFish.reel.Stop();
        }

        if (other.CompareTag("Manmer"))
        {
            aS.Play();
            Instantiate(fList.dialogueSplash);
            mA = true;
            Destroy(bob);
        }
        else if (other.CompareTag("fish") && destroy == false)
        {
            fRet.rb.velocity *= 0.05f;
            fRet.speed = 10;

            if(second == false && fList.day2 == false)
            {
                second = true;
                secondTut.SetActive(true);
            }

            aS.Play();
            fD = other.GetComponent<FishDetails>();
            destroy = true;
            sF.spawn(fD.counter);

            if (fList.firstCatch[fRet.chosenFish] == false)
            {
                plFish.ssUP = true;
                fList.firstCatch[fRet.chosenFish] = true;
                SplashSprite.sprite = fD.splash;
                Name.text = fD.fishName;
                Zinger.text = fD.zinger;
                screen.SetActive(true);
                Destroy(bob);

            } else
            {
                StartCoroutine(killFish());
            }
                        
        } else if (destroy == false && evilBug == false)
        {
            if(fRet.sad == true)
            {
                fRet.speed = 15;
                destroy = true;
                StartCoroutine(killFish());
            }
        }

    }

    IEnumerator killFish()
    {
        yield return new WaitForSeconds(1.5f);
        Destroy(bob);
        if (plFish.reel.isPlaying)
        {
            plFish.reel.Stop();
        }
        arms.ResetTrigger("Reel");
        arms.SetTrigger("Idle");
        plFish.casted = false;
        plFish.QTE = false;
        destroy = false;
    }

    IEnumerator Cast()
    {
        yield return null;
        plFish.casted = false;
        plFish.QTE = false;
    }

}
