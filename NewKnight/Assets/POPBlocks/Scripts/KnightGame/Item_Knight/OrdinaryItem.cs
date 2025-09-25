
using DG.Tweening;
using POPBlocks.Scripts.LevelHandle;
using System;
using System.Collections;
using System.Collections.Generic;
//using Unity.VisualScripting.YamlDotNet.Core;
using UnityEngine;

namespace POPBlocks.Scripts.Items
{
    public class OrdinaryItem : Item
    {

        // 普通地块 和
        //

        public delegate void OnRedMoveChange(Item item);
        public static event OnRedMoveChange ValueRedMove;

        public delegate void OnHengBlueChange(Item item);
        public static event OnHengBlueChange ValueHengBlueChangeMove;



        public delegate void OnXieGreeChange(Item item);
        public static event OnXieGreeChange ValueXieGreeChangeMove;



        public delegate void OnFouGreenChange(Item item);
        public static event OnFouGreenChange ValueFourGreenChangeMove;
        private int tagIndex;

        //从小到大的 需要倒序的部分
        private List<Item> items = new List<Item>();
        private List<Item> itemstemp = new List<Item>();

        // 四向 竖
        private List<Item> items2 = new List<Item>();
        private List<Item> items2temp = new List<Item>();

        //从小到大的 需要倒序的部分
        private List<Item> itemsSecond = new List<Item>();
        private List<Item> itemsSecondtemp = new List<Item>();

        // 四向 竖
        private List<Item> itemsSecond2 = new List<Item>();
        private List<Item> itemsSecond2temp = new List<Item>();
        private int Index = 0;

        private Vector2Int xieItempos;



        public override void OnEnable()
        {

            BlueItem.ValueChangedHengBlue += ReceiveValueHengBlue;
            ObstacleItem.ValueChangedObstacle += ReceiveValueObstacle;
          

            XieGreeLeftItem.ValueChangedXieGree += ReceiveValueXieGree;
            XieGreeRightItem.ValueChangedXieGree += ReceiveValueXieGree;
            FourItem.ValueChangedFourGreen += ReceiveValueFourGreen;
        }


        public override void OnDisable()
        {
            BlueItem.ValueChangedHengBlue -= ReceiveValueHengBlue;
            ObstacleItem.ValueChangedObstacle -= ReceiveValueObstacle;

            XieGreeRightItem.ValueChangedXieGree -= ReceiveValueXieGree;
            XieGreeLeftItem.ValueChangedXieGree -= ReceiveValueXieGree;
            FourItem.ValueChangedFourGreen -= ReceiveValueFourGreen;
        }

        private void OnMouseDown()
        {
            items.Clear();
            items2.Clear();
            itemsSecond.Clear();
            itemsSecond2.Clear();

            itemstemp.Clear();
            items2temp.Clear();
            itemsSecondtemp.Clear();
            itemsSecond2temp.Clear();
            OnClickBlueOrdinary();
        }

        /// <summary>
        /// 碰撞到其他的物体
        /// </summary>
        /// <param name="collision"></param>
        public void OnTriggerEnter2D(Collider2D collision)
        {
            //主角碰到普通地块 生成爆炸效果
            if (collision.gameObject.tag == "Player")
            {
                if (this.isTriggerExplode)
                {
                    Createxplod();
                }

                // Debug.Log(this.pos + "@" + this.index);

            }
        }

        public void Createxplod()
        {
            var go = Instantiate(this.itemsParticles, this.V3pos, Quaternion.identity);
        }

        // 接收横蓝的信息
        public void ReceiveValueHengBlue(Item item, bool isbool)
        {
            if (isbool)
            {
                StartCoroutine(ChangeHengBlue(item));
               // StartCoroutine(ChangeHengBlue2(item));
            }
            else
            {
                StartCoroutine(ChangeHengOrdnary(item));
                StartCoroutine(ChangeHengOrdnary2(item));
            }
        }

        // 接收障碍物的信息
        public void ReceiveValueObstacle(Item item1, bool isbool)
        {
            if (isbool)
            {
                foreach (Item item in Field.Instance.alllist)
                {
                    if (item.index == (item1.index - LevelManager.Instance.level.size.x))
                    {
                        if (item != null && item.isTriggerExplode == true) // isTriggerExplode 普通块 
                        {
                            ItemUIChange(item, Item.pathRedMove);
                            item.isOrdinaryToRedMove = true;
                        }
                    }
                    if (item.index == (item1.index + LevelManager.Instance.level.size.x))
                    {
                        if (item != null && item.isTriggerExplode == true)
                        {
                            ItemUIChange(item, Item.pathRedMove);
                            item.isOrdinaryToRedMove = true;
                        }
                    }
                    if (item.index == (item1.index - 1))
                    {
                        if (item != null && item.isTriggerExplode == true)
                        {
                            ItemUIChange(item, Item.pathRedMove);
                            item.isOrdinaryToRedMove = true;
                        }
                    }
                    if (item.index == (item1.index + 1))
                    {
                        if (item != null && item.isTriggerExplode == true)
                        {
                            ItemUIChange(item, Item.pathRedMove);
                            item.isOrdinaryToRedMove = true;
                        }
                    }
                }
            }
            else
            {
                foreach (var item in Field.Instance.alllist)
                {
                    if (item.isOrdinaryToRedMove)
                    {
                        ResetItem(item);
                    }
                }
            }
        }

