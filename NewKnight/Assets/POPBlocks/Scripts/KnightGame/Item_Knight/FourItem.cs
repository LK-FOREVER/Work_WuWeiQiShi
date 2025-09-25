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
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms;


namespace POPBlocks.Scripts.Items
{
    //横蓝
    public class FourItem : Item
    {
        public delegate void OnValueChange(Item item ,bool isbool);
        public static event OnValueChange ValueChangedFourGreen;

        public OrdinaryItem OrdinaryItemobj;

        private bool isChangeGree = true;
        private bool isCreate2 = true;

        
        public ChangeDownItem ChangeDownItem;
        public ChangeLeftItem ChangeLeftItem;
        public ChangeRightItem ChangeRightItem;
        public ChangeUpItem ChangeUpItem;


        private string strItemTag;

        private int TagIndex = -1;

        private bool isOneClick = true;


        public override void OnEnable()
        {
           
            ChangeDownItem.ValueFourGreenChangeMove += ReceiveValueFourGreenMoveChange;
            ChangeLeftItem.ValueFourGreenChangeMove += ReceiveValueFourGreenMoveChange;
            ChangeUpItem.ValueFourGreenChangeMove += ReceiveValueFourGreenMoveChange;
            ChangeRightItem.ValueFourGreenChangeMove += ReceiveValueFourGreenMoveChange;

            OrdinaryItem.ValueFourGreenChangeMove += ReceiveValueFourGreenMove;
        }
        public override void OnDisable()
        {
            OrdinaryItem.ValueFourGreenChangeMove -= ReceiveValueFourGreenMove;

            ChangeDownItem.ValueFourGreenChangeMove -= ReceiveValueFourGreenMoveChange;
            ChangeLeftItem.ValueFourGreenChangeMove -= ReceiveValueFourGreenMoveChange;
            ChangeUpItem.ValueFourGreenChangeMove -= ReceiveValueFourGreenMoveChange;
            ChangeRightItem.ValueFourGreenChangeMove -= ReceiveValueFourGreenMoveChange;
        }

        private void Start()
        {
            SetLayer(28);
        }

        private void OnMouseDown()
        {
            // 让其他不可交互
            if (this.isInteractable != true)
            {
                return;
            }
            this.GetComponent<Animator>().enabled = true;
            foreach (var item in Field.Instance.alllist)
            {
                if (item.isInteractable == true && item.index != this.index)
                {
                    item.isInteractable = false;
                }
            }

        

            if (ValueChangedFourGreen != null && isOneClick)
            {
                isOneClick = false;
                ValueChangedFourGreen(this, isChangeGree);
                this.isFourMove = true;
               // isChangeGree = false;
               
            }

            if (isOneClick == false)
            {
                isOneClick = true;
               
            }
            else
            {
                isOneClick = false;
               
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
                    if (item.isFourMove == true)
                    {

                      item.isFourMove =false;
                    }
                    
                }
                return;
            }
            else
            {
                isChangeGree = false;
               
                return;

            }


            //// 让其他不可交互  可用其他




        }

        private void OnMouseUp()
        {

        }
        //接收白块传递消息
        private void ReceiveValueFourGreenMove(Item item)
        {
            if (this.isFourMove)
            {       //记录下此位置的
                    // tempItem = item;

                CreatChange(item);

                this.V3pos = item.V3pos;
                this.pos = item.pos;
                this.index = item.index;

                this.transform.GetChild(1).gameObject.SetActive(false);
              //  Debug.Log(this.pos + "@" + this.index);
                this.transform.DOMove(item.V3pos, 1).OnComplete(() => {
             
                    // 删除此位置的
                    Field.Instance.alllist.Remove(item);
                    //子类再恢复到原位置
                    this.transform.GetChild(0).localPosition = Vector3.zero;
                    item.gameObject.SetActive(false);
                    Destroy(item.gameObject);


                    this.isFourMove = false;

                    foreach (var item in Field.Instance.alllist)
                    {
                        if (item.isOrdinaryToFourGreen)
                        {
                            item.isOrdinaryToFourGreen = false;
                        }
                    }

                    //重新让所有的可交互
                    foreach (var item in Field.Instance.alllist)
                    {
                        if (item.isInteractable == false)
                        {
                            item.isInteractable = true;
                        }
                    }

                    this.isInteractable = false;
                    // 移动以后变回来
                    isChangeGree = true;

                    ItemUIChange(this, Item.pathBlak);

                    this.GetComponent<Animator>().enabled = false;
                });
            }
           


        }
        private void ReceiveValueFourGreenMoveChange(Item item)
        {
            if (this.isFourMove)
            {       //记录下此位置的



                CreatChange(item);
             

                this.V3pos = item.V3pos;
                this.pos = item.pos;
                this.index = item.index;

               // Debug.Log(this.pos + "@" + this.index);
                this.transform.DOMove(item.V3pos, 1).OnComplete(() => {

                    // 删除此位置的
                      Field.Instance.alllist.Remove(item);

                      item.gameObject.SetActive(false);
                     Destroy(item.gameObject);


                    this.isFourMove = false;

                    foreach (var item in Field.Instance.alllist)
                    {
                        if (item.isOrdinaryToFourGreen)
                        {
                            item.isOrdinaryToFourGreen = false;
                        }
                    }

                    //重新让所有的可交互
                    foreach (var item in Field.Instance.alllist)
                    {
                        if (item.isInteractable == false)
                        {
                            item.isInteractable = true;
                        }
                    }

                    isChangeGree = true;

                    ItemUIChange(this, Item.pathBlak);

                    this.isInteractable = false;

                    this.GetComponent<Animator>().enabled = false;
                });
            }



        }





