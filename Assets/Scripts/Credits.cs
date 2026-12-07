using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Credits : MonoBehaviour
{
    [SerializeField] private List<GameObject> sections;
    [SerializeField] private List<GameObject> fish;
    [SerializeField] private GameObject animHolder;

    private void Start()
    {
        StartCoroutine(credits());
    }

    private IEnumerator credits()
    {
        for(int i = 0; i < sections.Count; i++)
        {

            sections[i].SetActive(true);
            animHolder.SetActive(true);
            fish[i].SetActive(true);
            yield return new WaitForSeconds(6.5f);
            animHolder.SetActive(false);
            sections[i].SetActive(false);
            fish[i].SetActive(false);
        }

        yield return new WaitForSeconds(1.0f);
        SceneManager.LoadScene("IslandScene");
    }
}
