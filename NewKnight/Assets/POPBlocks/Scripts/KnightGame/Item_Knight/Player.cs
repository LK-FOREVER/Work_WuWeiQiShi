

using POPBlocks.Scripts.LevelHandle;
using UnityEngine;
using DG.Tweening;
using System.Collections.Generic;
using UnityEngine.EventSystems;

namespace POPBlocks.Scripts.Items
{
    public static class GlobalState
    {
        // 玩家移动时，限制上下左右地块的点击
        public static bool AllowOnMouseDown = false;
    }

    public class Player : Item
    {
        public Item obstacleItem; // 障碍物
        public Item targetitme;  // 胜利的目标点
        public Vector3 targrtPos;
        public Vector2Int tempPos;
        private bool isFristCreateOrdinary = true;

        //第一次点击player，进入选中状态，不移动，只展示移动方向；第二次点击player才移动
        private bool isFirstClickPlayer = true;//是否是第一次点击该player

        private GameUI gameUI;
        public OrdinaryItem Ordinary;
        private List<Item> itemsHengShu = new List<Item>();
        private int Index;
        private int tagIndex = -1;
        private Item ItemTemp;
        private int min;  // item.index 最小值
        private int minIndex; // item.index 最小值 的下标
        private Animator playerAnimator;
        private bool isgetPog = false;

        public bool isSelected = false;//该player是否被选中

        private SpriteRenderer spriteRenderer;

        public override void OnEnable()
        {
            ChangeLeftItem.ValueChangedleft += ReceiveValueleft;
            ChangeDownItem.ValueChangedDown += ReceiveValueDown;
            ChangeUpItem.ValueChangedUp += ReceiveValueUp;
            ChangeRightItem.ValueChangedRight += ReceiveValueRight;
            ChangeCricleItem.ValueChangedCircle += ReceiveValueCircle;
            WinItem.OnHideArrows += HideArrow;
        }

        public override void OnDisable()
        {
            ChangeLeftItem.ValueChangedleft -= ReceiveValueleft;
            ChangeDownItem.ValueChangedDown -= ReceiveValueDown;
            ChangeUpItem.ValueChangedUp -= ReceiveValueUp;
            ChangeRightItem.ValueChangedRight -= ReceiveValueRight;
            ChangeCricleItem.ValueChangedCircle -= ReceiveValueCircle;
            WinItem.OnHideArrows -= HideArrow;
        }

        private void Start()
        {
            SetLayer(29);
            playerAnimator = transform.GetChild(0).GetChild(0).GetComponent<Animator>();
            spriteRenderer = transform.GetChild(1).GetComponent<SpriteRenderer>();
            gameUI = FindObjectOfType<GameUI>();
        }
        private void OnMouseDown()
        {
            transform.GetChild(1).gameObject.SetActive(true);
            if (GameManager.Instance.isSelectNoviceGuide && GameManager.Instance.isNoviceGuideStep4)
            {
                return;
            }

            if (isFirstClickPlayer)
            {
                isSelected = false;

                // 取消所有玩家的选中状态
                DeselectAllPlayers();

                // 切换当前玩家的选中状态
                ToggleSelection();

                if (gameUI.CheckIsShowArrow())
                {
                    HideArrow();
                }

                //第一次点击玩家，先展示下一步的移动方向
                if (this.playerDrictionState == PlayerDrictionState.UP)
                {
                    gameUI.ShowOrHideArrow("up", true);
                }
                if (this.playerDrictionState == PlayerDrictionState.Down)
                {
                    gameUI.ShowOrHideArrow("down", true);
                }
                if (this.playerDrictionState == PlayerDrictionState.Left)
                {
                    gameUI.ShowOrHideArrow("left", true);
                }
                if (this.playerDrictionState == PlayerDrictionState.Right)
                {
                    gameUI.ShowOrHideArrow("right", true);
                }

                isFirstClickPlayer = false;
                if (GameManager.Instance.isSelectNoviceGuide)
                {
                    GameManager.Instance.currentNoviceGuideStep = 3;
                    GameManager.Instance.isNoviceGuideStep4 = true;
                }
            }
            else
            {
                //第二次点击玩家，玩家开始移动
                //Debug.Log(this.pos + "@" + this.index);
                //现在原先的位置生成普通块
                CreatOrdinaryItem();
                // 先判断有没有障碍物
                playerAnimator.SetBool("IsMove", true);
                itemsHengShu.Clear();

                //哪个主角被选择移动
                this.isPlayerSelect = true;
                spriteRenderer.color = new Color(1f, 1f, 1f, 1f);
                transform.GetChild(1).gameObject.SetActive(false);
                // 鼠标点击  获取移动的目标点
                targrtPos = GetTarPos();
                if (this.isPlayer)
                {
                    GlobalState.AllowOnMouseDown = true;
                    this.transform.DOMove(targrtPos, 1).OnComplete(() =>
                    {
                        ResetPlayerBoxCollider();
                        DeselectAllPlayers();
                        HideArrow();
                        GlobalState.AllowOnMouseDown = false;
                        isFirstClickPlayer = true;

                        this.isPlayerSelect = false;
                        playerAnimator.SetBool("IsMove", false);
                        // transform.GetChild(1).gameObject.SetActive(true);
                    });
                }
            }
        }

