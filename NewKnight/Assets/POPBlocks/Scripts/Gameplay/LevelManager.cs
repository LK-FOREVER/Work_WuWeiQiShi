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
using DG.Tweening;



using POPBlocks.Scripts.Items;
using POPBlocks.Scripts.LevelHandle;
using POPBlocks.Scripts.Pool;


using POPBlocks.Scripts.Utils;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;


namespace POPBlocks.Scripts
{
    /// <summary>
    /// basic gameplay functions and variables used from game scene 
    /// </summary>
    public class LevelManager : MonoBehaviour
    {
        //maximum colors for the current level, loading from the level file
        public int maxColors;
        //current level number
        public int levelNum = 1;
        //instance
        public static LevelManager Instance;
        //game status field
        private GameState gameState = GameState.Prepare;
        //temp list of matched items 
        public List<Item> matchedSquares = new List<Item>();
        //list of destroying bonuses for Pinwheel bonus, to wait while all of them destroy
        public List<Item> destroyingBonusesList = new List<Item>();
        //list of current matches on the field
        public List<Matches> matches = new List<Matches>();
        //basic falling items speed, using for randomise falling animation around its value
        public float speed = 20;
        //bonus match settings, keeping info about requiring items count
    
     
        //level data reference
        public Level level;


        //GUI element for targets
        [Header("UI objects")] public Transform targetHolder;
        //target element prefab for GUI
        public GameObject targetPrefab;
        //field object reference
        private Field field;
        //GUI character animator reference
        public Animator characterAnimator;
        //skip win button
        public GameObject skipWIn;
        
        public delegate void GameStateDelegate(GameState state);
        //game status changing event
        public static event GameStateDelegate OnGamestateChanged;

        public delegate void DelEvent();
        //move was done event
        public static event DelEvent OnAfterMove;
        //level loaded event
        public static event DelEvent OnLevelLoaded;
        //start touching items event (begin move)
        public static event DelEvent OnStartMove;
        //any item was touched
        public delegate void DelEventItem(Item item);
        public static event DelEventItem OnItemTouched;

        public delegate void DelEventSprite(Sprite spr, Vector2 pos, Item item, Action<bool> callback);
        //item destroyed event for target counter
        public static event DelEventSprite OnDestroySprite;
        //event for unity simulation purposes
        public delegate void WinLose(int score, int stars, int moveRest, bool fail);
        public static event WinLose WinLoseEvent;
        //Popup manager reference
       // private PopupManager popupManager;
        //debug settings reference
      
        //game status
        public GameState GameState
        {
            get => gameState;
            set
            {
                gameState = value;
                OnGamestateChanged?.Invoke(gameState);
               // FindObjectOfType<AdsManager>().CheckAdsByEvents(gameState);
                switch (gameState)
                {
                    case GameState.Prepare:
                    {
                        //var popup = popupManager.play2.Show();
                       // popup.OnHide += () => GameState = GameState.CameraAnimation;
                        break;
                    }
                    case GameState.CameraAnimation:
                    {
                       
                        break;
                    }
                    case GameState.Regen:
                    {
                      //  StartCoroutine(RegenLevel());
                        break;
                    }
                    case GameState.PreWin:
                    {
                        //PlayerPrefs.SetInt("win",1);
                        //PlayerPrefs.Save();
                        //GameManager.Instance.win = true;
                       // DelayedCall(1, () => popupManager.preComplete.Show());
                        break;
                    }
                    case GameState.Tutorial:
                    {
                        break;
                    }
                    case GameState.Playing:
                    {
                       // if(!boostSetup)
                           // StartCoroutine(SetBoosts());
                        break;
                    }
                    case GameState.PreWinAnimation:
                    {

                       // preWinAnimation = StartCoroutine(PreWinAnimation());
                        break;
                    }
                    case GameState.Win:
                    {



                      
                        break;
                    }
                    case GameState.Prefailed:
                    {
                       
                   
                        break;
                    }
                    case GameState.GameOver:
                    {
                        // Debug.Log("Lost level " + levelNum + "  score" + score.GetValue() + " stars " + level.stars.GetEarnedStars(score.GetValue()));
                
                        break;
                    }
                }
            }
        }
        //Regenerate level if no matches
        private IEnumerator RegenLevel()
        {
        
            yield return new WaitForSeconds(0.02f);
            SoundBase.Instance.PlayOneShot(SoundBase.Instance.noMatch);
            var list = Field.Instance.items.Where(i => !(i is null) && i.CompareTag("Item") && i.colorComponent.Length > 0);
            foreach (var i in list)
            {
                i.SqueezeAnimation(() => i.colorComponent[0].RandomizeColor(Array.Empty<int>()), FinishDestroy, 0.3f);
            }
            GameState = GameState.Playing;
        }
        //delayed call funtion
        public void DelayedCall(float sec, Action callback)
        {
            StartCoroutine(DelayedCallCour(sec, callback));
        }

        private IEnumerator DelayedCallCour(float sec, Action callback)
        {
            yield return new WaitForSeconds(sec);
            callback?.Invoke();
        }
        // trail prefab for win animation
        public GameObject winTrail;
        //skip win function
        //public void SkipWin()
        //{


