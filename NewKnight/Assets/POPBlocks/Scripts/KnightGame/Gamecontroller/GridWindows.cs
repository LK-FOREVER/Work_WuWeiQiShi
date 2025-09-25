using System.Collections;
using System.Collections.Generic;
using POPBlocks.Scripts;
using UnityEngine;
using UnityEngine.UI;

public class GridWindows : MonoBehaviour
{
    public Image gridIamge;
    public Image ziImage;
    public GameObject skinWindowns;
    private Transform UI;

    public Sprite[] Gridsprites; 
    public Sprite[] Gridspritesname; 


    private void Start()
    {
        UI = GameObject.Find("UI").transform;

        if (PlayerPrefs.GetInt(GameManager.Instance.playerData.nickName + "unlockLevelIndex") == 10)
        {
            gridIamge.sprite = Gridsprites[0];
            ziImage.sprite = Gridspritesname[0];
        }
        if (PlayerPrefs.GetInt(GameManager.Instance.playerData.nickName + "unlockLevelIndex") == 20)
        {
            gridIamge.sprite = Gridsprites[1];
            ziImage.sprite = Gridspritesname[1];

        }
        if (PlayerPrefs.GetInt(GameManager.Instance.playerData.nickName + "unlockLevelIndex") == 30)
        {
            gridIamge.sprite = Gridsprites[2];
            ziImage.sprite = Gridspritesname[2];
        }

        if (PlayerPrefs.GetInt(GameManager.Instance.playerData.nickName + "unlockLevelIndex") == 40)
        {
            gridIamge.sprite = Gridsprites[3];
            ziImage.sprite = Gridspritesname[3];
        }

        if (PlayerPrefs.GetInt(GameManager.Instance.playerData.nickName + "unlockLevelIndex") == 50)
        {
            gridIamge.sprite = Gridsprites[4];
            ziImage.sprite = Gridspritesname[4];
        }
    }
    public void GridBackBut()
    {
        Instantiate(skinWindowns,UI);

        Invoke("Des", 1);
    }
    public void Des()
    {
        Destroy(gameObject);
    }
}