        /// <summary>
        /// 获取移动目的地    
        /// </summary>
        public Vector3 GetTarPos()
        {
            // 分上下左右     判断是 pos
            isgetPog = false;
            if (playerDrictionState == PlayerDrictionState.UP)
            {
                foreach (Item item in Field.Instance.alllist)
                {
                    // 同一列 不同位置  index 比主角 小的
                    if (item.pos.x == this.pos.x && item.pos.y != this.pos.y && item.index < this.index && item != null)
                    {
                        itemsHengShu.Add(item);
                    }
                }

                //排序 list
                SelectSort(itemsHengShu);
                try
                {
                    Index = (this.index - itemsHengShu[0].index);
                }
                catch { }

                if (Index > 0)
                {
                    foreach (var item in itemsHengShu)
                    {
                        // 障碍物 或者主角
                        if (item.isObstacle || item.isPlayer)
                        {
                            try
                            {
                                if (item.index >= itemsHengShu[0].index)
                                {
                                    tagIndex = item.index + LevelManager.Instance.level.size.x;
                                }
                            }
                            catch
                            {

                            }
                        }
                    }

                    // 倒序 但break  碰到第一个就跳出
                    //for (int i = itemsHengShu.Count - 1; i >= 0; i--)
                    //{
                    //    // 障碍物 或者主角
                    //    if (itemsHengShu[i].isObstacle || itemsHengShu[i].isPlayer)
                    //    {
                    //        if (itemsHengShu[i].index >= itemsHengShu[0].index)
                    //        {
                    //            tagIndex = itemsHengShu[i].index + LevelManager.Instance.level.size.x;
                    //            break;
                    //        }
                    //    }
                    //}


                    foreach (var item in itemsHengShu)
                    {

                        if (tagIndex == this.index)
                        {
                            targrtPos = this.V3pos;
                            isgetPog = true;
                            break;
                        }

                        if (item.index == tagIndex)
                        {
                            targrtPos = item.V3pos;
                            isgetPog = true;

                            this.index = item.index;
                            this.pos = item.pos;
                            this.V3pos = item.V3pos;

                            Debug.Log(item.index + ":" + item.pos);
                        }

                    }

                    if (isgetPog == false)
                    {
                        try
                        {
                            targrtPos = itemsHengShu[0].V3pos;
                            this.index = itemsHengShu[0].index;
                            this.pos = itemsHengShu[0].pos;
                            this.V3pos = itemsHengShu[0].V3pos;
                        }
                        catch
                        {

                        }
                    }
                }
            }

            if (playerDrictionState == PlayerDrictionState.Down)
            {
                foreach (Item item in Field.Instance.alllist)
                {
                    // 同一列 不同位置  index 比主角 大的
                    if (item.pos.x == this.pos.x && item.pos.y != this.pos.y && item.index > this.index && item != null)
                    {
                        itemsHengShu.Add(item);
                    }
                }

                //排序 list
                SelectSort(itemsHengShu);
                try
                {
                    Index = (this.index - itemsHengShu[0].index);
                }
                catch
                {

                }

                if (Index < 0)
                {
                    foreach (var item in itemsHengShu)
                    {
                        if (item.isObstacle || item.isPlayer)
                        {
                            if (item.index <= itemsHengShu[itemsHengShu.Count - 1].index)
                            {
                                tagIndex = item.index - LevelManager.Instance.level.size.x;
                                break; // 碰到第一个跳出
                            }
                        }
                    }

                    foreach (var item in itemsHengShu)
                    {
                        if (tagIndex == this.index)
                        {
                            targrtPos = this.V3pos;
                            isgetPog = true;
                            break;
                        }

                        if (item.index == tagIndex)
                        {
                            targrtPos = item.V3pos;
                            isgetPog = true;
                            this.index = item.index;
                            this.pos = item.pos;
                            this.V3pos = item.V3pos;
                        }
                    }

                    if (isgetPog == false)
                    {
                        try
                        {
                            //之前这里报索引异常，没仔细查看什么原因
                            targrtPos = itemsHengShu[itemsHengShu.Count - 1].V3pos;
                            this.index = itemsHengShu[itemsHengShu.Count - 1].index;
                            this.pos = itemsHengShu[itemsHengShu.Count - 1].pos;
                            this.V3pos = itemsHengShu[itemsHengShu.Count - 1].V3pos;
                        }
                        catch
                        {

                        }
                    }
                }
            }

            if (playerDrictionState == PlayerDrictionState.Left)
            {
                foreach (Item item in Field.Instance.alllist)
                {
                    // 同一行  不是同一个位置   index 比主角小
                    if (item.pos.y == this.pos.y && item.pos.x != this.pos.x && item.index < this.index && item != null)
                    {
                        itemsHengShu.Add(item);
                    }
                }

                //排序 list
                SelectSort(itemsHengShu);
                try
                {
                    if (itemsHengShu[0])
                    {
                        Index = (this.index - itemsHengShu[0].index);
                    }
                }
                catch { }

                //判断player相邻的是空白区域，如果有地块，则haveBlankSpace（是否有空白）表示false，说明player相邻的不是空白区域
                //haveBlankSpace（是否有空白）表示true，说明player相邻的是空白区域
                bool haveBlankSpace = false;

                if (Index > 0)
                {
                    foreach (var item in itemsHengShu)
                    {
                        if (item.index != this.index - 1)
                        {
                            haveBlankSpace = true;
                        }
                        else
                        {
                            haveBlankSpace = false;
                        }
                    }

                    foreach (var item in itemsHengShu)
                    {
                        if (item.isObstacle || item.isPlayer)
                        {
                            try
                            {
                                if (item.index >= itemsHengShu[0].index)
                                {
                                    tagIndex = item.index + 1;
                                    // break;
                                }
                            }
                            catch
                            {

                            }
                        }
                    }

                    if (haveBlankSpace)
                    {
                        tagIndex = this.index;
                    }

                    foreach (var item in itemsHengShu)
                    {
                        if (tagIndex == this.index)
                        {
                            targrtPos = this.V3pos;
                            isgetPog = true;
                            break;
                        }


                        if (item.index == tagIndex)
                        {
                            targrtPos = item.V3pos;
                            isgetPog = true;
                            this.index = item.index;
                            this.pos = item.pos;
                            this.V3pos = item.V3pos;
                        }

                    }

                    if (isgetPog == false)
                    {
                        try
                        {
                            targrtPos = itemsHengShu[0].V3pos;
                            this.index = itemsHengShu[0].index;
                            this.pos = itemsHengShu[0].pos;
                            this.V3pos = itemsHengShu[0].V3pos;
                        }
                        catch
                        {

                        }
                    }
                }
            }

            if (playerDrictionState == PlayerDrictionState.Right)
            {
                foreach (Item item in Field.Instance.alllist)
                {
                    // 同一行  不是同一个位置   index 比主角大
                    if (item.pos.y == this.pos.y && item.pos.x != this.pos.x && item.index > this.index && item != null)
                    {

                        itemsHengShu.Add(item);
                    }
                }

                //排序 list
                SelectSort(itemsHengShu);
                try
                {
                    Index = (this.index - itemsHengShu[0].index);
                }
                catch { }

                if (Index < 0)
                {
                    foreach (var item in itemsHengShu)
                    {
                        if (item.isObstacle || item.isPlayer)
                        {
                            try
                            {
                                if (item.index >= itemsHengShu[0].index)
                                {
                                    tagIndex = item.index - 1;
                                    break;
                                }
                            }
                            catch
                            {

                            }
                        }
                    }

                    foreach (var item in itemsHengShu)
                    {
                        if (tagIndex == this.index)
                        {
                            targrtPos = this.V3pos;
                            isgetPog = true;
                            break;
                        }

                        if (item.index == tagIndex)
                        {
                            targrtPos = item.V3pos;
                            isgetPog = true;
                            this.index = item.index;
                            this.pos = item.pos;
                            this.V3pos = item.V3pos;
                        }
                    }

                    if (isgetPog == false)
                    {
                        targrtPos = itemsHengShu[itemsHengShu.Count - 1].V3pos;
                        this.index = itemsHengShu[itemsHengShu.Count - 1].index;
                        this.pos = itemsHengShu[itemsHengShu.Count - 1].pos;
                        this.V3pos = itemsHengShu[itemsHengShu.Count - 1].V3pos;
                    }
                }
            }

            tagIndex = -1;
            itemsHengShu.Clear();
            return targrtPos;
        }