        private void CreatOrdinary(Item item)
        {
            if (isCreate2)
            {
                // 第一次移动后生成普通
                if (OrdinaryItemobj != null)
                {
                    //isCreate = false;
                    var obj = Instantiate<OrdinaryItem>(OrdinaryItemobj, this.V3pos, Quaternion.identity);

                    obj.isTriggerExplode = true;
                    obj.index = this.index;
                    obj.pos = this.pos;
                    obj.V3pos = this.V3pos;
                    Field.Instance.alllist.Add(obj);
                    // Debug.Log(this.pos + "@" + this.index);
                }

            }
 
           
        }


        private void CreatChange(Item item)
        {
            if (isCreate2)
            {
                // 第一次移动后生成普通
                if (OrdinaryItemobj != null)
                {
                    isCreate2 = false;
                    var obj = Instantiate<OrdinaryItem>(OrdinaryItemobj, this.V3pos, Quaternion.identity);

                    obj.isTriggerExplode = true;
                    obj.index = this.index;
                    obj.pos = this.pos;
                    obj.V3pos = this.V3pos;
                    Field.Instance.alllist.Add(obj);
                    // Debug.Log(this.pos + "@" + this.index);
                }

            }
            else
            {
               // UnityEngine.Debug.LogError(PlayerPrefs.GetString("strItemTag"));
                CreateFourChangeItem(this);


            }


        }


        private void CreateFourChangeItem(Item item)
        {

            if (PlayerPrefs.GetString("strItemTag") == "ChangDownItem")
            {

                if (ChangeDownItem != null)
                {
                    var obj = Instantiate<ChangeDownItem>(ChangeDownItem, PublicControl.Instance.tempItem.V3pos, Quaternion.identity);


                    obj.index = PublicControl.Instance.tempItem.index;
                    obj.pos = PublicControl.Instance.tempItem.pos;
                    obj.V3pos = PublicControl.Instance.tempItem.V3pos;
                    Field.Instance.alllist.Add(obj);
                    PlayerPrefs.SetString("strItemTag", "null");
                    return;
                }
            }

            if (PlayerPrefs.GetString("strItemTag") == "ChangLeftItem")
            {

                if (ChangeLeftItem != null)
                {
                    var obj = Instantiate<ChangeLeftItem>(ChangeLeftItem, PublicControl.Instance.tempItem.V3pos, Quaternion.identity);


                    obj.index = PublicControl.Instance.tempItem.index;
                    obj.pos = PublicControl.Instance.tempItem.pos;
                    obj.V3pos = PublicControl.Instance.tempItem.V3pos;
                    Field.Instance.alllist.Add(obj);
                    PlayerPrefs.SetString("strItemTag", "null");
                    return;
                }
            }

            if (PlayerPrefs.GetString("strItemTag") == "ChangUpItem")
            {

                if (ChangeUpItem != null)
                {
                    var obj = Instantiate<ChangeUpItem>(ChangeUpItem, PublicControl.Instance.tempItem.V3pos, Quaternion.identity);


                    obj.index = PublicControl.Instance.tempItem.index;
                    obj.pos = PublicControl.Instance.tempItem.pos;
                    obj.V3pos = PublicControl.Instance.tempItem.V3pos;
                    Field.Instance.alllist.Add(obj);
                    PlayerPrefs.SetString("strItemTag", "null");
                    return;
                }
            }

            if (PlayerPrefs.GetString("strItemTag") == "ChangRightItem")
            {

                if (ChangeDownItem != null)
                {
                    var obj = Instantiate<ChangeRightItem>(ChangeRightItem, PublicControl.Instance.tempItem.V3pos, Quaternion.identity);


                    obj.index = PublicControl.Instance.tempItem.index;
                    obj.pos = PublicControl.Instance.tempItem.pos;
                    obj.V3pos = PublicControl.Instance.tempItem.V3pos;
                    Field.Instance.alllist.Add(obj);
                    PlayerPrefs.SetString("strItemTag", "null");
                    return;
                }
            }

            else
            {
                if (OrdinaryItemobj != null)
                {

                    var obj = Instantiate<OrdinaryItem>(OrdinaryItemobj, this.V3pos, Quaternion.identity);

                    obj.isTriggerExplode = true;
                    obj.index = this.index;
                    obj.pos = this.pos;
                    obj.V3pos = this.V3pos;
                    Field.Instance.alllist.Add(obj);
                    PlayerPrefs.SetString("strItemTag", "null");

                }

            }


        }


    
    
    
    }

}