        private void OnClickBlueOrdinary()
        {
            //点击变成蓝色的普通块
            if (this.isOrdinaryToBlue)
            {
                ItemUIChange(this, Item.pathBlueTag);
                this.isOrdinaryToBlue = false;

                if (ValueHengBlueChangeMove != null)
                {
                    ValueHengBlueChangeMove(this);
                }
            }

            //斜藍
            if (this.isOrdinaryToGreed)
            {
                ItemUIChange(this, Item.pathGreeTag);

                this.isOrdinaryToGreed = false;
                if (ValueXieGreeChangeMove != null)
                {
                    ValueXieGreeChangeMove(this);
                }

            }

            //四向
            if (this.isOrdinaryToFourGreen)
            {
                ItemUIChange(this, Item.pathFourGreenTag);

                this.isOrdinaryToFourGreen = false;
                if (ValueFourGreenChangeMove != null)
                {
                    ValueFourGreenChangeMove(this);
                }

            }

            //四向单向
            if (this.isOrdinaryToRedMove)
            {
                ItemUIChange(this, Item.pathRedTag);

                this.isOrdinaryToRedMove = false;
                if (ValueRedMove != null)
                {
                    ValueRedMove(this);
                }

            }

            foreach (var item in Field.Instance.alllist)
            {
                if (item.isOrdinaryToRedMove)
                {
                    ResetItem(item);
                }
                if (item.isOrdinaryToFourGreen)
                {
                    ResetItem(item);
                }
                if (item.isOrdinaryToGreed)
                {
                    ResetItem(item);
                }

                if (item.isOrdinaryToBlue)
                {
                    ResetItem(item);
                }
            }
        }