        /// <summary>
        /// 获取移动方向
        /// </summary>
        public void GetDriection()
        {
        }

        //生成普通地块
        public void CreatOrdinaryItem()
        {
            if (Ordinary != null && isFristCreateOrdinary)
            {
                //没次场景切换 都要重新赋值 isFristCreateOrdinary
                isFristCreateOrdinary = false;
                var obj = Instantiate<OrdinaryItem>(Ordinary, this.V3pos, Quaternion.identity);

                obj.isTriggerExplode = true;
                obj.index = this.index;
                obj.pos = this.pos;
                obj.V3pos = this.V3pos;
                Field.Instance.alllist.Add(obj);
            }
        }


        /// 碰到 left 传消息
        public void ReceiveValueleft(GameObject obj)
        {
            if (obj.GetComponent<Player>().playerDrictionState == PlayerDrictionState.Right)
            {
                if (obj.transform.GetChild(0).GetChild(0).localRotation.y != 0)
                {
                    obj.transform.GetChild(0).GetChild(0).localRotation = Quaternion.Euler(0, 0, 0);
                }
                else
                {
                    obj.transform.GetChild(0).GetChild(0).localRotation = Quaternion.Euler(0, 180, 0);
                }
            }
            obj.GetComponent<Player>().playerDrictionState = PlayerDrictionState.Left;
            //obj.transform.GetChild(0).GetChild(0).localRotation = new Quaternion(0, 0, 0, 1);
        }

