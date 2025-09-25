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
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms;


namespace POPBlocks.Scripts.Items
{
    //横蓝
    public class BlueItem : Item
    {
        public delegate void OnValueChange(Item item, bool isbool);
        public static event OnValueChange ValueChangedHengBlue;
        public OrdinaryItem OrdinaryItemobj;
        public ChangeDownItem ChangeDownItem;
        public ChangeLeftItem ChangeLeftItem;
        public ChangeRightItem ChangeRightItem;
        public ChangeUpItem ChangeUpItem;
        // 生成带目标的普通块                                        
        public bool isChangeBlue = true;

        public override void OnEnable()
        {
            OrdinaryItem.ValueHengBlueChangeMove += ReceiveValueHengBlueMove;
            ChangeDownItem.ValueHengBlueChangeMove += ReceiveValueHengBlueMove;
            ChangeLeftItem.ValueHengBlueChangeMove += ReceiveValueHengBlueMove;
            ChangeUpItem.ValueHengBlueChangeMove += ReceiveValueHengBlueMove;
            ChangeRightItem.ValueHengBlueChangeMove += ReceiveValueHengBlueMove;
        }
        public override void OnDisable()
        {
            OrdinaryItem.ValueHengBlueChangeMove -= ReceiveValueHengBlueMove;
            ChangeDownItem.ValueHengBlueChangeMove -= ReceiveValueHengBlueMove;
            ChangeLeftItem.ValueHengBlueChangeMove -= ReceiveValueHengBlueMove;
            ChangeUpItem.ValueHengBlueChangeMove -= ReceiveValueHengBlueMove;
            ChangeRightItem.ValueHengBlueChangeMove -= ReceiveValueHengBlueMove;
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
            foreach (var item in Field.Instance.alllist)
            {
                if (item.isInteractable == true && item.index != this.index)
                {
                    item.isInteractable = false;
                }
            }

            if (ValueChangedHengBlue != null)
            {
                ValueChangedHengBlue(this, isChangeBlue);
                this.isBlueMove = true;
            }

            if (isChangeBlue)
            {
                isChangeBlue = false;
                return;
            }
            else
            {
                isChangeBlue = true;
                //重新让所有的可交互
                foreach (var item in Field.Instance.alllist)
                {
                    if (item.isInteractable == false)
                    {
                        item.isInteractable = true;
                    }
                }
            }
        }