        public void SetGameover()
        {
            GameState = GameState.GameOver;
        }

        private void Awake()
        {
            if (Instance == null)
                Instance = this;
            else if (Instance != this)
                Destroy(gameObject);
         
           
            DOTween.Init();
            levelNum = GameManager.Instance._mapProgressManager.CurrentLevel;
            var testLevel = PlayerPrefs.GetInt("OpenLevelTest", 0);
            if (testLevel > 0)
            {
                levelNum = testLevel;
                GameManager.Instance._mapProgressManager.CurrentLevel = levelNum;
                PlayerPrefs.SetInt("OpenLevelTest", 0);
                PlayerPrefs.Save();
            }
        }

        private void Start()
        {


            bool dontLoadLevel = false;
#if UNITY_GAME_SIMULATION && SIMULATION_ENABLED
            dontLoadLevel = true;
#endif
            if(!dontLoadLevel)
                LoadLevel(levelNum);
        }

        IEnumerator AddLevel(int num, int overrideColor = 0, int overrideMoves = 0)
        {
            yield return null;
            ResourceRequest resourceRequest = Resources.LoadAsync<Level>("Levels/Level_" + num);

            while ( !resourceRequest.isDone)
            {
                yield return null;
            }

            if (resourceRequest.isDone)
            {
                level = resourceRequest.asset as Level;
                maxColors = overrideColor == 0 ? level.colors : overrideColor;
                field = FindObjectOfType<Field>();
                field.LoadLevel(level);
                OnLevelLoaded?.Invoke();

                levelLoaded = true;

            
                 yield break;
            }
            Resources.UnloadUnusedAssets();
        }

        public void LoadLevel(int num, int overrideColor = 0, int overrideMoves = 0)
        {
       

            StartCoroutine(AddLevel(num, overrideColor, overrideMoves));


        }


        public List<TargetObject> targetObjects = new List<TargetObject>();
        //position of the latest touched item
        [HideInInspector] public Vector3 lastTouchPosition;
        //game settings reference
      
        //true if boost was placed on the field before start
        private bool boostSetup;
        private Coroutine preWinAnimation;
        public int moveAfterCounter;
        [FormerlySerializedAs("bonusAppearAnimate")]
        public bool blockFalling;
        public bool levelLoaded;
        private int failAttempts;
        public bool fallingAnimation;
        [HideInInspector] public bool blockInput;


        ////restart level
        //public void RestartLevel()
        //{
        //    if (GameManager.Instance.CheckLife())
        //    {
        //        GameManager.Instance.restartedLevel = levelNum;
        //        SceneManager.LoadScene("game");
        //    }
        //}

        //update jelly target
        public void UpdateTargets()
        {
            targetObjects.ForEachY(i => i.UpdateTargetFromField());
        }
        /// <summary>
        /// Activate touching item
        /// </summary>
        /// <param name="itemMatching">selected item</param>
        public void ActivateItem(Item itemMatching)
        {
            
        }

       

        /// <summary>
        /// Show score animation
        /// </summary>
        /// <param name="score">score amount</param>
        /// <param name="transformPosition">score position</param>
        public void ShowScorePop(int score, Vector3 transformPosition)
        {
            var scoreObject = ObjectPooler.Instance.GetPooledObject("Score", null, false);
            scoreObject.GetComponent<TextMeshProUGUI>().text = score.ToString();
            scoreObject.transform.position = transformPosition;
            scoreObject.gameObject.SetActive(true);
            SoundBase.Instance.PlayLimitSound(SoundBase.Instance.itemExplosion);
        }

        //Check win or lose conditions
        public void CheckMovesAndTargets()
        {
            bool targetFinished = targetObjects.All(i => i.IsDone());
            if (GameState != GameState.Playing || (GameObject.FindWithTag("AnimatedTarget") && !targetFinished) || fallingAnimation) return;
            if (targetFinished)
                GameState = GameState.PreWin;
          
        }

        //Calling after explosion animation of touching
        public void FinishDestroy()
        {
           // Field.Instance.FallAndGenerateItems();
            destroyingBonusesList.Clear();
            // CheckNoMatches();
        }



        //Adding matches to array
        public void AddMatches()
        {
            var v = matches.SelectMany(i => i.items);
            if (!v.Any(i=>matchedSquares.Contains(i)))
            {
                matches.Add(new Matches {items = matchedSquares.ToArray()});
            }
        }

        /// <summary>
        /// Destroy sprite event for target counter
        /// </summary>
        /// <param name="sprite">exploded sprite</param>
        /// <param name="pos">position</param>
        /// <param name="item">destroyed item reference</param>
        /// <param name="callback"></param>
        public void DestroySpriteEvent(Sprite sprite, Vector2 pos, Item item, Action<bool> callback)
        {
            OnDestroySprite?.Invoke(sprite, pos, item, callback);
        }
    }

    [System.Serializable]
    public class Matches
    {
        public Item[] items;
    }
}