        //横向 竖向 变蓝动画
        IEnumerator ChangeHengBlue(Item item)
        {
            items.Clear();

            if (item.hengBlueOrShuBlue == HengBlueOrShuBlueState.Heng)  // 横蓝状态
            {
                // left
                items.Clear();
                itemstemp.Clear();
                tagIndex = -1;

                for (int i = 0; i < Field.Instance.alllist.Count; i++)
                {
                    if ((Field.Instance.alllist[i].pos.y == item.pos.y) && Field.Instance.alllist[i].pos.x != item.pos.x && item != null)
                    {
                        if (Field.Instance.alllist[i].index < item.index)
                        {
                            items.Add(Field.Instance.alllist[i]);
                        }
                        else
                        {

                        }
                    }
                }
                SortBigToSmall(items);

                foreach (var item1 in items)
                {
                    if (item1.isObstacle || item1.isPlayer || item1.isTriggerWin)
                    {
                        if (item1.index < items[0].index)
                        {
                            tagIndex = item1.index + 1;

                        }
                        else if (item1.index == items[0].index)
                        {

                            tagIndex = item1.index;
                            break;
                        }
                    }
                }
                for (int i = 0; i < items.Count; i++)
                {

                    if (items[i].index >= tagIndex && tagIndex != -1)
                    {
                        itemstemp.Add(items[i]);
                    }
                }


                if (itemstemp.Count > 0)
                {
                    for (int i = 0; i < itemstemp.Count; i++)
                    {
                        if (itemstemp[i].isObstacle != true && itemstemp[i].isPlayer != true && itemstemp[i].isTriggerWin != true)
                        {
                            itemstemp[i].isOrdinaryToBlue = true;
                            ItemUIChange(itemstemp[i], Item.pathOrdinaryBlue);
                            yield return new WaitForSeconds(0.1f);
                        }


                    }

                }
                else
                {

                    for (int i = 0; i < items.Count; i++)
                    {
                        if (items[i].isObstacle != true && items[i].isPlayer != true && items[i].isTriggerWin != true)
                        {
                            items[i].isOrdinaryToBlue = true;
                            ItemUIChange(items[i], Item.pathOrdinaryBlue);
                            yield return new WaitForSeconds(0.1f);
                        }


                    }
                }


                // right
                itemsSecond.Clear();
                itemsSecondtemp.Clear();
                tagIndex = -1;

                //横
                for (int i = 0; i < Field.Instance.alllist.Count; i++)
                {
                    if ((Field.Instance.alllist[i].pos.y == item.pos.y) && Field.Instance.alllist[i].pos.x != item.pos.x && item != null)
                    {
                        if (Field.Instance.alllist[i].index < item.index)
                        {

                        }
                        else
                        {
                            itemsSecond.Add(Field.Instance.alllist[i]);
                        }


                    }
                }
                // SortBigToSmall(itemsSecond);
                foreach (var item1 in itemsSecond)
                {
                    if (item1.isObstacle || item1.isPlayer || item1.isTriggerWin)
                    {
                        if (item1.index > itemsSecond[0].index)
                        {
                            tagIndex = item1.index - 1;


                        }
                        else if (item1.index == itemsSecond[0].index)
                        {
                            tagIndex = item1.index;
                             break;
                        }
                    }
                }

                for (int i = 0; i < itemsSecond.Count; i++)
                {

                    if (itemsSecond[i].index <= tagIndex && tagIndex != -1)
                    {
                        itemsSecondtemp.Add(itemsSecond[i]);
                    }
                }
                if (itemsSecondtemp.Count > 0)
                {
                    for (int i = 0; i < itemsSecondtemp.Count; i++)
                    {
                        if (itemsSecondtemp[i].isObstacle != true && itemsSecondtemp[i].isPlayer != true && itemsSecondtemp[i].isTriggerWin != true)
                        {
                            itemsSecondtemp[i].isOrdinaryToBlue = true;
                            ItemUIChange(itemsSecondtemp[i], Item.pathOrdinaryBlue);
                            yield return new WaitForSeconds(0.1f);
                        }


                    }
                }
                else
                {
                    for (int i = 0; i < itemsSecond.Count; i++)
                    {
                        if (itemsSecond[i].isObstacle != true && itemsSecond[i].isPlayer != true && itemsSecond[i].isTriggerWin != true)
                        {
                            itemsSecond[i].isOrdinaryToBlue = true;
                            ItemUIChange(itemsSecond[i], Item.pathOrdinaryBlue);
                            yield return new WaitForSeconds(0.1f);
                        }


                    }
                }

            }


            if (item.hengBlueOrShuBlue == HengBlueOrShuBlueState.Shu)
            {
                //down
                itemsSecond2.Clear();
                itemsSecond2temp.Clear();
                tagIndex = -1;

                for (int i = 0; i < Field.Instance.alllist.Count; i++)
                {
                    if ((Field.Instance.alllist[i].pos.x == item.pos.x) && Field.Instance.alllist[i].pos.y != item.pos.y && item != null)
                    {
                        if (Field.Instance.alllist[i].index < item.index)
                        {

                        }
                        else
                        {
                            itemsSecond2.Add(Field.Instance.alllist[i]);
                        }
                    }
                }


                foreach (var item1 in itemsSecond2)
                {
                    if (item1.isObstacle || item1.isPlayer || item1.isTriggerWin)
                    {
                        if (item1.index < itemsSecond2[0].index)
                        {
                            tagIndex = item1.index - LevelManager.Instance.level.size.x;


                        }
                        else if (item1.index == itemsSecond2[0].index)
                        {
                            tagIndex = item1.index;
                            break;
                        }
                    }
                }



                for (int i = 0; i < itemsSecond2.Count; i++)
                {

                    if (itemsSecond2[i].index <= tagIndex && tagIndex != -1)
                    {
                        //Debug.Log(itemsSecond2[i]);
                        itemsSecond2temp.Add(itemsSecond2[i]);
                    }
                }
                if (itemsSecond2temp.Count > 0)
                {
                    for (int i = 0; i < itemsSecond2temp.Count; i++)
                    {
                        if (itemsSecond2temp[i].isObstacle != true && itemsSecond2temp[i].isPlayer != true && itemsSecond2temp[i].isTriggerWin != true)
                        {
                            itemsSecond2temp[i].isOrdinaryToBlue = true;
                            ItemUIChange(itemsSecond2temp[i], Item.pathOrdinaryBlue);
                            yield return new WaitForSeconds(0.1f);
                        }


                    }
                }
                else
                {
                    for (int i = 0; i < itemsSecond2.Count; i++)
                    {
                        if (itemsSecond2[i].isObstacle != true && itemsSecond2[i].isPlayer != true && itemsSecond2[i].isTriggerWin != true)
                        {
                            itemsSecond2[i].isOrdinaryToBlue = true;
                            ItemUIChange(itemsSecond2[i], Item.pathOrdinaryBlue);
                            yield return new WaitForSeconds(0.1f);
                        }


                    }

                }



                // up
                items2.Clear();
                items2temp.Clear();
                tagIndex = -1;


                //shu
                for (int i = 0; i < Field.Instance.alllist.Count; i++)
                {
                    if ((Field.Instance.alllist[i].pos.x == item.pos.x) && Field.Instance.alllist[i].pos.y != item.pos.y && item != null)
                    {
                        if (Field.Instance.alllist[i].index < item.index)
                        {
                            items2.Add(Field.Instance.alllist[i]);


                        }
                        else
                        {

                        }


                    }
                }


                SortBigToSmall(items2);


                foreach (var item1 in items2)
                {
                    // 障碍物 或者主角
                    if (item1.isObstacle || item1.isPlayer || item1.isTriggerWin)
                    {
                        if (item1.index < items2[0].index)
                        {
                            tagIndex = item1.index + LevelManager.Instance.level.size.x;

                        }
                        else if (item1.index == items2[0].index)
                        {

                            tagIndex = item1.index;
                            // break;
                        }

                    }
                }
                for (int i = 0; i < items2.Count; i++)
                {

                    if (items2[i].index >= tagIndex && tagIndex != -1)
                    {
                        items2temp.Add(items2[i]);
                    }
                }

                if (items2temp.Count > 0)
                {

                    for (int i = 0; i < items2temp.Count; i++)
                    {
                        if (items2temp[i].isObstacle != true && items2temp[i].isPlayer != true && items2temp[i].isTriggerWin != true)
                        {
                            items2temp[i].isOrdinaryToBlue = true;
                            ItemUIChange(items2temp[i], Item.pathOrdinaryBlue);
                            yield return new WaitForSeconds(0.1f);
                        }


                    }
                }
                else
                {

                    for (int i = 0; i < items2.Count; i++)
                    {
                        if (items2[i].isObstacle != true && items2[i].isPlayer != true && items2[i].isTriggerWin != true)
                        {
                            items2[i].isOrdinaryToBlue = true;
                            ItemUIChange(items2[i], Item.pathOrdinaryBlue);
                            yield return new WaitForSeconds(0.1f);
                        }


                    }
                }



            }


        }


     



