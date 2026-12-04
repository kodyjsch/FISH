using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.UI;

public class QTESys : MonoBehaviour
{

    public GameObject QTEText;
    public int num;

    public PlayerFishing pF;
    public FishReturn fR;
    private FishList fL;
    private GameObject tutorial;
    private GameObject boss;

    public List<bool> nums = new List<bool>();

    public int correct;
    public bool fail = false;

    public int QTENum;
    public int QTETurn;

    public bool TimeOut = false;
    public AudioSource oOT;

    string[] tagList = { "one", "two", "three", "four", "five", "six", "seven", "eight", "nine", "ten" };

    private GameObject mech;
    private BossMechanics bM;

    [SerializeField] private Animator QTE;
    [SerializeField] private GameObject holder;


    private void Start()
    {
        pF = GameObject.Find("Caster").GetComponent<PlayerFishing>();
        fR = GameObject.FindWithTag("bobber").GetComponent<FishReturn>();
        fL = GameObject.FindWithTag("list").GetComponent<FishList>();
        tutorial = GameObject.FindWithTag("tutorial");
        boss = GameObject.FindWithTag("boss");
        mech = GameObject.FindWithTag("mech");
        if(mech != null)
        {
            bM = mech.GetComponent<BossMechanics>();
        }

        if (tutorial != null || boss != null)
        {
            num = 3;
        } else
        {
            num = Random.Range(pF.fD.minQTE, pF.fD.maxQTE);
        }
            

        for (int i = 0; i < num; i++)
        {
            GameObject newObj = Instantiate(QTEText, transform);
            newObj.tag = tagList[i];
            nums.Add(true);
        }

        QTENum = nums.Count;

        QTE.SetFloat("Speed", fL.AnimationSpeed);
    }

    private void Update()
    {

        if (fail == true)
        {
            StartCoroutine(failed());
            
        }
        else if (correct == QTENum)
        {
            StartCoroutine(succeeded());
        }


    }

    IEnumerator failed()
    {
        QTE.SetTrigger("Fail");
        yield return new WaitForSeconds(1.5f);
        fR.sad = true;
        fR.ret = true;
        if(bM != null)
        {
           bM.LoseALife();
        }
        Destroy(holder);
    }

    IEnumerator succeeded()
    {
        QTE.SetTrigger("Win");
        yield return new WaitForSeconds(1.5f);
        fL.fishCaught = fL.fishCaught + 1;
        fR.LineReturn();
        Destroy(holder);
    }

}