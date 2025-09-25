
using DG.Tweening;
using POPBlocks.Scripts;


using System;
using System.Collections;
using System.Collections.Generic;
using System.Net;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadSceneManagerMian : MonoBehaviour
{
    //public Slider Progress;

    public GameObject uiGrid;
    public GameObject uiSkin;
    public GameObject uiSetting;
    public GameObject uiLevel;
    public GameObject Buts;

    // public GameObject mask;

    public GameObject[] GridLocks;
    public GameObject[] SkinLocks;

    //public GameObject art;
    public Image health;
    public float speed = 0.1f;
    public GameObject art;
    public Button artBtn;
    public Image[] artStarts;

    public NoviceGuideTipPanel tipPanel;
    //public  AsyncOperation operationGame;

    //public static LoadSceneManagerMian Instance;

    private void Start()
    {
        if (GameManager.Instance.playerData.playArt != 1)
        {
            art.SetActive(true);
            PlayArtAnimation();
        }
    }

    public void OnClickComic()
    {
        art.SetActive(false);
        if (GameManager.Instance.playerData.noviceGuide == 1)
        {
            //是新手，开始新手引导的提示
            tipPanel.Show();
        }
        else
        {
            tipPanel.Hide();
        }
        GameManager.Instance.SavePlayerData(GameManager.Instance.playerData.nickName, false);
    }

    public void PlayArtAnimation()
    {
        Sequence sq = DOTween.Sequence();
        sq.AppendInterval(0.5f).AppendCallback(() =>
        {
            artStarts[0].gameObject.SetActive(true);
            artStarts[0].transform.DOLocalMoveY(0, 2);
        }).AppendInterval(2)
        .AppendCallback(() =>
        {
            artStarts[1].gameObject.SetActive(true);
            artStarts[1].transform.DOLocalMoveY(0, 2);
        }).AppendInterval(2)
        .AppendCallback(() =>
        {
            artStarts[2].gameObject.SetActive(true);
            artStarts[2].transform.DOLocalMoveY(0, 2);
        }).AppendInterval(2)
        .AppendCallback(() =>
        {
            artStarts[3].gameObject.SetActive(true);
            artStarts[3].transform.DOLocalMoveY(0, 2);
        }).OnComplete(() =>
        {
            artBtn.onClick.AddListener(OnClickComic);
            GameManager.Instance.playerData.playArt = 1;
            GameManager.Instance.SavePlayerData(GameManager.Instance.playerData.nickName, false);
        });
    }

    public void StartGame()
    {

        SceneManager.LoadScene("main");
    }

    public void LevelButOnclick()
    {
        uiLevel.SetActive(true);
        Buts.SetActive(false);
        if (GameManager.Instance.isSelectNoviceGuide)
        {
            NoviceGuidePanel._instance.NextStep(MenuGuideConst.ClickBtnLevel);
        }
        // 点击选关卡的时候 就准备好game 场景
        //operationGame = SceneManager.LoadSceneAsync("game");
        //operationGame.allowSceneActivation = false;
    }

    //仅用于新手引导的最后一步
    public void LevelButOnclick2()
    {
        uiLevel.SetActive(true);
        Buts.SetActive(true);
    }

    public void LevelBackBut()
    {
        // mask.SetActive(true);
        // Invoke("Hide", 1);

        uiLevel.SetActive(false);
        Buts.SetActive(true);

        if (GameManager.Instance.isSelectNoviceGuide && GameManager.Instance.currentNoviceGuideStep == 6)
        {
            FindAnyObjectByType<Step>().Hide();
            FindAnyObjectByType<NoviceGuidePanel>().Hide();
            GameManager.Instance.isSelectNoviceGuide = false;
        }
    }
    public void GridBut()
    {
        // mask.SetActive(true);
        //  Invoke("Hide", 1);
        OpenLock();

        uiGrid.SetActive(true);
        Buts.SetActive(false);
    }

    public void GariBackBut()
    {
        // mask.SetActive(true);
        // Invoke("Hide", 1);

        uiGrid.SetActive(false);
        Buts.SetActive(true);
    }


    public void SkinBut()
    {
        // mask.SetActive(true);
        // Invoke("Hide", 1);

        OpenLock();
        uiSkin.SetActive(true);
        Buts.SetActive(false);
    }

    public void SkinBackBut()
    {
        //  mask.SetActive(true);
        //  Invoke("Hide", 1);

        uiSkin.SetActive(false);
        Buts.SetActive(true);
    }

    public void SettingBut()
    {
        //   mask.SetActive(true);
        //  Invoke("Hide", 1);

        uiSetting.SetActive(true);
        //Buts.SetActive(false);
    }

    public void SettingBackBut()
    {
        // mask.SetActive(true);
        //  Invoke("Hide", 1);
        uiSetting.SetActive(false);
        Buts.SetActive(true);
    }

    public void OpenLock()
    {
        if (GameManager.Instance.playerData.haveReceivedReward10 == 1)
        {
            GridLocks[0].SetActive(false);
            SkinLocks[0].SetActive(false);
        }
        if (GameManager.Instance.playerData.haveReceivedReward20 == 1)
        {
            GridLocks[1].SetActive(false);
            SkinLocks[1].SetActive(false);
        }
        if (GameManager.Instance.playerData.haveReceivedReward30 == 1)
        {
            GridLocks[2].SetActive(false);
            SkinLocks[2].SetActive(false);
        }

        if (GameManager.Instance.playerData.haveReceivedReward40 == 1)
        {
            GridLocks[3].SetActive(false);
            SkinLocks[3].SetActive(false);
        }

        if (GameManager.Instance.playerData.haveReceivedReward50 == 1)
        {
            GridLocks[4].SetActive(false);
            SkinLocks[4].SetActive(false);
        }
    }
}