        //横向 竖向 变普通
        IEnumerator ChangeHengOrdnary(Item item)
        {
            items.Clear();
            if (item.hengBlueOrShuBlue == HengBlueOrShuBlueState.Heng)  // 横蓝状态
            {
                for (int i = 0; i < Field.Instance.alllist.Count; i++)
                {
                    if ((Field.Instance.alllist[i].pos.y == item.pos.y) && Field.Instance.alllist[i].pos.x != item.pos.x && item != null)
                    {
                        if (!Field.Instance.alllist[i].isTriggerWin && !Field.Instance.alllist[i].isPlayer && !Field.Instance.alllist[i].isObstacle)
                        {


                            if (Field.Instance.alllist[i].index < item.index)
                            {
                                items.Add(Field.Instance.alllist[i]);
                            }
                            else
                            {

                            }

                        }



                    }
                }


                SortBigToSmall(items);
                for (int i = 0; i < items.Count; i++)
                {
                    items[i].isOrdinaryToBlue = false;
                    ResetItem(items[i]);
                    yield return new WaitForSeconds(0.1f);

                }





                items.Clear();

            }


            if (item.hengBlueOrShuBlue == HengBlueOrShuBlueState.Shu)
            {
                for (int i = 0; i < Field.Instance.alllist.Count; i++)
                {
                    if ((Field.Instance.alllist[i].pos.x == item.pos.x) && Field.Instance.alllist[i].pos.y != item.pos.y && item != null)
                    {
                        if (!Field.Instance.alllist[i].isTriggerWin && !Field.Instance.alllist[i].isPlayer && !Field.Instance.alllist[i].isObstacle)
                        {
                            if (Field.Instance.alllist[i].index < item.index)
                            {
                                items.Add(Field.Instance.alllist[i]);
                            }
                            else
                            {

                            }

                        }


                    }
                }


                SortBigToSmall(items);
                for (int i = 0; i < items.Count; i++)
                {
                    items[i].isOrdinaryToBlue = false;
                    ResetItem(items[i]);
                    yield return new WaitForSeconds(0.1f);

                }

                items.Clear();

            }

        }


        //横向 竖向 变普通 2
        IEnumerator ChangeHengOrdnary2(Item item)
        {
            itemsSecond.Clear();
            if (item.hengBlueOrShuBlue == HengBlueOrShuBlueState.Heng)  // 横蓝状态
            {
                for (int i = 0; i < Field.Instance.alllist.Count; i++)
                {
                    if ((Field.Instance.alllist[i].pos.y == item.pos.y) && Field.Instance.alllist[i].pos.x != item.pos.x && item != null)
                    {
                        if (!Field.Instance.alllist[i].isTriggerWin && !Field.Instance.alllist[i].isPlayer && !Field.Instance.alllist[i].isObstacle)
                        {
                            if (Field.Instance.alllist[i].index < item.index)
                            {

                            }
                            else
                            {
                                itemsSecond.Add(Field.Instance.alllist[i]);
                            }

                        }



                    }
                }





                for (int i = 0; i < itemsSecond.Count; i++)
                {
                    itemsSecond[i].isOrdinaryToBlue = false;
                    ResetItem(itemsSecond[i]);
                    yield return new WaitForSeconds(0.1f);
                }


                itemsSecond.Clear();

            }


            if (item.hengBlueOrShuBlue == HengBlueOrShuBlueState.Shu)
            {
                for (int i = 0; i < Field.Instance.alllist.Count; i++)
                {
                    if ((Field.Instance.alllist[i].pos.x == item.pos.x) && Field.Instance.alllist[i].pos.y != item.pos.y && item != null)
                    {
                        if (!Field.Instance.alllist[i].isTriggerWin && !Field.Instance.alllist[i].isPlayer && !Field.Instance.alllist[i].isObstacle)
                        {
                            if (Field.Instance.alllist[i].index < item.index)
                            {

                            }
                            else
                            {
                                itemsSecond.Add(Field.Instance.alllist[i]);
                            }



                        }


                    }
                }



                for (int i = 0; i < itemsSecond.Count; i++)
                {
                    itemsSecond[i].isOrdinaryToBlue = false;
                    ResetItem(itemsSecond[i]);
                    yield return new WaitForSeconds(0.1f);

                }

                itemsSecond.Clear();

            }

        }


        // 接收斜绿的信息
        public void ReceiveValueXieGree(Item item, bool isbool)
        {
            if (isbool)
            {
                StartCoroutine(ChangeXieOrdnary(item));
                StartCoroutine(ChangeXieOrdnary2(item));
            }
            else
            {
                // 点击以后没有移动
                //从绿块恢复普通块
                StartCoroutine(ChangeXieGreeToOrdnary(item));
                StartCoroutine(ChangeXieGreeToOrdnary2(item));
              
            }



        }

