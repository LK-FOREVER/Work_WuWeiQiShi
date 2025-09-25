using POPBlocks.Scripts;
using POPBlocks.Scripts.Items;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Step : View
{
    public string EventName;
    public RectTransform target;
    public GuideType guideType = GuideType.Circle;
    public float scale = 1;
    public float scaleTime = 1;
    public TranslateType translateType = TranslateType.Direct;
    public float transTime = 1;

    public RectTransform targetPos;
    private GuideController guideController;
    public Canvas targetCanvas;
    private int currentStep;

    public event Action hideStep7;
    private void Start()
    {
        hideStep7 += HideStep;
    }

    public void HideStep()
    {
        gameObject.SetActive(false);
    }

    IEnumerator delayHideStep6()
    {
        yield return new WaitForSeconds(2.0f);
        if (GameManager.Instance.isSelectNoviceGuide && GameManager.Instance.currentNoviceGuideStep == 6)
        {
            Hide();
            transform.parent.GetComponent<NoviceGuidePanel>().Hide();
            GameManager.Instance.isSelectNoviceGuide = false;
        }
    }

    public void Excute(GuideController guideController, Canvas canvas, int currentStep)
    {
        //显示当前步骤
        Show();
        if (currentStep == 6)
        {
            StartCoroutine(delayHideStep6());
            return;
        }
        this.currentStep = currentStep;
        this.guideController = guideController;
        if (currentStep == 3 || currentStep == 4 || currentStep == 5)
        {
            if (targetPos.Find("TipFinger"))
            {
                targetPos.Find("TipFinger").gameObject.SetActive(false);
            }
        }

        //进行引导
        guideController.Guide(canvas, target, guideType, scale, scaleTime, translateType, transTime);

        if (targetPos != null && guideController != null)
        {
            //赋值位置
            targetPos.localPosition = guideController.Center;
        }

        if (this.target == null && (currentStep == 2 || currentStep == 4))
        {
            this.target = (RectTransform)FindObjectOfType<Player>().transform.Find("Sprite/Canvas/Image").transform;

            // 获取目标物体的世界坐标
            Vector3 worldPosition = this.target.position;

            // 获取用于转换的相机
            Camera camera = Camera.main;

            if (camera != null)
            {
                // 将世界坐标转换为屏幕坐标
                Vector3 screenPosition = camera.WorldToScreenPoint(worldPosition);

                // 屏幕坐标的z值对于UI元素通常不重要，但为了确保正确，可以设置为0
                screenPosition.z = 0f;

                // 将屏幕坐标转换为Canvas的本地坐标
                Vector2 localPosition;
                if (RectTransformUtility.ScreenPointToLocalPointInRectangle(targetCanvas.transform as RectTransform, screenPosition, targetCanvas.worldCamera, out localPosition))
                {
                    // 设置UI元素的anchoredPosition
                    targetPos.anchoredPosition = localPosition;
                }
            }

            if (currentStep == 4)
            {
                StartCoroutine(delayShowStep6());
            }
        }

        if (this.target == null && currentStep == 3)
        {
            this.target = (RectTransform)GameObject.Find("PlayerMoveDirection").transform;
            targetPos.anchoredPosition = this.target.localPosition;
        }

        if (this.target == null && currentStep == 5)
        {
            this.target = (RectTransform)FindObjectOfType<WinItem>().transform.Find("Sprite/Canvas/Image").transform;

            // 获取目标物体的世界坐标
            Vector3 worldPosition = this.target.position;

            // 获取用于转换的相机
            Camera camera = Camera.main;

            if (camera != null)
            {
                // 将世界坐标转换为屏幕坐标
                Vector3 screenPosition = camera.WorldToScreenPoint(worldPosition);

                // 屏幕坐标的z值对于UI元素通常不重要，但为了确保正确，可以设置为0
                screenPosition.z = 0f;

                // 将屏幕坐标转换为Canvas的本地坐标
                Vector2 localPosition;
                if (RectTransformUtility.ScreenPointToLocalPointInRectangle(targetCanvas.transform as RectTransform, screenPosition, targetCanvas.worldCamera, out localPosition))
                {

                    // 设置UI元素的anchoredPosition
                    targetPos.anchoredPosition = localPosition;
                }
            }
            GameManager.Instance.isNoviceGuideStep4 = false;
        }
    }

    public void OnClickArrowBtn()
    {
        if (GameManager.Instance.isSelectNoviceGuide && GameManager.Instance.currentNoviceGuideStep == 3)
        {
            GameManager.Instance.currentNoviceGuideStep = 4;
        }
    }
    //IEnumerator delayShowStep5()
    //{
    //    yield return new WaitForSeconds(3.0f);
    //    GameManager.Instance.currentNoviceGuideStep = 4;
    //}

    IEnumerator delayShowStep6()
    {
        yield return new WaitForSeconds(5.0f);
        GameManager.Instance.currentNoviceGuideStep = 5;
    }
    private void Update()
    {
        //if (targetPos != null && guideController != null)
        //{
        //    //赋值位置
        //    targetPos.localPosition = guideController.Center;
        //}

        //if (this.target == null && currentStep == 2)
        //{
        //    try
        //    {
        //        this.target = (RectTransform)FindObjectOfType<Player>().transform.Find("Sprite/Canvas/Image").transform;
        //    }
        //    catch
        //    {

        //    }
        //}
        try
        {
            GameObject.Find("upArrow").transform.GetComponent<Button>().onClick.AddListener(OnClickArrowBtn);
        }
        catch
        {

        }
    }
}
