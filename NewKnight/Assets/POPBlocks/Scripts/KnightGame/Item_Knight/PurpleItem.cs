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

using UnityEngine;
using POPBlocks.Scripts.LevelHandle;
using DG.Tweening;


namespace POPBlocks.Scripts.Items
{
    //紫色 可移动
    public class PurpleItem : Item
    {
        public delegate void OnValueChange(Item item);
        public static event OnValueChange ValueChanged;

        public Vector3 targrtPos;

        public ChangeDownItem ChangeDownItem;
        public ChangeLeftItem ChangeLeftItem;
        public ChangeRightItem ChangeRightItem;
        public ChangeUpItem ChangeUpItem;

       

        public OrdinaryItem Ordinary;
        public Item TempItem;
        public Item ItemOld;

        private void Start()
        {
            SetLayer(28);
        }

        private void OnMouseDown()
        {
            //现在原先的位置生成普通块
            CreatOrdinaryItem();

        
            // 鼠标点击  获取移动的目标点
            targrtPos = GetTarPos();

            this.transform.GetChild(1).gameObject.SetActive(false);
            this.transform.DOMove(targrtPos, 1).OnComplete(() => {

                this.transform.GetChild(1).gameObject.SetActive(true);
                foreach (var item in Field.Instance.alllist)
                {
                    if (item.index == TempItem.index && item.tag != "PurpleItem")
                    {
                     
                        item.gameObject.SetActive(false);
                        Field.Instance.alllist.Remove(item);


                    }
                }

               

            });
        }

        public void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.gameObject.tag == "ChangUpItem")
            {
                ItemUIChange(this, Item.pathPurpleUp);
                this.purpleState = PurpleState.UP;
            }
            if (collision.gameObject.tag == "ChangRightItem")
            {
                ItemUIChange(this, Item.pathPurpleRight);
                this.purpleState = PurpleState.Right;
            }
            if (collision.gameObject.tag == "ChangDownItem")
            {
                ItemUIChange(this, Item.pathPurpleDown);
                this.purpleState = PurpleState.Down;
            }
            if (collision.gameObject.tag == "ChangLeftItem")
            {
                ItemUIChange(this, Item.pathPurpleLeft);
                this.purpleState = PurpleState.Left;
            }
            // 碰到普通块
            //if (collision.gameObject.tag == "OrdinaryItem")
            //{
            //    collision.gameObject.SetActive(false);
               
