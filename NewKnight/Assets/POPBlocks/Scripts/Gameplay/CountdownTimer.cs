using System.Collections;
using System.Collections.Generic;
using POPBlocks.Scripts;
using POPBlocks.Scripts.Items;
using UnityEngine;
using UnityEngine.UI;
using static POPBlocks.Scripts.Items.WinItem;

public class CountdownTimer : MonoBehaviour
{
    public Text countDownText;
    public GameObject backHe;
    public GameObject SuccessAndFailedWindow;
    public GameObject failedWindow;
    public GameObject successWindow;
    public Button winAgainBtn;
    public Button nextBtn;
    public Button winMainUIBtn;
    public Button failedAgainBtn;
    public Button failedMainUIBtn;
    private float countDownDuration = 60.0f;

    private float timeLeft;
    private bool showWin;//是否展示闯关成功窗口

    public delegate void MyEventHander();
    public event MyEventHander StartCountdown;

    private Coroutine countdownCoroutine; // 用于存储协程的引用

    GameUI gameUI;
    WinItem winItem;

    public void OnEnable()
    {
        WinItem.ShowWinWindow += ShowWin;
    }

    public void OnDestroy()
    {
        WinItem.ShowWinWindow -= ShowWin;
    }

    private void Start()
    {
        if (GameManager.Instance.playerData.noviceGuide == 1)
        {
            countDownText.gameObject.SetActive(false);
        }
        gameUI = new GameUI();
        winItem = new WinItem();

        timeLeft = countDownDuration;
        UpdateCountDownText();

        winMainUIBtn.gameObject.SetActive(false);
        winAgainBtn.onClick.AddListener(OnAgainBtnClick);
        nextBtn.onClick.AddListener(OnNextBtnClick);
        failedAgainBtn.onClick.AddListener(OnAgainBtnClick);
        failedMainUIBtn.onClick.AddListener(OnMainUIBtnClick);
        winMainUIBtn.onClick.AddListener(OnMainUIBtnClick);
    }
    private void Update()
    {
        // 检查backHe的状态来启动或停止倒计时
        if (backHe != null)
        {
            if (!showWin && !backHe.activeSelf && countdownCoroutine == null)
            {
                // 如果没有展示闯关成功窗口并且backHe被禁用且没有正在运行的倒计时协程，则开始倒计时
                MyEvent();
            }
            else if (backHe.activeSelf && countdownCoroutine != null)
            {
                // 如果backHe被激活且有正在运行的倒计时协程，则停止它
                StopCoroutine(countdownCoroutine);
                countdownCoroutine = null; // 重置引用
            }
        }
    }

    public void OnAgainBtnClick()
    {
        gameUI.ResetBut();
    }

    public void OnNextBtnClick()
    {
        if (GameManager.Instance._mapProgressManager.CurrentLevel == 10)
        {
            successWindow.SetActive(false);
            failedWindow.SetActive(false);
            SuccessAndFailedWindow.SetActive(false);
            winItem.ChangeScene();
        }
        else
        {
            winItem.ChangeScene();
        }
    }

    public void OnMainUIBtnClick()
    {
        failedWindow.SetActive(false);
        SuccessAndFailedWindow.SetActive(false);
        backHe.SetActive(true);
    }

    public void ShowWin()
    {
        if (GameManager.Instance.playerData.noviceGuide == 1)
        {
            winItem.ChangeScene();
            return;
        }

        if (SuccessAndFailedWindow != null && successWindow != null)
        {
            AudioController.Instance.PlaySoundByName("Success");
            showWin = true;
            SuccessAndFailedWindow.SetActive(true);
            failedWindow.SetActive(false);
            successWindow.SetActive(true);
            nextBtn.gameObject.SetActive(GameManager.Instance._mapProgressManager.CurrentLevel != 50);
            winMainUIBtn.gameObject.SetActive(GameManager.Instance._mapProgressManager.CurrentLevel == 50);

            Transform timeTextTrans = successWindow.transform.Find("Time/TimeText");
            if (timeTextTrans != null)
            {
                timeTextTrans.GetComponent<Text>().text = $"用时：{countDownDuration - timeLeft} 秒";
            }

        }
        if (countdownCoroutine != null)
        {
            StopCoroutine(countdownCoroutine);
            countdownCoroutine = null;
        }
    }

    public void MyEvent()
    {
        countdownCoroutine = StartCoroutine(CountDown());
    }

    IEnumerator CountDown()
    {
        while (timeLeft > 0)
        {
            yield return new WaitForSeconds(1f);
            timeLeft -= 1f;
            UpdateCountDownText();
        }
        if (SuccessAndFailedWindow != null)
        {
            SuccessAndFailedWindow.SetActive(true);
            successWindow.SetActive(false);
            failedWindow.SetActive(true);
            AudioController.Instance.PlaySoundByName("Fail");
        }
    }

    void UpdateCountDownText()
    {
        //int minutes = Mathf.FloorToInt(timeLeft / 60);
        //int seconds = Mathf.FloorToInt(timeLeft % 60);
        //countDownText.text = string.Format("倒计时:{0:D2}:{1:D2}", minutes, seconds);
        countDownText.text = string.Format("倒计时: {0:D2} 秒", (int)timeLeft);
    }
}