        /// 碰到 left 传消息
        public void ReceiveValueDown(GameObject obj)
        {
            if (obj.GetComponent<Player>().playerDrictionState == PlayerDrictionState.Right)
            {
                if (obj.transform.GetChild(0).GetChild(0).localRotation.y != 0)
                {
                    obj.transform.GetChild(0).GetChild(0).localRotation = Quaternion.Euler(0, 0, 0);
                }
                else
                {
                    obj.transform.GetChild(0).GetChild(0).localRotation = Quaternion.Euler(0, 180, 0);
                }
            }
            obj.GetComponent<Player>().playerDrictionState = PlayerDrictionState.Down;
        }

        public void ReceiveValueUp(GameObject obj)
        {
            if (obj.GetComponent<Player>().playerDrictionState == PlayerDrictionState.Right)
            {
                if (obj.transform.GetChild(0).GetChild(0).localRotation.y != 0)
                {
                    obj.transform.GetChild(0).GetChild(0).localRotation = Quaternion.Euler(0, 0, 0);
                }
                else
                {
                    obj.transform.GetChild(0).GetChild(0).localRotation = Quaternion.Euler(0, 180, 0);
                }
            }
            obj.GetComponent<Player>().playerDrictionState = PlayerDrictionState.UP;
        }

        public void ReceiveValueRight(GameObject obj)
        {
            if (obj.GetComponent<Player>().playerDrictionState != PlayerDrictionState.Right)
            {
                if (obj.transform.GetChild(0).GetChild(0).localRotation.y != 0)
                {
                    obj.transform.GetChild(0).GetChild(0).localRotation = Quaternion.Euler(0, 0, 0);
                }
                else
                {
                    obj.transform.GetChild(0).GetChild(0).localRotation = Quaternion.Euler(0, 180, 0);
                }
                obj.GetComponent<Player>().playerDrictionState = PlayerDrictionState.Right;
            }
        }

