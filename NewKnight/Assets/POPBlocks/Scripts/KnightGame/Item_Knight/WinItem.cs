// // ©2015 - 2023 Candy Smith
// // All rights reserved
// // Redistribution of this software is strictly not allowed.
// // Copy of this software can be obtained from unity asset store only.
// // THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
// // IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
// // FITNESS FOR A PARTICULAR PURPOSE AND NON-INFRINGEMENT. IN NO EVENT SHALL THE
// // AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
// // LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
// // OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN
// // THE SOFTWARE.
//using Codice.CM.Client.Differences.Graphic;

using DG.Tweening;
using POPBlocks.Scripts.LevelHandle;
using POPBlocks.Scripts.Utils;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms;


namespace POPBlocks.Scripts.Items
{
    //胜利
    public class WinItem : Item
    {
        public delegate void OnValueChange(int levelIndex);
        public static event OnValueChange ValueChangewinShow;

        public delegate void OnWin();
        public static event OnWin OnHideArrows;

        public delegate void ShowWin();
        public static event ShowWin ShowWinWindow;

        public WinFlyItem Win;

        int unlockLevelIndex;
        private bool isOpenScence = true;

        public void OnTriggerEnter2D(Collider2D collision)
        {
            //主角碰到普通地块 生成爆炸效果
            if (collision.gameObject.tag == "Player")
            {
                if (this.isTriggerWin)
                {
                    GlobalState.AllowOnMouseDown = false;

                    OnHideArrows?.Invoke();

                    PublicControl.Instance.winCount = PublicControl.Instance.winCount + 1;
                    CreatWin();
                    Destroy(collision.gameObject);
                    //  //Destroy(this.gameObject);
                    //// collision.gameObject.SetActive(false);
                    this.gameObject.SetActive(false);
                    // 两个都可以
                }
            }
        }

        public void CreatWin()
        {
            if (this.isTriggerWin != null)
            {
                var go = Instantiate(this.itemsParticles, this.V3pos, Quaternion.identity);
            }

            if (Win != null)
            {
                var win = Instantiate<WinFlyItem>(Win, this.V3pos, Quaternion.identity);
                win.pos = this.pos;
                win.index = this.index;
                Field.Instance.alllist.Add(win);

            }
            //Field.Instance.alllist.Remove(this);
            //  this.gameObject.SetActive(false);

            if (PublicControl.Instance.winCount == Field.Instance.Winlist.Count)
            {
                ShowWinWindow?.Invoke();
                //Invoke("ChangeScene", 1);
            }
        }


        public void ChangeScene()
        {
            isOpenScence = true;

            unlockLevelIndex = GameManager.Instance.playerData.unlockLevelIndex;
            if (GameManager.Instance._mapProgressManager.CurrentLevel > unlockLevelIndex)
            {
                unlockLevelIndex = GameManager.Instance._mapProgressManager.CurrentLevel;
                GameManager.Instance.playerData.unlockLevelIndex = unlockLevelIndex;
                GameManager.Instance.SavePlayerData(GameManager.Instance.playerData.nickName, false);
            }

            if (GameManager.Instance._mapProgressManager.CurrentLevel == 10)
            {
                isOpenScence = false;

                if (GameManager.Instance.playerData.haveReceivedReward10 == 0)
                {
                    ShowWinReward(10);
                }

                if (GameManager.Instance.playerData.haveBuy50 == 0)
                {
                    if (GameObject.Find("UI/Tips") && GameObject.Find("UI/Panel"))
                    {
                        Debug.Log("GameObject.Find(\"UI/Tips\"):" + GameObject.Find("UI/Tips"));
                        CanvasGroup canvasGroupTips = GameObject.Find("UI/Tips").GetComponent<CanvasGroup>();
                        CanvasGroup canvasGroupPanel = GameObject.Find("UI/Panel").GetComponent<CanvasGroup>();
                        canvasGroupPanel.alpha = 1;
                        canvasGroupPanel.interactable = true;
                        canvasGroupPanel.blocksRaycasts = true;
                        canvasGroupTips.alpha = 1;
                        canvasGroupTips.interactable = true;
                        canvasGroupTips.blocksRaycasts = true;
                    }
                }
                else
                {
                    isOpenScence = true;
                }

            }

            // shengcheng 
            if (GameManager.Instance._mapProgressManager.CurrentLevel == 20 || GameManager.Instance._mapProgressManager.CurrentLevel == 30 || GameManager.Instance._mapProgressManager.CurrentLevel == 40 || GameManager.Instance._mapProgressManager.CurrentLevel == 50)
            {
                if (GameManager.Instance._mapProgressManager.CurrentLevel == 20 && GameManager.Instance.playerData.haveReceivedReward20 == 0)
                {
                    ShowWinReward(20);
                }
                else if (GameManager.Instance._mapProgressManager.CurrentLevel == 30 && GameManager.Instance.playerData.haveReceivedReward30 == 0)
                {
                    ShowWinReward(30);
                }
                else if (GameManager.Instance._mapProgressManager.CurrentLevel == 40 && GameManager.Instance.playerData.haveReceivedReward40 == 0)
                {
                    ShowWinReward(40);
                }
                else if (GameManager.Instance._mapProgressManager.CurrentLevel == 50 && GameManager.Instance.playerData.haveReceivedReward50 == 0)
                {
                    ShowWinReward(50);
                }
                else
                {
                    isOpenScence = true;
                }


                if (GameManager.Instance._mapProgressManager.CurrentLevel == 50)
                {
                    if (PlayerPrefs.GetInt(GameManager.Instance.playerData.nickName + "PlayArtEnd", 0) == 0 && PlayerPrefs.GetInt(GameManager.Instance.playerData.nickName + "HavePlayArtEnd", 0) == 0)
                    {
                        PlayerPrefs.SetInt(GameManager.Instance.playerData.nickName + "PlayArtEnd", 1);
                    }

                    isOpenScence = false;
                }
            }

            if (isOpenScence && GameManager.Instance._mapProgressManager.CurrentLevel < 50)
            {
                GameManager.Instance.openNextLevel = true;
                GameManager.Instance._mapProgressManager.CurrentLevel++;

                if (GameManager.Instance.isSelectNoviceGuide)
                {
                    FindAnyObjectByType<GameUI>().BackBut();
                    FindAnyObjectByType<LoadSceneManagerMian>().LevelButOnclick2();
                    GameManager.Instance.currentNoviceGuideStep = 6;
                }
                else
                {
                    SceneManager.LoadSceneAsync("game");
                }
            }
            PlayerPrefs.SetString("strItemTag", "null");
        }

        public void ShowWinReward(int currentLevel)
        {
            //if (ValueChangewinShow != null)
            //{
            //    ValueChangewinShow(currentLevel);
            //    isOpenScence = false;
            //}
        }
    }
}