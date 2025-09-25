using System.Collections;
using System.Collections.Generic;
using POPBlocks.Scripts;
using UnityEngine;

public class NoviceGuidePanel : View
{
    private GuideController guideController;
    private Step[] steps;
    private int currentStep;
    private Canvas canvas;

    public static NoviceGuidePanel _instance;
    private void Awake()
    {
        _instance = this;   
        guideController = GetComponent<GuideController>();
        canvas = transform.GetComponentInParent<Canvas>();
        InitSteps();
    }

    //初始化所有的步骤
    private void InitSteps()
    {
        steps = new Step[transform.childCount];
        for (int i = 0; i < transform.childCount; i++)
        {
            steps[i] = transform.GetChild(i).GetComponent<Step>();
        }
    }

    //执行某一个步骤
    public void ExcuteStep(int step)
    {
        HideAllSteps();
        Show();
        currentStep = step;
        if (step >= 0 && step < steps.Length)
        {
            steps[step].Excute(guideController, canvas, currentStep);
        }
        if (step == 6)
        {
            GameManager.Instance.playerData.noviceGuide = 0;
        }
    }

    public void NextStep(string eventName)
    {
        //Debug.Log("eventName:" + eventName);
        if (eventName == steps[this.currentStep].EventName)
        {
            this.currentStep++;
            ExcuteStep(this.currentStep);
        }
    }
    //隐藏所有的步骤
    private void HideAllSteps()
    {
        for (int i = 0; i < steps.Length; i++)
        {
            steps[i].Hide();
        }
    }

    public int GetCurrentStep()
    {
        return this.currentStep;
    }
}