            //}


        }

        public Vector3 GetTarPos()
        {
      

            if (purpleState == PurpleState.UP)
            {
                foreach (var item in Field.Instance.alllist)
                {
                    if (item.isTriggerExplode || item.isChangeDown || item.isChangeLeft || item.isChangeRight || item.isChangeUp && item != null)
                    {
                        if (item.index == (this.index - (LevelManager.Instance.level.size.x)))
                        {
                            TempItem = item;
                            targrtPos = item.V3pos;

                            this.index = item.index;
                            this.pos = item.pos;
                            this.V3pos = item.V3pos;


                           

                            break;
                        }
                    }

                   
                }
            }

            else if (purpleState == PurpleState.Down)
            {

                foreach (var item in Field.Instance.alllist)
                {
                    if (item.isTriggerExplode || item.isChangeDown || item.isChangeLeft || item.isChangeRight || item.isChangeUp && item != null)
                    {

                        if (item.index == (this.index + (LevelManager.Instance.level.size.x)))
                        {
                            TempItem = item;
                            targrtPos = item.V3pos;

                            this.index = item.index;
                            this.pos = item.pos;
                            this.V3pos = item.V3pos;
                           
                            break;
                        }

                    }

                }
            }

            else if (purpleState == PurpleState.Left)
            {
                foreach (var item in Field.Instance.alllist)
                {
                    if (item.isTriggerExplode || item.isChangeDown || item.isChangeLeft || item.isChangeRight || item.isChangeUp && item != null)
                    {
                        if (item.index == (this.index - 1))
                        {
                            TempItem = item;
                            targrtPos = item.V3pos;

                            this.index = item.index;
                            this.pos = item.pos;
                            this.V3pos = item.V3pos;

                       
                            break;
                        }

                    }

                }
            }

            else if (purpleState == PurpleState.Right)
            {
                foreach (var item in Field.Instance.alllist)
                {
                    if (item.isTriggerExplode || item.isChangeDown || item.isChangeLeft || item.isChangeRight || item.isChangeUp && item != null)
                    {
                        if (item.index == (this.index + 1))
                        {
                            TempItem = item;
                            targrtPos = item.V3pos;

                            this.index = item.index;
                            this.pos = item.pos;
                            this.V3pos = item.V3pos;
                         
                            break;
                        }

                    }

                }
            }
            else
            {

            }


            return targrtPos;
        }

        public void CreatOrdinaryItem()
        {
            if (this.isPurpleOne == false)
            {
                if (Ordinary != null)
                {
                    //没次场景切换 都要重新赋值 isFristCreateOrdinary
                    this.isPurpleOne = true;
                    var obj = Instantiate<OrdinaryItem>(Ordinary, this.V3pos, Quaternion.identity);

                    obj.isTriggerExplode = true;
                    obj.index = this.index;
                    obj.pos = this.pos;
                    obj.V3pos = this.V3pos;
                    Field.Instance.alllist.Add(obj);
                }
            }
            else
            {
                if (TempItem.isTriggerExplode)
                {
                    if (Ordinary != null)
                    {
                        //没次场景切换 都要重新赋值 isFristCreateOrdinary
                        // isFristCreateOrdinary = false;
                        var obj = Instantiate<OrdinaryItem>(Ordinary, TempItem.V3pos, Quaternion.identity);

                        obj.isTriggerExplode = true;
                        obj.index = TempItem.index;
                        obj.pos = TempItem.pos;
                        obj.V3pos = TempItem.V3pos;
                        Field.Instance.alllist.Add(obj);
                    }


                }

                else if (TempItem.isChangeDown)
                {
                    if (ChangeDownItem != null)
                    {
                        //没次场景切换 都要重新赋值 isFristCreateOrdinary
                        // isFristCreateOrdinary = false;
                        var obj = Instantiate<ChangeDownItem>(ChangeDownItem, TempItem.V3pos, Quaternion.identity);

                        obj.isTriggerExplode = true;
                        obj.index = TempItem.index;
                        obj.pos = TempItem.pos;
                        obj.V3pos = TempItem.V3pos;
                        Field.Instance.alllist.Add(obj);
                    }


                }


                else if (TempItem.isChangeLeft)
                {
                    if (ChangeLeftItem != null)
                    {
                        //没次场景切换 都要重新赋值 isFristCreateOrdinary
                        // isFristCreateOrdinary = false;
                        var obj = Instantiate<ChangeLeftItem>(ChangeLeftItem, TempItem.V3pos, Quaternion.identity);

                        obj.isTriggerExplode = true;
                        obj.index = TempItem.index;
                        obj.pos = TempItem.pos;
                        obj.V3pos = TempItem.V3pos;
                        Field.Instance.alllist.Add(obj);
                    }

                }


                else if (TempItem.isChangeRight)
                {
                    if (ChangeRightItem != null)
                    {
                        //没次场景切换 都要重新赋值 isFristCreateOrdinary
                        // isFristCreateOrdinary = false;
                        var obj = Instantiate<ChangeRightItem>(ChangeRightItem, TempItem.V3pos, Quaternion.identity);

                        obj.isTriggerExplode = true;
                        obj.index = TempItem.index;
                        obj.pos = TempItem.pos;
                        obj.V3pos = TempItem.V3pos;
                        Field.Instance.alllist.Add(obj);
                    }

                }

                else if (TempItem.isChangeUp)
                {
                    if (ChangeUpItem != null)
                    {
                        //没次场景切换 都要重新赋值 isFristCreateOrdinary
                        // isFristCreateOrdinary = false;
                        var obj = Instantiate<ChangeUpItem>(ChangeUpItem, TempItem.V3pos, Quaternion.identity);

                        obj.isTriggerExplode = true;
                        obj.index = TempItem.index;
                        obj.pos = TempItem.pos;
                        obj.V3pos = TempItem.V3pos;
                        Field.Instance.alllist.Add(obj);
                    }

                }


            }





        }


     
          





    }


}