        // 从普通块到斜向绿块
        IEnumerator ChangeXieOrdnary(Item item)  // 斜向
        {
            items.Clear();
            int dex = 0;
            //对 alllist 排序也可以
            if (item.xieGreeState == XieGreeState.Right)  // 斜右
            {
                dex = item.pos.y;
                xieItempos = new Vector2Int((item.pos.x + dex), 0);


                for (int i = 0; i < Field.Instance.alllist.Count; i++)
                {
                    for (int j = 0; j < LevelManager.Instance.level.size.y + 1; j++) //(item.pos.x + dex)
                    {
                        if (Field.Instance.alllist[i].pos.x == (xieItempos.x - 1 * j) && Field.Instance.alllist[i].pos.y == (xieItempos.y + 1 * j) && item != null)
                        {
                            if (!Field.Instance.alllist[i].isTriggerWin && !Field.Instance.alllist[i].isPlayer && !Field.Instance.alllist[i].isObstacle)
                            {
                                if (Field.Instance.alllist[i].pos != item.pos)
                                {
                                    if (Field.Instance.alllist[i].index < item.index)
                                    {
                                        items.Add(Field.Instance.alllist[i]);
                                    }
                                    else
                                    {
                                        // itemsSecond.Add(Field.Instance.alllist[i]);
                                    }
                                }


                            }

                        }
                    }

                }

                SortBigToSmall(items);
                for (int i = 0; i < items.Count; i++)
                {
                    items[i].isOrdinaryToGreed = true;
                    ItemUIChange(items[i], Item.pathGreeOrdinary);
                    yield return new WaitForSeconds(0.1f);
                }



                items.Clear();

            }

            if (item.xieGreeState == XieGreeState.Left)  // 斜左
            {
                dex = item.pos.y;
                xieItempos = new Vector2Int((item.pos.x - dex), 0);

                for (int i = 0; i < Field.Instance.alllist.Count; i++)
                {
                    for (int j = 0; j < LevelManager.Instance.level.size.y + 1; j++)
                    {
                        if (Field.Instance.alllist[i].pos.x == (xieItempos.x + 1 * j) && Field.Instance.alllist[i].pos.y == (xieItempos.y + 1 * j) && item != null)
                        {
                            if (!Field.Instance.alllist[i].isTriggerWin && !Field.Instance.alllist[i].isPlayer && !Field.Instance.alllist[i].isObstacle)
                            {
                                if (Field.Instance.alllist[i].index < item.index)
                                {
                                    items.Add(Field.Instance.alllist[i]);
                                }
                                else
                                {
                                    // itemsSecond.Add(Field.Instance.alllist[i]);
                                }
                            }


                        }
                    }


                }


                SortBigToSmall(items);
                for (int i = 0; i < items.Count; i++)
                {
                    items[i].isOrdinaryToGreed = true;
                    ItemUIChange(items[i], Item.pathGreeOrdinary);
                    yield return new WaitForSeconds(0.1f);
                }


                items.Clear();

            }




        }


        // 从普通块到斜向绿块 2
        IEnumerator ChangeXieOrdnary2(Item item)  // 斜向
        {
            itemsSecond.Clear();
            int dex = 0;
            //对 alllist 排序也可以
            if (item.xieGreeState == XieGreeState.Right)  // 斜右
            {
                dex = item.pos.y;
                xieItempos = new Vector2Int((item.pos.x + dex), 0);


                for (int i = 0; i < Field.Instance.alllist.Count; i++)
                {
                    for (int j = 0; j < LevelManager.Instance.level.size.y + 1; j++) //(item.pos.x + dex)
                    {
                        if (Field.Instance.alllist[i].pos.x == (xieItempos.x - 1 * j) && Field.Instance.alllist[i].pos.y == (xieItempos.y + 1 * j) && item != null)
                        {

                            if (Field.Instance.alllist[i].pos != item.pos)
                            {
                                if (!Field.Instance.alllist[i].isTriggerWin && !Field.Instance.alllist[i].isPlayer && !Field.Instance.alllist[i].isObstacle)
                                {
                                    if (Field.Instance.alllist[i].index < item.index)
                                    {
                                        // items.Add(Field.Instance.alllist[i]);
                                    }
                                    else
                                    {
                                        itemsSecond.Add(Field.Instance.alllist[i]);
                                    }


                                }

                            }
                        }
                    }

                }
                for (int i = 0; i < itemsSecond.Count; i++)
                {
                    itemsSecond[i].isOrdinaryToGreed = true;
                    ItemUIChange(itemsSecond[i], Item.pathGreeOrdinary);
                    yield return new WaitForSeconds(0.1f);
                }

                itemsSecond.Clear();

            }

            if (item.xieGreeState == XieGreeState.Left)  // 斜左
            {
                dex = item.pos.y;
                xieItempos = new Vector2Int((item.pos.x - dex), 0);

                for (int i = 0; i < Field.Instance.alllist.Count; i++)
                {
                    for (int j = 0; j < LevelManager.Instance.level.size.y + 1; j++)
                    {
                        if (Field.Instance.alllist[i].pos.x == (xieItempos.x + 1 * j) && Field.Instance.alllist[i].pos.y == (xieItempos.y + 1 * j) && item != null)
                        {
                            if (!Field.Instance.alllist[i].isTriggerWin && !Field.Instance.alllist[i].isPlayer && !Field.Instance.alllist[i].isObstacle)
                            {
                                if (Field.Instance.alllist[i].index < item.index)
                                {
                                    // items.Add(Field.Instance.alllist[i]);
                                }
                                else
                                {
                                    itemsSecond.Add(Field.Instance.alllist[i]);
                                }

                            }

                        }
                    }


                }

                for (int i = 0; i < itemsSecond.Count; i++)
                {
                    itemsSecond[i].isOrdinaryToGreed = true;
                    ItemUIChange(itemsSecond[i], Item.pathGreeOrdinary);
                    yield return new WaitForSeconds(0.1f);
                }

                itemsSecond.Clear();

            }




        }


