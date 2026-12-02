using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShopStay : MonoBehaviour
{
    public static ShopStay shop;

    void Awake()
    {
        if(shop == null)
        {
            shop = this;
            DontDestroyOnLoad(gameObject);

        } else
        {
            DestroyImmediate(gameObject);
        }
        
    }

}
