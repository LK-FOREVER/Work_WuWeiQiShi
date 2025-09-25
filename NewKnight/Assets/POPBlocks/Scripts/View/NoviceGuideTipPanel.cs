using POPBlocks.Scripts;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NoviceGuideTipPanel : View
{
    public NoviceGuidePanel noviceGuidePanel;
    public void OnBtnSkipClick()
    {
        Hide();
        GameManager.Instance.playerData.noviceGuide = 0;
        Debug.Log("GameManager.Instance.playerData.noviceGuide:" + GameManager.Instance.playerData.noviceGuide);
    }

    public void OnBtnEnterClick()
    {
        //开始引导执行第一步
        noviceGuidePanel.gameObject.SetActive(true);
        noviceGuidePanel.ExcuteStep(1);
        Hide();

        //标记玩家选则了新手引导
        GameManager.Instance.isSelectNoviceGuide = true;
    }
}
