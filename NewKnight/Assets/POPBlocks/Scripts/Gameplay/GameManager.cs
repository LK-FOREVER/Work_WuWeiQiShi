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

using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using POPBlocks.MapScripts;
using POPBlocks.Scripts.LevelHandle;
using POPBlocks.Scripts.Utils;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace POPBlocks.Scripts
{
    public class SavePlayerData
    {
        public string nickName;
        public int isNewID;
        public int currentLevel;//当前所在关卡
        public int unlockLevelIndex;//已解锁关卡的最大索引
        public int exitGame;//防沉迷
        public int currentMonth;//当前月份
        public float currentMonthlyRechargeAmount;//当前月累计充值金额
        public float musicValue;//背景音乐
        public float soundValue;//其他音效 
        public string currentSkins;
        public List<string> obtainedSkins = new List<string>();
        public int playArt;//漫画
        public int playArtEnd;
        public int havePlayArtEnd;
        public int haveBuy50;//是否已经购买了11-50关
        public int haveReceivedReward10;//是否已经领取第十关奖励
        public int haveReceivedReward20;//是否已经领取第二十关奖励
        public int haveReceivedReward30;//是否已经领取第三十关奖励
        public int haveReceivedReward40;//是否已经领取第四十关奖励
        public int haveReceivedReward50;//是否已经领取第五十关奖励
        public int noviceGuide;//判断是否展示新手引导功能
    }

    /// <summary>
    /// basic game functions and variables called from main and game scenes
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public GameObject AntiAddictionTips;//防沉迷弹窗父物体
        public GameObject antiAddictionTips2;//防沉迷弹窗2
        public GameObject antiAddictionTips3;//防沉迷弹窗3
        public Button IKnowBtn2;//防沉迷弹窗“我知道了”按钮2
        public Button IKnowBtn3;//防沉迷弹窗“我知道了”按钮3

        public SavePlayerData playerData = new SavePlayerData();
        public static GameManager Instance;
        public bool openNextLevel;
        private int totalLevels;
        public PlayerPrefsMapProgressManager _mapProgressManager = new PlayerPrefsMapProgressManager();
        public int currentNoviceGuideStep;
        public NoviceGuidePanel noviceGuidePanel;
        public bool isSelectNoviceGuide;//标记玩家是否选择了进行新手引导
        public bool isNoviceGuideStep4;//当新手引导到了第三步且点击过一次玩家之后将玩家设置为不可点击

        private List<string> advancedAccountList = new List<string>() { "i73510544", "q73510551", "x73510556", "k73510561", "w73510851", "g73510820", "r73510742", "j73510897", "s73510836", "c73510756" };
        private List<string> intermediateAccountList = new List<string>() { "c73510568", "r73510575", "w73510583", "j73510588", "e73510857", "f73510824", "c73510749", "z73510900", "e73510841", "x73510765" };

        private void Update()
        {
            try
            {
                if (GameManager.Instance.isSelectNoviceGuide == true)
                {
                    FindAnyObjectByType<GameUI>().HideOrShowTopPanel(false);
                }
                else
                {
                    FindAnyObjectByType<GameUI>().HideOrShowTopPanel(true);
                }
            }
            catch
            {

            }

            if (noviceGuidePanel == null)
            {
                noviceGuidePanel = FindAnyObjectByType<NoviceGuidePanel>();
            }

            if (noviceGuidePanel != null && isSelectNoviceGuide)
            {
                if (currentNoviceGuideStep == 2)
                {
                    noviceGuidePanel.NextStep(MenuGuideConst.ClickBtnLevel1);
                }
                if (currentNoviceGuideStep == 3)
                {
                    noviceGuidePanel.NextStep(MenuGuideConst.ClickBtnPlayer);
                }
                if (currentNoviceGuideStep == 4)
                {
                    noviceGuidePanel.NextStep(MenuGuideConst.ShowImgArrow);
                }
                if (currentNoviceGuideStep == 5)
                {
                    noviceGuidePanel.NextStep(MenuGuideConst.ShowImgPlayer);
                }
                if (currentNoviceGuideStep == 6)
                {
                    noviceGuidePanel.NextStep(MenuGuideConst.ShowImgSuccess);
                }
            }
        }

        public void Init(LoginParam param)
        {
            playerData.nickName = param.nickname;
            //初始化数据
            if (PlayerPrefs.GetInt(param.nickname + "StartPlayer", 0) == 0)
            {
                //新账号
                SavePlayerData(param.nickname, true);

                //高级账号
                if (advancedAccountList.Contains(param.nickname))
                {
                    PlayerPrefs.SetInt(param.nickname + "noviceGuide", 0);
                    PlayerPrefs.SetInt(param.nickname + "PlayArt", 1);
                    PlayerPrefs.SetInt(param.nickname + "PlayArtEnd", 0);
                    PlayerPrefs.SetInt(param.nickname + "HavePlayArtEnd", 1);
                    PlayerPrefs.SetInt(param.nickname + "haveBuy50", 1);
                    PlayerPrefs.SetInt(param.nickname + "haveReceivedReward10", 1);
                    PlayerPrefs.SetInt(param.nickname + "haveReceivedReward20", 1);
                    PlayerPrefs.SetInt(param.nickname + "haveReceivedReward30", 1);
                    PlayerPrefs.SetInt(param.nickname + "haveReceivedReward40", 1);
                    PlayerPrefs.SetInt(param.nickname + "haveReceivedReward50", 1);

                    //保存解锁的关卡
                    PlayerPrefs.SetInt(param.nickname + "unlockLevelIndex", 49);

                    // 保存获得的皮肤
                    PlayerPrefs.SetString(param.nickname + "ObtainedSkins", "cloth_0,cloth_1,cloth_2,cloth_3,cloth_4");

                    // 保存正在穿戴的皮肤
                    PlayerPrefs.SetString(param.nickname + "CurrentSkins", "cloth_0");
                }

                //中级账号
                if (intermediateAccountList.Contains(param.nickname))
                {
                    PlayerPrefs.SetInt(param.nickname + "noviceGuide", 0);
                    PlayerPrefs.SetInt(param.nickname + "PlayArt", 1);
                    PlayerPrefs.SetInt(param.nickname + "PlayArtEnd", 0);
                    PlayerPrefs.SetInt(param.nickname + "HavePlayArtEnd", 1);
                    PlayerPrefs.SetInt(param.nickname + "haveBuy50", 1);
                    PlayerPrefs.SetInt(param.nickname + "haveReceivedReward10", 1);
                    PlayerPrefs.SetInt(param.nickname + "haveReceivedReward20", 1);
                    PlayerPrefs.SetInt(param.nickname + "haveReceivedReward30", 1);

                    //保存解锁的关卡
                    PlayerPrefs.SetInt(param.nickname + "unlockLevelIndex", 29);

                    // 保存获得的皮肤
                    PlayerPrefs.SetString(param.nickname + "ObtainedSkins", "cloth_0,cloth_1,cloth_2");

                    // 保存正在穿戴的皮肤
                    PlayerPrefs.SetString(param.nickname + "CurrentSkins", "cloth_0");
                }
                LoadPlayerData(param.nickname);
            }
            else
            {
                //旧账号
                LoadPlayerData(param.nickname);
                SavePlayerData(param.nickname, false);
            }
            PlayerPrefs.SetInt(param.nickname + "StartPlayer", 1);
            PlayerPrefs.Save();
            Debug.Log("初始化数据完成" + param.nickname);
        }

        public void SavePlayerData(string nickName, bool isStart)
        {
            //创建新账号时的初始数据
            if (isStart)
            {
                PlayerPrefs.SetInt(nickName + "noviceGuide", 1);
                PlayerPrefs.SetString(nickName + "NickName", nickName);
                PlayerPrefs.SetInt(nickName + "CurrentLevel", 1);
                PlayerPrefs.SetFloat(nickName + "MusicValue", 0.5f);
                PlayerPrefs.SetFloat(nickName + "SoundValue", 0.5f);
                PlayerPrefs.SetInt(nickName + "ExitGame", 0);
                PlayerPrefs.SetInt(nickName + "CurrentMonth", 1);
                PlayerPrefs.SetFloat(nickName + "CurrentMonthlyRechargeAmount", 0);
                PlayerPrefs.SetInt(nickName + "PlayArt", 0);
                PlayerPrefs.SetInt(nickName + "PlayArtEnd", 1);
                PlayerPrefs.SetInt(nickName + "HavePlayArtEnd", 0);
                PlayerPrefs.SetInt(nickName + "haveBuy50", 0);
                PlayerPrefs.SetInt(nickName + "haveReceivedReward10", 0);
                PlayerPrefs.SetInt(nickName + "haveReceivedReward20", 0);
                PlayerPrefs.SetInt(nickName + "haveReceivedReward30", 0);
                PlayerPrefs.SetInt(nickName + "haveReceivedReward40", 0);
                PlayerPrefs.SetInt(nickName + "haveReceivedReward50", 0);

                PlayerPrefs.SetInt(nickName + "unlockLevelIndex", 0);
                // 保存获得的皮肤
                PlayerPrefs.SetString(nickName + "ObtainedSkins", "cloth_0");

                // 保存正在穿戴的皮肤
                PlayerPrefs.SetString(nickName + "CurrentSkins", "cloth_0");
            }
            else//进入游戏后保存的数据
            {
                PlayerPrefs.SetInt(nickName + "noviceGuide", playerData.noviceGuide);
                PlayerPrefs.SetInt(nickName + "ExitGame", playerData.exitGame);
                PlayerPrefs.SetInt(nickName + "CurrentMonth", playerData.currentMonth);
                PlayerPrefs.SetFloat(nickName + "MusicValue", playerData.musicValue);
                PlayerPrefs.SetFloat(nickName + "SoundValue", playerData.soundValue);
                PlayerPrefs.SetFloat(nickName + "CurrentMonthlyRechargeAmount", playerData.currentMonthlyRechargeAmount);
                PlayerPrefs.SetInt(nickName + "PlayArt", playerData.playArt);
                PlayerPrefs.SetInt(nickName + "PlayArtEnd", playerData.playArtEnd);
                PlayerPrefs.SetInt(nickName + "HavePlayArtEnd", playerData.havePlayArtEnd);
                PlayerPrefs.SetInt(nickName + "haveBuy50", playerData.haveBuy50);
                PlayerPrefs.SetInt(nickName + "haveReceivedReward10", playerData.haveReceivedReward10);
                PlayerPrefs.SetInt(nickName + "haveReceivedReward20", playerData.haveReceivedReward20);
                PlayerPrefs.SetInt(nickName + "haveReceivedReward30", playerData.haveReceivedReward30);
                PlayerPrefs.SetInt(nickName + "haveReceivedReward40", playerData.haveReceivedReward40);
                PlayerPrefs.SetInt(nickName + "haveReceivedReward50", playerData.haveReceivedReward50);

                //保存解锁关卡的最大索引
                PlayerPrefs.SetInt(nickName + "unlockLevelIndex", playerData.unlockLevelIndex);

                // 保存获得的皮肤
                string skinString = string.Join(",", playerData.obtainedSkins);
                PlayerPrefs.SetString(nickName + "ObtainedSkins", skinString);

                // 保存正在穿戴的皮肤
                PlayerPrefs.SetString(nickName + "CurrentSkins", playerData.currentSkins);
            }
            PlayerPrefs.Save();
        }

        public void LoadPlayerData(string nickName)
        {
            playerData.noviceGuide = PlayerPrefs.GetInt(nickName + "noviceGuide", 0);
            playerData.exitGame = PlayerPrefs.GetInt(nickName + "ExitGame", 0);
            playerData.currentMonth = PlayerPrefs.GetInt(nickName + "CurrentMonth", 1);
            playerData.musicValue = PlayerPrefs.GetFloat(nickName + "MusicValue", 0.5f);
            playerData.soundValue = PlayerPrefs.GetFloat(nickName + "SoundValue", 0.5f);
            playerData.currentMonthlyRechargeAmount = PlayerPrefs.GetFloat(nickName + "CurrentMonthlyRechargeAmount", 0);
            playerData.playArt = PlayerPrefs.GetInt(nickName + "PlayArt", 0);
            playerData.playArtEnd = PlayerPrefs.GetInt(nickName + "PlayArtEnd", 0);
            playerData.havePlayArtEnd = PlayerPrefs.GetInt(nickName + "HavePlayArtEnd", 0);
            playerData.haveBuy50 = PlayerPrefs.GetInt(nickName + "haveBuy50", 0);
            playerData.haveReceivedReward10 = PlayerPrefs.GetInt(nickName + "haveReceivedReward10", 0);
            playerData.haveReceivedReward20 = PlayerPrefs.GetInt(nickName + "haveReceivedReward20", 0);
            playerData.haveReceivedReward30 = PlayerPrefs.GetInt(nickName + "haveReceivedReward30", 0);
            playerData.haveReceivedReward40 = PlayerPrefs.GetInt(nickName + "haveReceivedReward40", 0);
            playerData.haveReceivedReward50 = PlayerPrefs.GetInt(nickName + "haveReceivedReward50", 0);
            playerData.unlockLevelIndex = PlayerPrefs.GetInt(nickName + "unlockLevelIndex", 0);

            // 加载获得的皮肤
            string skinString = PlayerPrefs.GetString(nickName + "ObtainedSkins", "cloth_0");
            playerData.obtainedSkins = new List<string>(skinString.Split(','));

            // 加载当前穿戴的皮肤
            playerData.currentSkins = PlayerPrefs.GetString(nickName + "CurrentSkins", "cloth_0");
        }

        private void Awake()
        {
            //  Application.targetFrameRate = 60;
            if (Instance == null)
                Instance = this;
            else if (Instance != this)
                Destroy(gameObject);
            DontDestroyOnLoad(this);
            //if(PlayerPrefs.GetInt("SessionCounter") <= 1 && SceneManager.GetActiveScene().name=="main") FirstTimePlay();
            // DateOfExit = PlayerPrefs.GetString("DateOfExit", "");
            // RestLifeTimer = PlayerPrefs.GetFloat("RestLifeTimer");
            //if (DateOfExit == "" || DateOfExit == default(DateTime).ToString())
            //    DateOfExit = ServerTime.THIS.serverTime.ToString();
            //if (totalLevels == 0)
            //    totalLevels = Resources.LoadAll<Level>("Levels").Length;
            if (SceneManager.GetActiveScene().name == "main")
            {
                PlayerPrefs.SetInt("OpenLevelTest", 0); // 改数  0 任意关卡选择  1 只能从一开始 
                PlayerPrefs.Save();
            }
            // gameSettings = Resources.Load<GameSettings>("Settings/GameSettings");

            // liu 
            //PlayerPrefs.DeleteKey("coins");
            //PlayerPrefs.Save();
            //PlayerPrefs.DeleteKey("life");
            //PlayerPrefs.Save();

            //PlayerPrefs.DeleteAll();
            //PlayerPrefs.Save();


            // 关卡限制
            // PlayerPrefs.DeleteKey("OpenLevelTest");

            if (IKnowBtn2 != null)
            {
                IKnowBtn2.onClick.AddListener(() => OnClickKnowBtn(2));
            }
            if (IKnowBtn3 != null)
            {
                IKnowBtn3.onClick.AddListener(() => OnClickKnowBtn(3));
            }
        }

        public void ExitGameSDK(string str)
        {
            DateTime epoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            DateTime utcDateTime = epoch.AddSeconds(int.Parse(str));
            DateTime localDateTime = utcDateTime.ToLocalTime();
            int delayTime = (21 - localDateTime.Hour) * 60 * 60 + (0 - localDateTime.Minute) * 60 + (0 - localDateTime.Second);
            StartCoroutine(Exit(delayTime));
        }

        public IEnumerator Exit(int time)
        {
            yield return null;

            if (time <= 900)
            {
                AntiAddictionTips.SetActive(true);
                antiAddictionTips2.SetActive(true);
            }
            yield return new WaitForSecondsRealtime(time);
            antiAddictionTips2.SetActive(false);
            AntiAddictionTips.SetActive(false);

            // 获取当前激活的场景名称
            string currentSceneName = SceneManager.GetActiveScene().name;
            if (currentSceneName != "Start")
            {
                AntiAddictionTips.SetActive(true);
                antiAddictionTips3.SetActive(true);
            }
            PlayerPrefs.SetInt("ExitGame", 1);
            PlayerPrefs.Save();
        }

        private void OnClickKnowBtn(int tipNum)
        {
            if (tipNum == 2)
            {
                antiAddictionTips2.SetActive(false);
                AntiAddictionTips.SetActive(false);
            }
            if (tipNum == 3)
            {
                antiAddictionTips3.SetActive(false);
                AntiAddictionTips.SetActive(false);
                PlayerPrefs.SetInt("ExitGame", 1);
                PlayerPrefs.Save();

                // 切换到登录界面场景
                SceneManager.LoadScene("Start");
            }
        }
    }
}