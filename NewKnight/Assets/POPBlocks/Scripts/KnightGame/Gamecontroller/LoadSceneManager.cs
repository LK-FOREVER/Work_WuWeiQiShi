
using DG.Tweening;
using POPBlocks.Scripts;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Net;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
//using UnityEngine.UIElements;

public class LoadSceneManager : MonoBehaviour
{
    public Slider Progress;
    public Image health;
    public Image[] artEnds;
    float totalTime = 1;
    float timer = 0;
    bool isStartTimer = false;
    public float speed = 0.1f;
    public Button startGameBut;
    private bool isContinue = false;
    public GameObject antiAddictionTips;//防沉迷弹窗
    public Button IKnowBtn;//防沉迷弹窗“我知道了”按钮

    private void Start()
    {
        //健康公告
        health.gameObject.SetActive(true);
        Sequence sq = DOTween.Sequence();
        sq.AppendInterval(5)
            .Append(
            health.DOFade(0, 3).SetEase(Ease.OutQuint)

            ).AppendInterval(0.1f)
            .OnComplete(() =>
            {
                health.gameObject.SetActive(true);
            });

        startGameBut.onClick.AddListener(StartBut);

        if (IKnowBtn != null)
        {
            IKnowBtn.onClick.AddListener(() => OnClickKnowBtn());
        }

        if (PlayerPrefs.GetInt("ExitGame", 0) == 1)
        {
            antiAddictionTips.SetActive(true);
            PlayerPrefs.SetInt("ExitGame", 0);
        }
        else
        {
            //健康公告
            health.gameObject.SetActive(true);
            Sequence sq1 = DOTween.Sequence();
            sq1.AppendInterval(5)
                .Append(
                health.DOFade(0, 3).SetEase(Ease.OutQuint)

                ).AppendInterval(0.1f)
                .OnComplete(() =>
                {
                    health.gameObject.SetActive(true);
                });
        }
    }

    public void StartBut()
    {
#if UNITY_EDITOR
        // 点击开始按钮后，开始加载下一个场景
        string str = "{\"adult_level\":\"high\",\"is_holiday\":\"false\",\"user_id\":\"123456789\",\"nickname\":\"q735105511\",\"timestamp\":\"2024-11-19T09:15:00Z\"}";
        LoginParam param = JsonUtility.FromJson<LoginParam>(str);
        GameManager.Instance.Init(param);
        isStartTimer = true;
        StartCoroutine(GameProgress());

#elif UNITY_ANDROID
     // Android平台SDK调用
      AndroidJavaClass unityPlayerClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
      AndroidJavaObject unityActivity = unityPlayerClass.GetStatic<AndroidJavaObject>("currentActivity");
      unityActivity.Call("login");
#endif
    }


    //SDK回调
    public void LoginCallBack(string str)
    {
        Debug.Log(str);
        LoginParam param = JsonUtility.FromJson<LoginParam>(str);

        if (Convert.ToInt32(param.adult_level) == 0 || Convert.ToInt32(param.adult_level) == 1)
        {
            return;
        }
        else if (Convert.ToInt32(param.adult_level) == 2)
        {
            GameManager.Instance.ExitGameSDK(param.timestamp);
        }

        DataInfo.nickname = param.nickname;
        DataInfo.adult_level = Convert.ToInt32(param.adult_level);
        GameManager.Instance.Init(param);

        isStartTimer = true;

        // 登陆信息返回后，开始加载下一个场景

        StartCoroutine(GameProgress());
    }

    IEnumerator GameProgress()
    {
        //yield return null;
        //Progress.gameObject.SetActive(true);
        //// AsyncOperation operation = SceneManager.LoadSceneAsync("main");
        //AsyncOperation operation = SceneManager.LoadSceneAsync("game");
        //operation.allowSceneActivation = false;
        //PlayerPrefs.SetInt("UIhe", 0);
        //while (isStartTimer)
        //{
        //    timer += Time.deltaTime * 1;
        //    Progress.value = timer;

        //    if (timer >= totalTime)
        //    {
        //        operation.allowSceneActivation = true;
        //        Progress.value = 1;
        //        isStartTimer = false;
        //        timer = 0;

        //    }
        //    yield return null;
        //}

        //重置进度条
        Progress.gameObject.SetActive(true);
        Progress.value = 0;
        AsyncOperation asyncLoad;
        PlayerPrefs.SetInt("UIhe", 0);

        while (isStartTimer)
        {
            timer += Time.deltaTime * 1;
            Progress.value = timer;

            if (timer >= totalTime)
            {
                asyncLoad = SceneManager.LoadSceneAsync("game", LoadSceneMode.Single);
                Progress.value = 1;
                isStartTimer = false;
                timer = 0;
            }
            yield return null;
        }

        //等待场景加载
        //while (!asyncLoad.isDone)
        //{
        //    //更新进度条
        //    Progress.value = asyncLoad.progress;

        //    //等待一帧以更新UI
        //    yield return null;

        //}
    }

    public void StartGame()
    {
        SceneManager.LoadScene("main");
    }

    private void OnClickKnowBtn()
    {
        antiAddictionTips.SetActive(false);
    }
}