        private void OnMouseUp()
        {

        }
        //接收白块传递消息
        private void ReceiveValueHengBlueMove(Item item)
        {
            if (this.isBlueMove)
            {
                if (this.hengBlueOrShuBlue == HengBlueOrShuBlueState.Heng)
                {
                    if (this.pos.y != item.pos.y)
                    {
                        return;
                    }
                }
                else if (this.hengBlueOrShuBlue == HengBlueOrShuBlueState.Shu)
                {
                    if (this.pos.x != item.pos.x)
                    {
                        return;
                    }
                }
                else
                {

                    return;
                }
                //CreatOrdinary();
                CreatChange(item);
                this.V3pos = item.V3pos;
                this.pos = item.pos;
                this.index = item.index;

                this.transform.GetChild(1).gameObject.SetActive(false);
                //Debug.Log(this.pos + "@" + this.index);
                this.transform.DOMove(item.V3pos, 1).OnComplete(() =>
                {
                    if (this.hengBlueOrShuBlue == HengBlueOrShuBlueState.Shu && (item.isChangeUp || item.isChangeDown))
                    {
                        ItemUIChange(this, pathShuBlue);
                    }
                    else if (this.hengBlueOrShuBlue == HengBlueOrShuBlueState.Heng && (item.isChangeLeft || item.isChangeRight))
                    {
                        ItemUIChange(this, pathHengBlue);
                    }
                    else
                    {
                        Field.Instance.alllist.Remove(item);
                        this.transform.GetChild(1).gameObject.SetActive(true);
                        item.gameObject.SetActive(false);
                        Destroy(item.gameObject);
                    }

                    foreach (var item in Field.Instance.alllist)
                    {
                        if (item.isOrdinaryToBlue)
                        {
                            item.isOrdinaryToBlue = false;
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
                    isBlueMove = false;
                });
            }
        }

        private void CreatOrdinary()
        {
            if (OrdinaryItemobj != null)
            {
                var obj = Instantiate(OrdinaryItemobj, this.V3pos, Quaternion.identity);

                obj.isTriggerExplode = true;
                obj.index = this.index;
                obj.pos = this.pos;
                obj.V3pos = this.V3pos;
                Field.Instance.alllist.Add(obj);
                Debug.Log(this.pos + "@" + this.index);
            }
        }

        private void CreatChange(Item item)
        {
            if (isCreate)
            {
                // 第一次移动后生成普通
                if (OrdinaryItemobj != null)
                {
                    isCreate = false;
                    var obj = Instantiate<OrdinaryItem>(OrdinaryItemobj, this.V3pos, Quaternion.identity);

                    obj.isTriggerExplode = true;
                    obj.index = this.index;
                    obj.pos = this.pos;
                    obj.V3pos = this.V3pos;
                    Field.Instance.alllist.Add(obj);
                    return;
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
                    try
                    {
                        var obj = Instantiate<ChangeDownItem>(ChangeDownItem, PublicControl.Instance.tempItem.V3pos, Quaternion.identity);
                        obj.index = PublicControl.Instance.tempItem.index;
                        obj.pos = PublicControl.Instance.tempItem.pos;
                        obj.V3pos = PublicControl.Instance.tempItem.V3pos;
                        Field.Instance.alllist.Add(obj);
                        PlayerPrefs.SetString("strItemTag", "null");
                        return;
                    }
                    catch
                    {
                        Debug.Log("报错");
                    }
                }
            }

            if (PlayerPrefs.GetString("strItemTag") == "ChangLeftItem")
            {
                if (ChangeLeftItem != null)
                {
                    try
                    {
                        var obj = Instantiate<ChangeLeftItem>(ChangeLeftItem, PublicControl.Instance.tempItem.V3pos, Quaternion.identity);
                        obj.index = PublicControl.Instance.tempItem.index;
                        obj.pos = PublicControl.Instance.tempItem.pos;
                        obj.V3pos = PublicControl.Instance.tempItem.V3pos;
                        Field.Instance.alllist.Add(obj);
                        PlayerPrefs.SetString("strItemTag", "null");
                        return;
                    }
                    catch
                    {

                    }
                }
            }

            if (PlayerPrefs.GetString("strItemTag") == "ChangUpItem")
            {

                if (ChangeUpItem != null)
                {
                    try
                    {
                        var obj = Instantiate<ChangeUpItem>(ChangeUpItem, PublicControl.Instance.tempItem.V3pos, Quaternion.identity);
                        obj.index = PublicControl.Instance.tempItem.index;
                        obj.pos = PublicControl.Instance.tempItem.pos;
                        obj.V3pos = PublicControl.Instance.tempItem.V3pos;
                        Field.Instance.alllist.Add(obj);
                        PlayerPrefs.SetString("strItemTag", "null");
                        return;
                    }
                    catch
                    {

                    }
                }
            }

            if (PlayerPrefs.GetString("strItemTag") == "ChangRightItem")
            {

                if (ChangeDownItem != null)
                {
                    try
                    {
                        var obj = Instantiate<ChangeRightItem>(ChangeRightItem, PublicControl.Instance.tempItem.V3pos, Quaternion.identity);
                        obj.index = PublicControl.Instance.tempItem.index;
                        obj.pos = PublicControl.Instance.tempItem.pos;
                        obj.V3pos = PublicControl.Instance.tempItem.V3pos;
                        Field.Instance.alllist.Add(obj);
                        PlayerPrefs.SetString("strItemTag", "null");
                        return;
                    }
                    catch
                    {

                    }
                }
            }

            else
            {
                if (OrdinaryItemobj != null)
                {
                    try
                    {
                        var obj = Instantiate<OrdinaryItem>(OrdinaryItemobj, this.V3pos, Quaternion.identity);
                        obj.isTriggerExplode = true;
                        obj.index = this.index;
                        obj.pos = this.pos;
                        obj.V3pos = this.V3pos;
                        Field.Instance.alllist.Add(obj);
                        PlayerPrefs.SetString("strItemTag", "null");
                    }
                    catch
                    {

                    }
                }
            }
        }
    }
}