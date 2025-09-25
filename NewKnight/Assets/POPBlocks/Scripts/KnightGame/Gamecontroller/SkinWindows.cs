using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using POPBlocks.Scripts;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SkinWindows : MonoBehaviour
{
    public Image skinIamge;
    public Image ziImage;

    public Sprite[] skinSprites; 
    public Sprite[] skinSpritesName;
    public GameObject[] ArtEnds;

    private void Start()
    {
       
        if (PlayerPrefs.GetInt(GameManager.Instance.playerData.nickName + "unlockLevelIndex") == 10)
        {
            skinIamge.sprite = skinSprites[0];
            ziImage.sprite = skinSpritesName[0];
        }
        if (PlayerPrefs.GetInt(GameManager.Instance.playerData.nickName + "unlockLevelIndex") == 20)
        {
            skinIamge.sprite = skinSprites[1];
            ziImage.sprite = skinSpritesName[1];
        }
        if (PlayerPrefs.GetInt(GameManager.Instance.playerData.nickName + "unlockLevelIndex") == 30)
        {
            skinIamge.sprite = skinSprites[2];
            ziImage.sprite = skinSpritesName[2];
        }

        if (PlayerPrefs.GetInt(GameManager.Instance.playerData.nickName + "unlockLevelIndex") == 40)
        {
            skinIamge.sprite = skinSprites[3];
            ziImage.sprite = skinSpritesName[3];
        }

        if (PlayerPrefs.GetInt(GameManager.Instance.playerData.nickName + "unlockLevelIndex") == 50)
        {
            skinIamge.sprite = skinSprites[4];
            ziImage.sprite = skinSpritesName[4];
        }
    }


    public void SkinBackBut()
    {
        if ( GameManager.Instance._mapProgressManager.CurrentLevel < 50)
        {
            if (GameManager.Instance._mapProgressManager.CurrentLevel == 10)
            {
            }
            else
            {
                GameManager.Instance.openNextLevel = true;
                GameManager.Instance._mapProgressManager.CurrentLevel++;
                SceneManager.LoadSceneAsync("game");
            }
        }

        if (gameObject !=null)
        {
            Destroy(gameObject);
        }
    }

    public void PlayArtEndAnimation(LoginParam param)
    {
        Sequence sq = DOTween.Sequence();
        sq.AppendInterval(0.5f).AppendCallback(() =>
        {
            ArtEnds[0].gameObject.SetActive(true);
            ArtEnds[0].transform.DOLocalMoveY(0, 2);
        }).AppendInterval(2)
        .AppendCallback(() =>
        {
            ArtEnds[1].gameObject.SetActive(true);
            ArtEnds[1].transform.DOLocalMoveY(0, 2);
        }).AppendInterval(2)
        .AppendCallback(() =>
        {
            ArtEnds[2].gameObject.SetActive(true);
            ArtEnds[2].transform.DOLocalMoveY(0, 2);
        }).AppendInterval(2)
        .AppendCallback(() =>
        {
            ArtEnds[3].gameObject.SetActive(true);
            ArtEnds[3].transform.DOLocalMoveY(0, 2);
        }).OnComplete(() =>
        {
            GameManager.Instance.SavePlayerData(GameManager.Instance.playerData.nickName, false);
        });
    }
}
