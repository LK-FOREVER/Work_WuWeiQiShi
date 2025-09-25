using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using POPBlocks.Scripts;
using UnityEngine.SceneManagement;
public class KnightLevelSelect : MonoBehaviour
{
    public TMP_Text Number;
    //public GameObject mask;
    // AsyncOperation operation;

    //  private GameObject temp;
    CountdownTimer countdownTimer;
    private void Start()
    {
        countdownTimer = new CountdownTimer();
    }
    public void LevelSelectBut()
    {

        //temp=  Instantiate(mask, GameObject.Find("MainMenuBg").transform);
        //temp.SetActive(true);

        GameManager.Instance.openNextLevel = true;
        GameManager.Instance._mapProgressManager.CurrentLevel = int.Parse(Number.text.ToString());

        //  operation = SceneManager.LoadSceneAsync("game");
        // operation.allowSceneActivation = false;

        // // Invoke("AddScene",0.5f);
        //  //  Invoke("RemoveMask", 1f);

        //operation.allowSceneActivation = true;
        //  
        PlayerPrefs.SetString("strItemTag", "null");

        PlayerPrefs.SetInt("UIhe", 1);
        if (GameManager.Instance.isSelectNoviceGuide && GameManager.Instance.currentNoviceGuideStep == 6)
        {
            FindAnyObjectByType<Step>().Hide();
            FindAnyObjectByType<NoviceGuidePanel>().Hide();
            GameManager.Instance.isSelectNoviceGuide = false;
        }
        if (GameManager.Instance.isSelectNoviceGuide)
        {
            GameManager.Instance.currentNoviceGuideStep = 2;
        }

        SceneManager.LoadSceneAsync("game");
    }


    //private void AddScene()
    //{


    //    operation.allowSceneActivation = true;


    //}


    //private void RemoveMask()
    //{

    //    if (mask != null)
    //    {
    //        Destroy(mask);
    //    }
    //}
}
