using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using POPBlocks.Scripts;
using POPBlocks.Scripts.Items;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameUI : MonoBehaviour
{
    public GameObject GridWindows;
    public GameObject SkinWindows;
    public GameObject uiHe;
    public CanvasGroup panelCanvasGroup;
    public CanvasGroup TipsCanvasGroup;

    public GameObject artEnd;
    public Button artEndBtn;
    public Image[] artEnds;
    public GameObject TopPanel;
    public GameObject upArrow;
    public GameObject downArrow;
    public GameObject leftArrow;
    public GameObject rightArrow;

    private void Start()
    {
    }

    public void OnEnable()
    {
        WinItem.ValueChangewinShow += ShowGirdWindowns; 
    }

    private void OnDisable()
    {
        WinItem.ValueChangewinShow -= ShowGirdWindowns;
    }

    private void Update()
    {
        if (PlayerPrefs.GetInt(GameManager.Instance.playerData.nickName + "PlayArtEnd", 0) == 1)
        {
            TopPanel.SetActive(false);
            artEnd.SetActive(true);
            PlayArtAnimation();
        }
    }

    public void OnClickComic()
    {
        TopPanel.SetActive(true);
        artEnd.SetActive(false);
        uiHe.SetActive(true);
    }

    public void HideOrShowTopPanel(bool isActive)
    {
        TopPanel.SetActive(isActive);
    }
    public void PlayArtAnimation()
    {
        Sequence sq = DOTween.Sequence();
        sq.AppendInterval(0.5f).AppendCallback(() =>
        {
            artEnds[0].gameObject.SetActive(true);
            artEnds[0].transform.DOLocalMoveY(0, 2);
        }).AppendInterval(2)
        .AppendCallback(() =>
        {
            artEnds[1].gameObject.SetActive(true);
            artEnds[1].transform.DOLocalMoveY(0, 2);
        }).AppendInterval(2)
        .AppendCallback(() =>
        {
            artEnds[2].gameObject.SetActive(true);
            artEnds[2].transform.DOLocalMoveY(0, 2);
        }).AppendInterval(2)
        .AppendCallback(() =>
        {
            artEnds[3].gameObject.SetActive(true);
            artEnds[3].transform.DOLocalMoveY(0, 2);
        }).OnComplete(() =>
        {
            artEndBtn.onClick.AddListener(OnClickComic);
            GameManager.Instance.playerData.playArtEnd = 0;
            GameManager.Instance.playerData.havePlayArtEnd = 1;
            GameManager.Instance.SavePlayerData(GameManager.Instance.playerData.nickName, false);
        });
    }

    private void ShowGirdWindowns(int currentLevel)
    {
        Instantiate(GridWindows,this.transform);
        if (currentLevel == 10)
        {
            GameManager.Instance.playerData.haveReceivedReward10 = 1;
        }
        if (currentLevel == 20)
        {
            GameManager.Instance.playerData.haveReceivedReward20 = 1;
        }
        if (currentLevel == 30)
        {
            GameManager.Instance.playerData.haveReceivedReward30 = 1;
        }
        if (currentLevel == 40)
        {
            GameManager.Instance.playerData.haveReceivedReward40 = 1;
        }
        if (currentLevel == 50)
        {
            GameManager.Instance.playerData.haveReceivedReward50 = 1;
        }
        GameManager.Instance.SavePlayerData(GameManager.Instance.playerData.nickName, false);
    }

    public void BackBut()
    {
        // SceneManager.LoadSceneAsync("main");
        uiHe.SetActive(true);
    }


    public void ResetBut()
    {
       // GameManager.Instance.openNextLevel = true;


        GameManager.Instance._mapProgressManager.CurrentLevel = GameManager.Instance._mapProgressManager.CurrentLevel+0;

        SceneManager.LoadSceneAsync("game");
    }


    public void SureBut()
    {
        GameManager.Instance.playerData.unlockLevelIndex = 10;
        GameManager.Instance.playerData.haveBuy50 = 1;
        GameManager.Instance.SavePlayerData(GameManager.Instance.playerData.nickName, false);
        panelCanvasGroup.alpha = 0;
        panelCanvasGroup.interactable = false;
        panelCanvasGroup.blocksRaycasts = false;
        TipsCanvasGroup.alpha = 0;
        TipsCanvasGroup.interactable = false;
        TipsCanvasGroup.blocksRaycasts = false;
        GameManager.Instance.openNextLevel = true;
        GameManager.Instance._mapProgressManager.CurrentLevel++;
        SceneManager.LoadSceneAsync("game");
    }

    public void CanleBut()
    {
        GameManager.Instance.openNextLevel = false;
        GameManager.Instance._mapProgressManager.CurrentLevel = 10;
        GameManager.Instance.playerData.unlockLevelIndex = 9;
        GameManager.Instance.SavePlayerData(GameManager.Instance.playerData.nickName, false);
        panelCanvasGroup.alpha = 0;
        panelCanvasGroup.interactable = false;
        panelCanvasGroup.blocksRaycasts = false;
        TipsCanvasGroup.alpha = 0;
        TipsCanvasGroup.interactable = false;
        TipsCanvasGroup.blocksRaycasts = false;
        BackBut();
    }

    public void ShowOrHideArrow(string arrowName, bool isShow)
    {
        if(arrowName == "up")
        {
            upArrow.SetActive(isShow);
        }
        if (arrowName == "down")
        {
            downArrow.SetActive(isShow);
        }
        if (arrowName == "left")
        {
            leftArrow.SetActive(isShow);
        }
        if (arrowName == "right")
        {
            rightArrow.SetActive(isShow);
        }
    }

    public bool CheckIsShowArrow()
    {
        return upArrow.activeSelf || downArrow.activeSelf || leftArrow.activeSelf || rightArrow.activeSelf;
    }
}