        // 点击以后没有移动
        //从绿块恢复普通块
        IEnumerator ChangeXieGreeToOrdnary(Item item)  // 斜向
        {
            items.Clear();
            int dex = 0;
            //对 alllist 排序也可以
            if (item.xieGreeState == XieGreeState.Right)  // 斜右
            {
                dex = item.pos.y;
                xieItempos = new Vector2Int((item.pos.x + dex), 0);


                for (int i = 0; i < Field.Instance.alllist.Count; i++)
                {
                    for (int j = 0; j < LevelManager.Instance.level.size.y + 1; j++) //(item.pos.x + dex)
                    {
                        if (Field.Instance.alllist[i].pos.x == (xieItempos.x - 1 * j) && Field.Instance.alllist[i].pos.y == (xieItempos.y + 1 * j) && item != null)
                        {
                            if (!Field.Instance.alllist[i].isTriggerWin && !Field.Instance.alllist[i].isPlayer && !Field.Instance.alllist[i].isObstacle)
                            {
                                if (Field.Instance.alllist[i].index < item.index)
                                {
                                    items.Add(Field.Instance.alllist[i]);
                                }
                                else
                                {
                                    // itemsSecond.Add(Field.Instance.alllist[i]);
                                }
                            }


                        }
                    }

                }

                SortBigToSmall(items);
                for (int i = 0; i < items.Count; i++)
                {
                    items[i].isOrdinaryToGreed = true;
                    ResetItem(items[i]);
                    yield return new WaitForSeconds(0.1f);
                }


                items.Clear();

            }

            if (item.xieGreeState == XieGreeState.Left)  // 斜左
            {
                dex = item.pos.y;
                xieItempos = new Vector2Int((item.pos.x - dex), 0);

                for (int i = 0; i < Field.Instance.alllist.Count; i++)
                {
                    for (int j = 0; j < LevelManager.Instance.level.size.y + 1; j++)
                    {
                        if (Field.Instance.alllist[i].pos.x == (xieItempos.x + 1 * j) && Field.Instance.alllist[i].pos.y == (xieItempos.y + 1 * j) && item != null)
                        {
                            if (!Field.Instance.alllist[i].isTriggerWin && !Field.Instance.alllist[i].isPlayer && !Field.Instance.alllist[i].isObstacle)
                            {
                                if (Field.Instance.alllist[i].index < item.index)
                                {
                                    items.Add(Field.Instance.alllist[i]);
                                }
                                else
                                {
                                    // itemsSecond.Add(Field.Instance.alllist[i]);
                                }
                            }

                        }
                    }


                }


                SortBigToSmall(items);
                for (int i = 0; i < items.Count; i++)
                {
                    items[i].isOrdinaryToGreed = true;
                    ResetItem(items[i]);
                    yield return new WaitForSeconds(0.1f);
                }

                items.Clear();

            }




        }

        // 点击以后没有移动
        //从绿块恢复普通块  2
        IEnumerator ChangeXieGreeToOrdnary2(Item item)  // 斜向
        {
            itemsSecond.Clear();
            int dex = 0;
            //对 alllist 排序也可以
            if (item.xieGreeState == XieGreeState.Right)  // 斜右
            {
                dex = item.pos.y;
                xieItempos = new Vector2Int((item.pos.x + dex), 0);


                for (int i = 0; i < Field.Instance.alllist.Count; i++)
                {
                    for (int j = 0; j < LevelManager.Instance.level.size.y + 1; j++) //(item.pos.x + dex)
                    {
                        if (Field.Instance.alllist[i].pos.x == (xieItempos.x - 1 * j) && Field.Instance.alllist[i].pos.y == (xieItempos.y + 1 * j) && item != null)
                        {
                            if (!Field.Instance.alllist[i].isTriggerWin && !Field.Instance.alllist[i].isPlayer && !Field.Instance.alllist[i].isObstacle)
                            {
                                if (Field.Instance.alllist[i].index < item.index)
                                {
                                    // items.Add(Field.Instance.alllist[i]);
                                }
                                else
                                {
                                    itemsSecond.Add(Field.Instance.alllist[i]);
                                }
                            }

                        }

                    }


                }

                for (int i = 0; i < itemsSecond.Count; i++)
                {
                    itemsSecond[i].isOrdinaryToGreed = true;
                    ResetItem(itemsSecond[i]);
                    yield return new WaitForSeconds(0.1f);
                }


                itemsSecond.Clear();

            }

            if (item.xieGreeState == XieGreeState.Left)  // 斜左
            {
                dex = item.pos.y;
                xieItempos = new Vector2Int((item.pos.x - dex), 0);

                for (int i = 0; i < Field.Instance.alllist.Count; i++)
                {
                    for (int j = 0; j < LevelManager.Instance.level.size.y + 1; j++)
                    {
                        if (Field.Instance.alllist[i].pos.x == (xieItempos.x + 1 * j) && Field.Instance.alllist[i].pos.y == (xieItempos.y + 1 * j) && item != null)
                        {
                            if (Field.Instance.alllist[i].pos != item.pos)
                            {
                                if (!Field.Instance.alllist[i].isTriggerWin && !Field.Instance.alllist[i].isPlayer && !Field.Instance.alllist[i].isObstacle)
                                {
                                    if (Field.Instance.alllist[i].index < item.index)
                                    {
                                        // items.Add(Field.Instance.alllist[i]);
                                    }
                                    else
                                    {
                                        itemsSecond.Add(Field.Instance.alllist[i]);
                                    }
                                }

                            }

                        }
                    }


                }

                for (int i = 0; i < itemsSecond.Count; i++)
                {
                    itemsSecond[i].isOrdinaryToGreed = true;
                    ResetItem(itemsSecond[i]);
                    yield return new WaitForSeconds(0.1f);
                }
                itemsSecond.Clear();

            }




        }


        // 接收四向的信息
        public void ReceiveValueFourGreen(Item item, bool isbool)
        {
            items.Clear();
            items2.Clear();
            itemsSecond.Clear();
            itemsSecond2.Clear();

            itemstemp.Clear();
            items2temp.Clear();
            itemsSecondtemp.Clear();
            itemsSecond2temp.Clear();
            StopAllCoroutines();

            if (isbool)
            {

                StartCoroutine(ChangeOrdnaryToFour(item));
                StartCoroutine(ChangeOrdnaryToFour3(item));
                StartCoroutine(ChangeOrdnaryToFour2(item));
                StartCoroutine(ChangeOrdnaryToFour4(item));

            }
            else
            {
                // 点击以后没有移动
                //从绿块恢复普通块
               
                StartCoroutine(ChangFourToOrdnary());
             

            }



        }







