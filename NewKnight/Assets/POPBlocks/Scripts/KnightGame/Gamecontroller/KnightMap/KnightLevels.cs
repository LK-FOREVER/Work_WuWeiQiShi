using POPBlocks.Scripts;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class KnightLevels : MonoBehaviour
{
    // 过关
    public GameObject levelsPanle;
    private Button[] LevelSelectbuttons;
    int unlockLevelIndex;


    private void Start()
    {
        unlockLevelIndex = PlayerPrefs.GetInt(GameManager.Instance.playerData.nickName+ "unlockLevelIndex");

        LevelSelectbuttons = new Button[levelsPanle.transform.childCount];

        for (int i = 0; i < levelsPanle.transform.childCount; i++)
        {
            LevelSelectbuttons[i] = levelsPanle.transform.GetChild(i).GetComponent<Button>();
        }

        for (int i = 1; i < LevelSelectbuttons.Length; i++)
        {
            LevelSelectbuttons[i].interactable = false;
            LevelSelectbuttons[i].transform.GetChild(2).gameObject.SetActive(true);
        }

        Debug.Log("unlockLevelIndex:" + unlockLevelIndex);
        for (int i = 0; i < unlockLevelIndex + 1; i++)
        {
            try
            {
                LevelSelectbuttons[i].interactable = true;
                LevelSelectbuttons[i].transform.GetChild(2).gameObject.SetActive(false);
            }
            catch (IndexOutOfRangeException ex)
            {
                Console.WriteLine("索引超出数组范围: " + ex.Message);
            }
        }

    }


    public void MapBackBut()
    { 
    
    
    
    }


}
