using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class SecondTut : MonoBehaviour
{
    public List<string> secondLines;
    public List<string> secondSecondLines;
    [SerializeField] private TextMeshProUGUI txt;
    [SerializeField] private GameObject txtObj;
    private bool started = false;
    private FishList fL;
    private GameObject caster;
    private ShopTrigger shop;
    private PauseMenu pM;
    [SerializeField] private GameObject sparkles;
    private bool pS = false;

    private void Start()
    {
        fL = GameObject.FindWithTag("list").GetComponent<FishList>();
        caster = GameObject.FindWithTag("caster");
        shop = GameObject.FindWithTag("ShopTrigger").GetComponent<ShopTrigger>();
        pM = GameObject.FindWithTag("list").GetComponent<PauseMenu>();
    }

    private void Update()
    {
        if(Input.GetMouseButtonDown(0) && started == false)
        {
            fL.fishCaught = 1;
            started = true;
            StartCoroutine(secondTut());
        }

        if(started == true && shop.shopMan == true)
        {
            caster.SetActive(false);
        }

        if(started == true && shop.shopMan == false && pM.isPaused == false && pS == false)
        {
            StartCoroutine(postShop());
            pS = true;
        }
    }

    private IEnumerator secondTut()
    {
        caster.SetActive(false);
        shop.shopMan = true;
        sparkles.SetActive(true);

        for (int i = 0; i < (secondLines.Count); i++)
        {
            txt.text = secondLines[i];
            txtObj.SetActive(true);
            yield return new WaitForSeconds(4.0f);
            txtObj.SetActive(false);
            yield return new WaitForSeconds(2.0f);
        }        
    }

    private IEnumerator postShop()
    {
        for (int j = 0; j < (secondSecondLines.Count); j++)
        {
            txt.text = secondSecondLines[j];
            txtObj.SetActive(true);
            yield return new WaitForSeconds(4.0f);
            txtObj.SetActive(false);
            yield return new WaitForSeconds(2.0f);
        }

        Destroy(gameObject);
    }

    
}