        // 从普通块到四向
        IEnumerator ChangeOrdnaryToFour(Item item)  // 
        {
            // left
            items.Clear();
            itemstemp.Clear();
            tagIndex = -1;



            for (int i = 0; i < Field.Instance.alllist.Count; i++)
            {
                if ((Field.Instance.alllist[i].pos.y == item.pos.y) && Field.Instance.alllist[i].pos.x != item.pos.x && item != null)
                {
                    if (Field.Instance.alllist[i].index < item.index)
                    {


                        items.Add(Field.Instance.alllist[i]);
                    }
                    else
                    {

                    }


                }
            }
            SortBigToSmall(items);

            foreach (var item1 in items)
            {
                if (item1.isObstacle || item1.isPlayer || item1.isTriggerWin)
                {
                    if (item1.index < items[0].index)
                    {
                        tagIndex = item1.index +1;

                    }
                    else if (item1.index == items[0].index)
                    {

                        tagIndex = item1.index;
                        break;
                    }
                }
            }
            for (int i = 0; i < items.Count; i++)
            {

                if (items[i].index >= tagIndex && tagIndex != -1)
                {
                    itemstemp.Add(items[i]);
                }
            }


            if (itemstemp.Count > 0)
            {
                for (int i = 0; i < itemstemp.Count; i++)
                {
                    if (itemstemp[i].isObstacle != true && itemstemp[i].isPlayer != true && itemstemp[i].isTriggerWin != true)
                    {
                        itemstemp[i].isOrdinaryToFourGreen = true;
                        ItemUIChange(itemstemp[i], Item.pathFourGreenOrdinary);
                        yield return new WaitForSeconds(0.1f);
                    }


                }

            }
            else
            {

                for (int i = 0; i < items.Count; i++)
                {
                    if (items[i].isObstacle != true && items[i].isPlayer != true && items[i].isTriggerWin != true)
                    {
                        items[i].isOrdinaryToFourGreen = true;
                        ItemUIChange(items[i], Item.pathFourGreenOrdinary);
                        yield return new WaitForSeconds(0.1f);
                    }


                }
            }

        }

        // 从普通块到四向
        IEnumerator ChangeOrdnaryToFour2(Item item)  // 
        {



            // up
            items2.Clear();
            items2temp.Clear();
            tagIndex = -1;


            //shu
            for (int i = 0; i < Field.Instance.alllist.Count; i++)
            {
                if ((Field.Instance.alllist[i].pos.x == item.pos.x) && Field.Instance.alllist[i].pos.y != item.pos.y && item != null)
                {
                    if (Field.Instance.alllist[i].index < item.index)
                    {
                        items2.Add(Field.Instance.alllist[i]);


                    }
                    else
                    {

                    }


                }
            }


            SortBigToSmall(items2);


            foreach (var item1 in items2)
            {
                // 障碍物 或者主角
                if (item1.isObstacle || item1.isPlayer || item1.isTriggerWin)
                {
                    if (item1.index < items2[0].index)
                    {
                        tagIndex = item1.index + LevelManager.Instance.level.size.x;

                    }
                    else if (item1.index == items2[0].index)
                    {

                        tagIndex = item1.index;
                       // break;
                    }

                }
            }
            for (int i = 0; i < items2.Count; i++)
            {

                if (items2[i].index >= tagIndex && tagIndex != -1)
                {
                    items2temp.Add(items2[i]);
                }
            }

            if (items2temp.Count > 0)
            {

                for (int i = 0; i < items2temp.Count; i++)
                {
                    if (items2temp[i].isObstacle != true && items2temp[i].isPlayer != true && items2temp[i].isTriggerWin != true)
                    {
                        items2temp[i].isOrdinaryToFourGreen = true;
                        ItemUIChange(items2temp[i], Item.pathFourGreenOrdinary);
                        yield return new WaitForSeconds(0.1f);
                    }


                }
            }
            else
            {

                for (int i = 0; i < items2.Count; i++)
                {
                    if (items2[i].isObstacle != true && items2[i].isPlayer != true && items2[i].isTriggerWin != true)
                    {
                        items2[i].isOrdinaryToFourGreen = true;
                        ItemUIChange(items2[i], Item.pathFourGreenOrdinary);
                        yield return new WaitForSeconds(0.1f);
                    }


                }
            }







        }

