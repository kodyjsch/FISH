using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SparklesKill : MonoBehaviour
{
    private bool entered;

    private void Start()
    {
        entered = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            entered = true;
        }        
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            entered = false;
        }
    }

    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.Return) && entered == true)
        {
            Destroy(gameObject);
        }
    }
}