        public void ReceiveValueCircle(GameObject obj)
        {
            if (this.isPlayerSelect)
            {
                if (obj.GetComponent<Player>().playerDrictionState == PlayerDrictionState.Right)
                {
                    if (obj.transform.GetChild(0).GetChild(0).localRotation.y != 0)
                    {
                        obj.transform.GetChild(0).GetChild(0).localRotation = Quaternion.Euler(0, 0, 0);
                    }
                    else
                    {
                        obj.transform.GetChild(0).GetChild(0).localRotation = Quaternion.Euler(0, 180, 0);
                    }
                    obj.GetComponent<Player>().playerDrictionState = PlayerDrictionState.Down;
                    return;
                }
                else if (obj.GetComponent<Player>().playerDrictionState == PlayerDrictionState.Down)
                {
                    obj.GetComponent<Player>().playerDrictionState = PlayerDrictionState.Left;
                    obj.transform.GetChild(0).GetChild(0).localRotation = new Quaternion(0, 0, 0, 1);
                    return;
                }
                else if (obj.GetComponent<Player>().playerDrictionState == PlayerDrictionState.Left)
                {
                    obj.GetComponent<Player>().playerDrictionState = PlayerDrictionState.UP;
                    return;
                }
                else
                {
                    if (obj.transform.GetChild(0).GetChild(0).localRotation.y != 0)
                    {
                        obj.transform.GetChild(0).GetChild(0).localRotation = Quaternion.Euler(0, 0, 0);
                    }
                    else
                    {
                        obj.transform.GetChild(0).GetChild(0).localRotation = Quaternion.Euler(0, 180, 0);
                    }
                    obj.GetComponent<Player>().playerDrictionState = PlayerDrictionState.Right;
                    return;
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

        public void HideArrow()
        {
            gameUI.ShowOrHideArrow("up", false);
            gameUI.ShowOrHideArrow("down", false);
            gameUI.ShowOrHideArrow("left", false);
            gameUI.ShowOrHideArrow("right", false);
        }

        // 切换选中状态
        public void ToggleSelection()
        {
            isSelected = !isSelected;

            // 根据isSelected状态更新角色的外观或行为
            UpdateSelectionVisuals();
        }

        // 更新角色外观或行为
        private void UpdateSelectionVisuals()
        {
            // 可以改变角色的颜色、边框、精灵等
            // 这里是改变颜色：
            if (isSelected)
            {
                spriteRenderer.color = new Color(1f, 0.5f, 0f, 1f);
                //glowMaterial.SetColor("_OutlineColor", glowColor * glowIntensity);
            }
            else
            {
                spriteRenderer.color = new Color(1f, 1f, 1f, 1f);
                //glowMaterial.SetColor("_OutlineColor", defaultColor);
            }
        }

        // 取消所有玩家选中状态
        private void DeselectAllPlayers()
        {
            Player[] allPlayers = FindObjectsOfType<Player>();
            foreach (Player player in allPlayers)
            {
                if (player != this) // 确保不取消自身的选中状态
                {
                    player.isSelected = false;
                    player.isFirstClickPlayer = true;
                    player.UpdateSelectionVisuals();
                }
            }
        }

        //重置玩家的BoxCollider大小
        public void ResetPlayerBoxCollider()
        {
            // 获取所有挂载了该脚本的物体
            List<GameObject> objectsWithScript = FindObjectsWithScriptType(this.GetType());

            // 打印结果
            foreach (GameObject obj in objectsWithScript)
            {
                BoxCollider2D boxCollider2D = obj.transform.GetComponent<BoxCollider2D>();
                if (boxCollider2D != null)
                {
                    boxCollider2D.size = new Vector2(1.05f, boxCollider2D.size.y - 0.00002f);
                }
            }
        }

        // 查找场景中所有挂载了指定脚本类型的物体
        List<GameObject> FindObjectsWithScriptType(System.Type scriptType)
        {
            List<GameObject> objects = new List<GameObject>();

            // 获取所有组件实例
            Component[] components = FindObjectsOfType<Component>();

            // 遍历所有组件，检查是否匹配指定的脚本类型
            foreach (Component comp in components)
            {
                if (comp.GetType() == scriptType)
                {
                    objects.Add(comp.gameObject);
                }
            }

            return objects;
        }
    }
}

