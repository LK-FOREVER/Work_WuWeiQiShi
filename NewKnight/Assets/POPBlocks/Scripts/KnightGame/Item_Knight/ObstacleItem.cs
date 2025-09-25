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
using DG.Tweening;

using POPBlocks.Scripts.LevelHandle;
using POPBlocks.Scripts.Utils;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms;


namespace POPBlocks.Scripts.Items
{
    //障碍物
    public class ObstacleItem : Item
    {
        public OrdinaryItem OrdinaryItemobj;
        public bool isCreat  = true;

        public delegate void OnValueChange(Item item, bool isbool);
        public static event OnValueChange ValueChangedObstacle;

        private bool isChangeGree = true;

        public override void OnEnable()
        {
            OrdinaryItem.ValueRedMove += ReceiveValue;
        }

        public override void OnDisable()
        {
            OrdinaryItem.ValueRedMove -= ReceiveValue;
        }

        private void Start()
        {
            SetLayer(28);
        }
        void OnMouseDown()
        {
            if (this.isInteractable != true)
            {
                return;
            }

            this.GetComponent<Animator>().enabled = true;

            if (ValueChangedObstacle != null)
            {
                // PlayerPrefs.SetString("strItemTag", "null");
                ValueChangedObstacle(this, isChangeGree);
                this.isGreedMove = true;
                // isChangeGree = false;

            }
            // 再点击回来

            if (isChangeGree == false)
            {
                isChangeGree = true;

                //重新让所有的可交互
                foreach (var item in Field.Instance.alllist)
                {
                    if (item.isInteractable == false)
                    {
                        item.isInteractable = true;
                    }

                    if (item.isGreedMove == true)
                    {

                        item.isGreedMove = false;
                    }
                }
                return;
            }
            else
            {
                isChangeGree = false;

                return;
            }
        }

        public void ReceiveValue(Item item) 
        {


            if (this.isGreedMove)
            {       //记录下此位置的
                    // tempItem = item;

                // 在障碍物地方生成普通块
                CeateOrdinaryItem();

                this.V3pos = item.V3pos;
                this.pos = item.pos;
                this.index = item.index;

                this.transform.GetChild(1).gameObject.SetActive(false);
                //  Debug.Log(this.pos + "@" + this.index);
                this.transform.DOMove(item.V3pos, 1).OnComplete(() => {

                    // 删除此位置的
                    Field.Instance.alllist.Remove(item);
                    this.transform.GetChild(1).gameObject.SetActive(true);
                    item.gameObject.SetActive(false);
                    Destroy(item.gameObject);


                    this.isGreedMove = false;


                    //重新让所有的可交互
                    foreach (var item in Field.Instance.alllist)
                    {
                        if (item.isOrdinaryToGreed)
                        {
                            item.isOrdinaryToGreed = false;
                        }

                        if (item.isInteractable == false)
                        {
                            item.isInteractable = true;
                        }

                        if (item.isGreedMove == true)
                        {

                            item.isGreedMove = false;
                        }
                    }
                    this.GetComponent<Animator>().enabled = false;
                    // 移动以后变回来
                    isChangeGree = true;
                });
            } 
        }


        public void CeateOrdinaryItem()
        {

            if (OrdinaryItemobj != null)
            {
                var obj = Instantiate(OrdinaryItemobj, this.V3pos, Quaternion.identity);
               
                obj.isTriggerExplode = true;
                obj.index = this.index;
                obj.pos = this.pos;
                obj.V3pos = this.V3pos;
                Field.Instance.alllist.Add(obj);
                Debug.Log(obj.pos);
            }
        }


        public void AlllistRemoveObstacleMoveToOrdinaryItem(int index)
        {
            for (int i = 0; i < Field.Instance.alllist.Count; i++)
            {
                if (Field.Instance.alllist[i].index == index)
                {
                    Field.Instance.alllist.Remove(Field.Instance.alllist[i]);
                }
            }
        }
    }
}