using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject pauseMenuUI;
    [SerializeField] private GameObject gridMenu;
    [SerializeField] private GameObject carouselView;

    private GameObject caster;
    private FishList fL;
    private Music mP;

    public bool isPaused = false;
    public bool dialogue = false;

    private void Start()
    {
        fL = GameObject.FindWithTag("list").GetComponent<FishList>();
    }

    void Update()
    {
        if(caster == null)
        {
            caster = GameObject.FindWithTag("caster");
        }


        if(dialogue == true)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.Tab))
        {
            if (isPaused)
            {
                Resume();
            }
            else
            {
                Pause(true);
            }
        }

        if(Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Backspace))
        {
            if (isPaused)
            {
                Resume();
            }
        }

    }

    public void Resume()
    {
        if(pauseMenuUI.activeInHierarchy)
        {
            pauseMenuUI.SetActive(false);
        }
        fL.ShopTrig(true);
        caster.SetActive(true);
        Time.timeScale = 1f;          
        isPaused = false;
    }

    public void Pause(bool menu)
    {

        if(menu == true)
        {
            pauseMenuUI.SetActive(true);
            gridMenu.SetActive(true);
            carouselView.SetActive(false);
        }
        fL.ShopTrig(false);
        caster.SetActive(false);
        Time.timeScale = 0f;          
        isPaused = true;
    }
}