        IEnumerator ChangeOrdnaryToFour3(Item item)  // 
        {
            // right
            itemsSecond.Clear();
            itemsSecondtemp.Clear();
            tagIndex = -1;

            //横
            for (int i = 0; i < Field.Instance.alllist.Count; i++)
            {
                if ((Field.Instance.alllist[i].pos.y == item.pos.y) && Field.Instance.alllist[i].pos.x != item.pos.x && item != null)
                {
                    if (Field.Instance.alllist[i].index < item.index)
                    {

                    }
                    else
                    {
                        itemsSecond.Add(Field.Instance.alllist[i]);
                    }


                }
            }
            // SortBigToSmall(itemsSecond);
            foreach (var item1 in itemsSecond)
            {
                if (item1.isObstacle || item1.isPlayer || item1.isTriggerWin)
                {
                    if (item1.index > itemsSecond[0].index)
                    {
                        tagIndex = item1.index - 1;


                    }
                    else if (item1.index == itemsSecond[0].index)
                    {
                        tagIndex = item1.index;
                       // break;
                    }
                }
            }

            for (int i = 0; i < itemsSecond.Count; i++)
            {

                if (itemsSecond[i].index <= tagIndex && tagIndex != -1)
                {
                    itemsSecondtemp.Add(itemsSecond[i]);
                }
            }
            if (itemsSecondtemp.Count > 0)
            {
                for (int i = 0; i < itemsSecondtemp.Count; i++)
                {
                    if (itemsSecondtemp[i].isObstacle != true && itemsSecondtemp[i].isPlayer != true && itemsSecondtemp[i].isTriggerWin != true)
                    {
                        itemsSecondtemp[i].isOrdinaryToFourGreen = true;
                        ItemUIChange(itemsSecondtemp[i], Item.pathFourGreenOrdinary);
                        yield return new WaitForSeconds(0.1f);
                    }


                }
            }
            else
            {
                for (int i = 0; i < itemsSecond.Count; i++)
                {
                    if (itemsSecond[i].isObstacle != true && itemsSecond[i].isPlayer != true && itemsSecond[i].isTriggerWin != true)
                    {
                        itemsSecond[i].isOrdinaryToFourGreen = true;
                        ItemUIChange(itemsSecond[i], Item.pathFourGreenOrdinary);
                        yield return new WaitForSeconds(0.1f);
                    }


                }
            }


  

        }
        IEnumerator ChangeOrdnaryToFour4(Item item)  // 
        {



            itemsSecond2.Clear();
            itemsSecond2temp.Clear();
            tagIndex = -1;

            for (int i = 0; i < Field.Instance.alllist.Count; i++)
            {
                if ((Field.Instance.alllist[i].pos.x == item.pos.x) && Field.Instance.alllist[i].pos.y != item.pos.y && item != null)
                {
                    if (Field.Instance.alllist[i].index < item.index)
                    {

                    }
                    else
                    {
                        itemsSecond2.Add(Field.Instance.alllist[i]);
                    }
                }
            }


            foreach (var item1 in itemsSecond2)
            {
                if (item1.isObstacle || item1.isPlayer || item1.isTriggerWin)
                {
                    if (item1.index < itemsSecond2[0].index)
                    {
                        tagIndex = item1.index - LevelManager.Instance.level.size.x;


                    }
                    else if (item1.index == itemsSecond2[0].index)
                    {
                        tagIndex = item1.index;
                        break;
                    }
                }
            }



            for (int i = 0; i < itemsSecond2.Count; i++)
            {

                if (itemsSecond2[i].index <= tagIndex && tagIndex != -1)
                {
                    Debug.Log(itemsSecond2[i]);
                    itemsSecond2temp.Add(itemsSecond2[i]);
                }
            }
            if (itemsSecond2temp.Count > 0)
            {
                for (int i = 0; i < itemsSecond2temp.Count; i++)
                {
                    if (itemsSecond2temp[i].isObstacle != true && itemsSecond2temp[i].isPlayer != true && itemsSecond2temp[i].isTriggerWin != true)
                    {
                        itemsSecond2temp[i].isOrdinaryToFourGreen = true;
                        ItemUIChange(itemsSecond2temp[i], Item.pathFourGreenOrdinary);
                        yield return new WaitForSeconds(0.1f);
                    }


                }
            }
            else
            {
                for (int i = 0; i < itemsSecond2.Count; i++)
                {
                    if (itemsSecond2[i].isObstacle != true && itemsSecond2[i].isPlayer != true && itemsSecond2[i].isTriggerWin != true)
                    {
                        itemsSecond2[i].isOrdinaryToFourGreen = true;
                        ItemUIChange(itemsSecond2[i], Item.pathFourGreenOrdinary);
                        yield return new WaitForSeconds(0.1f);
                    }


                }

            }


        }

        // 四向变普通
        IEnumerator ChangFourToOrdnary()
        {
            for (int i = 0; i < Field.Instance.alllist.Count; i++)
            {
                if (Field.Instance.alllist[i].isObstacle != true && Field.Instance.alllist[i].isPlayer != true && Field.Instance.alllist[i].isTriggerWin != true)
                {
                    if (Field.Instance.alllist[i].isOrdinaryToFourGreen == true)
                    {
                        Field.Instance.alllist[i].isOrdinaryToFourGreen = false;
                        ResetItem(Field.Instance.alllist[i]);
                        yield return new WaitForSeconds(0.1f);
                    }
   
                }

                if (i == Field.Instance.alllist.Count)
                {
                    yield break;

                }
            }
        }

       

        // 正序排序 items 小到大
        static void SelectSort(List<Item> itemList)

        {

            for (int i = 0; i < itemList.Count - 1; i++)

            {

                int min = itemList[i].index;

                int minIndex = i;//最小值所在索引

                for (int j = i + 1; j < itemList.Count; j++)

                {

                    if (itemList[j].index < min)

                    {

                        min = itemList[j].index;

                        minIndex = j;

                    }

                }

                if (minIndex != i)

                {

                    Item temp = itemList[i];

                    itemList[i] = itemList[minIndex];

                    itemList[minIndex] = temp;

                }

            }

        }

        // 倒序排序 items 大到小
        static void SortBigToSmall(List<Item> itemList)

        {

            for (int i = 0; i < itemList.Count - 1; i++)

            {

                int max = itemList[i].index;

                int maxIndex = i;//最da值所在索引

                for (int j = i + 1; j < itemList.Count; j++)

                {

                    if (itemList[j].index > max)

                    {

                        max = itemList[j].index;

                        maxIndex = j;

                    }

                }

                if (maxIndex != i)

                {

                    Item temp = itemList[i];

                    itemList[i] = itemList[maxIndex];

                    itemList[maxIndex] = temp;

                }

            }

        }


    }



}

