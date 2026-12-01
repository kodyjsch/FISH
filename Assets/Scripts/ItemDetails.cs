using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;

public class ItemDetails : MonoBehaviour, ISelectHandler
{
    public int buttonIndex;
    public int price;
    private bool bought = false;

    private FishList fL;
    private ShopScript shop;

    [TextArea(3, 10)]
    public string ItemDesc;

    public TextMeshProUGUI displayText;

    [SerializeField] private AudioSource bloop;
    [SerializeField] private AudioSource nah;

    private void Start()
    {
        fL = GameObject.FindWithTag("list").GetComponent<FishList>();
        shop = GameObject.FindWithTag("shop").GetComponent<ShopScript>();
    }

    public void ButtonClick()
    {

        if (bought == false)
        {
            if (fL.fishCaught < price)
            {
                nah.Play();
                return;
            }
            else
            {
                bloop.Play();
                shop.ButtonEffect(buttonIndex);
                fL.fishCaught = fL.fishCaught - price;
                bought = true;
            }
        }
    }

    public void OnSelect(BaseEventData eventData)
    {
        displayText.text = ItemDesc;
    }

}
