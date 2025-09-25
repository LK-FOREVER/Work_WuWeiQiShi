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
using POPBlocks.Scripts.Effects;
using POPBlocks.Scripts.Items;

using POPBlocks.Scripts.Pool;
using POPBlocks.Scripts.Utils;
using UnityEngine;
using UnityEngine.Rendering;
using Random = UnityEngine.Random;

namespace POPBlocks.Scripts.LevelHandle
{
    public class Field : MonoBehaviour
    {
        public static Field Instance;
        public Vector2Int size;
        public Square[] squares;
        public Item[] items;

        public Transform fieldPivot;
        public GameObject squarePrefab;
        [SerializeField] public Rect worldRect;
        private Vector2 sqSize;
        public float[] speedColumns;
        readonly Vector2Int[] around = {new Vector2Int(-1, 0), new Vector2Int(1, 0), new Vector2Int(0, -1), new Vector2Int(0, 1)};
        private Level level;
        public List<TargetSprite> targets = new List<TargetSprite>();
        public GameObject outline3;
        public GameObject outline2;
        public GameObject outline1;
        private bool ai;
        private int num = 0;
        //所有的
        public List<Item> alllist = new List<Item>();

        //  带win
        public List<Item> Winlist = new List<Item>();
        //public bool AI
        //{
        //    set
        //    {
        //        ai = value;
        //        if (ai) aiCoroutine = StartCoroutine(AIPlay(0.5f));
        //        else if (aiCoroutine != null) StopCoroutine(aiCoroutine);
        //    }
        //    get => ai;
        //}
        private Coroutine aiCoroutine;

        private void Awake()
        {
            if (Instance == null)
                Instance = this;
            else if (Instance != this)
                Destroy(gameObject);
            cameraHandler = Camera.main.GetComponent<CameraHandler>();
        }

        // Start is called before the first frame update
        public void LoadLevel(Level level)
        {
            this.level = level;
            size = level.size;
            blockColumn = new GameObject[size.x];
            speedColumns = new float[size.x];
            GenField();
            transform.position = transform.position + (fieldPivot.transform.position - (Vector3) GetCenter());
            //GenItems(false);
            PreCreateItems();
            LevelManager.Instance.GameState = GameState.Prepare;
        }

        //prevent to generate big matches sequences

        private void PreCreateItems()
        {
            for (int x = 0; x < size.x; x++)
            {
                int verticalIndex = 0;
                for (int y = size.y - 1; y >= 0; y--)
                {
                    var index = y * size.x + x;
                    var block = level.Blocks[y * size.x + x];
                    if (block.type == BlocksTypes.Item)
                    {
                        var item = CreateItem(block.prefab.name, index, new Vector2Int(x, y), false, verticalIndex);
                        item.Color = block.color;
                        item.Rotate(block.rotate ? Quaternion.Euler(0, 0, -90) : Quaternion.identity);
                        item.premadeFromEditor = true;
                        if (item.layeredBlock != null)
                        {
                            item.layeredBlock.SetColor(item.Color);
                            item.layeredBlock.ChangeLayer(block.layer);
                        }
                        verticalIndex++;
                    }

                }
            }

            foreach (var item in items.WhereNotNull())
            {
                for (int y = item.pos.y - 1; y >= 0; y--)
                {
                    var item1 = GetItem(item.pos.x, y);
                    if (item1 != null && (item1.fixedPosition ) && !item.premadeFromEditor)
                    {
                        item.PutBackIntoPool();
                        break;
                    }
                }
            }

            for (int i = 0; i < items.Length; i++)
            {
                if (items[i] != null && !items[i].gameObject.activeSelf)
                    items[i] = null;
            }

            // items[15].GetComponent<ItemDebug>().SetIngredientBig();
            // CreateOverlapItem(items[10]);
            // items[15].GetComponent<ItemTypeChanger>().SetBallItem();
            // items[15].Color = 6;
            // items[15].GetComponent<ItemTypeChanger>().SetType("Aquarium");
            // items[15].GetComponent<ItemTypeChanger>().SetType("JellySpreading");
        }


        private void GenField()
        {
            squares = new Square[size.x * size.y];
            items = new Item[size.x * size.y];
            for (int y = 0; y < size.y; y++)
            {
                for (int x = 0; x < size.x; x++)
                {
                    CreateSquare(x, y);
                }
            }
        }

        public List<Item> GenItems(bool fall = true)
        {
            List<Item> newItems = new List<Item>();
            for (int x = 0; x < size.x; x++)
            {
                // if(blockColumn[x] && blockColumn[x].activeSelf) continue;;
                int verticalIndex = 0;
                for (int y = GetBottomEmptySquare(x); y >= 0; y--)
                {
                    var index = y * size.x + x;
                    var indexBelow = y + 1 * size.x + x;
                    if (items[index] == null)
                    {
                        var item = CreateItem("Item", index, new Vector2Int(x, y), fall, verticalIndex);
                        newItems.Add(item);
                        verticalIndex++;
                    }
                }
            }

            return newItems;
        }

        int GetBottomEmptySquare(int x)
        {
            for (int y = 0; y < size.y; y++)
            {
                var index = y * size.x + x;
                if (items[index] != null && !items[index].canFallThrough) return y - 1;
            }

            return size.y - 1;
        }

        public bool IsBottom(Vector2Int pos, Vector2Int size)
        {
            bool isBottom = false;
            for (int x = pos.x; x < size.x + pos.x; x++)
            {
                for (int y = pos.y; y < size.y + pos.y; y++)
                {
                    isBottom = squares.First(i => i.pos == new Vector2Int(x, y)).bottom;
                }
            }

            return isBottom;
        }

        public void FillItemsArray(Item item, int x, int y, Vector2Int itemSize, bool destroyItems = true)
        {
            int i = 0;
            for (int iX = 0; iX < itemSize.x; iX++)
            {
                for (int iY = 0; iY < itemSize.y; iY++)
                {
                    var expandedPos = new Vector2Int(x + iX, y + iY);
                    if (expandedPos.x < size.x && expandedPos.y < size.y)
                    {
                        var index0 = expandedPos.y * size.x + expandedPos.x;
                        var itemToDelete = items[index0];
                        if (itemToDelete != null && destroyItems) ObjectPooler.Instance.PutBack(itemToDelete.gameObject);
                        items[index0] = item;
                    }

                    i++;
                }
            }
        }

        private void FallItems()
        {
            items.Where(i => !(i is null) && i.falling).ForEachY(i => i.MoveTo());
        }

        public void CleanupItems()
        {
            for (int i = 0; i < items.Length; i++)
            {
                if (items[i] != null)
                {
                    items[i].activated = false;
                }
            }
        }

        public GameObject[] blockColumn;
        public CameraHandler cameraHandler;

        public void PrepareFallItems()
        {
            for (var index = 0; index < speedColumns.Length; index++) speedColumns[index] = Random.Range(LevelManager.Instance.speed, LevelManager.Instance.speed + 5f);

            for (int x = 0; x < size.x; x++)
            {
                for (int y = size.y - 1; y >= 0; y--)
                {
                    // if (blockColumn[x] && blockColumn[x].activeSelf) continue;
                    var item = items[y * size.x + x];
                    if (item != null && item.pos.x == x && item.pos.y == y && !item.fixedPosition)
                    {
                        if (!item.falling) item.CheckBelow(x, y);
                        else break;
                    }
                }
            }
        }


        private void CreateSquare(int x, int y)
        {
            var square = Instantiate(squarePrefab.GetComponent<Square>(), transform);
            square.name = "Square_" + x + "_" + y;
            square.transform.localPosition = SetSquarePosition(x, y, square.size );
            square.pos = new Vector2Int(x, y);
            sqSize = square.size ;
            squares[y * size.x + x] = square;
            square.type = level.Blocks[y * size.x + x].type;

            square.AdjustOffset();
        }

        // 生成 棋子
        private Item CreateItem(string name, int index, Vector2Int pos, bool fall, int verticalIndex)
        {
            Square square = squares[index];
            if (!square.CanMoveIn()) return null;
            var pooledObject = GetPooledObject(name);
            var item = pooledObject.GetComponent<Item>();
            FillItemsArray(item, pos.x, pos.y, item.size);
            var targetPosition = Square.GetWorldPosition(square, item);
            item.transform.position = targetPosition;
            item.V3pos = item.transform.position;
            item.index = index;
            item.pos = pos;
        
            item.SetLayer(20 - pos.y, item.sortingGroup.sortingLayerName);
            if (fall)
            {
                var position = item.transform.position;
                position = new Vector2(position.x, worldRect.yMax * 1.08f + verticalIndex * square.size.y );
                item.transform.position = position;
                item.MoveTo();
            }

            if (item.isNewGame)
            {
                alllist.Add(item);
            }
            // liu 生成的item 如果 是目标点放在 目标集合中
            if (item.isTriggerWin)
            { 
                Winlist.Add(item);
            }
            return item;
        }

        private GameObject GetPooledObject(string name)
        {
            var pooledObject = ObjectPooler.Instance.GetPooledObject(name);
            if (pooledObject == null)
            {
                Debug.LogError(name + " not found in pool");
                return pooledObject;
            }

            return pooledObject;
        }

        public int GetIndex(Item item) => item.pos.y * size.x + item.pos.x;

        public Item CreateItem(string prefabName, int index, Vector2Int pos)
        {
            return CreateItem(prefabName, index, pos, false, 0);
        }

        Vector3 SetSquarePosition(int x, int y, Vector2 squareSize)
        {
            var halfX = size.x / 2f;
            var halfY = size.y / 2f;

            //var halfX = size.x / 4f;
            //var halfY = size.y / 4f;
            var x1 = (x - halfX);
            var y1 = (-y + halfY);
            var squarePosition = new Vector3(x1 * squareSize.x, y1 * squareSize.y);
            return squarePosition;
        }

        public Vector2 GetCenter()
        {
            worldRect = GetWorldRect();
            return worldRect.center;
        }

        private Rect GetWorldRect()
        {
            var minX = squares.Min(x => x.GetWorldPosition().x);
            var minY = squares.Min(x => x.GetWorldPosition().y);
            var maxX = squares.Max(x => x.GetWorldPosition().x);
            var maxY = squares.Max(x => x.GetWorldPosition().y);
            return Rect.MinMaxRect(minX - sqSize.x / 2, minY - sqSize.y / 2, maxX + sqSize.x / 2, maxY + sqSize.y / 2);
        }

        public Square GetSquare(Vector2Int pos)
        {
            return GetSquare(pos.x, pos.y);
        }

        public Square GetSquare(int x, int y, bool notNull = false)
        {
            if (!notNull)
            {
                if (x >= size.x || y >= size.y || x < 0 || y < 0)
                    return null;
                return squares[y * size.x + x];
            }

            var row = Mathf.Clamp(y, 0, size.y - 1);
            var col = Mathf.Clamp(x, 0, size.x - 1);
            return squares[row * size.x + col];
        }

        public void CheckMatches(int matchAmount = 2)
        {
            LevelManager.Instance.matches.Clear();
            for (int y = 0; y < size.y; y++)
            {
                for (int x = 0; x < size.x; x++)
                {
                    var item = items[y * size.x + x];
                    if (item != null && item.matchable && !item.falling)
                    {
                        if (item.CheckMatches() >= matchAmount)
                        {
                            LevelManager.Instance.AddMatches();
                        }
                    }
                }
            }
        }

        public Item[] GetItemsCross(Item item)
        {
            Item[] list = new Item[4];
            for (int i = 0; i < list.Length; i++)
            {
                list[i] = null;
            }
            var l = GetCrossVectors(item.pos);
            for (var i = 0; i < l.Length; i++)
            {
                var vector2Int = l[i];
                if (vector2Int == Vector2Int.left*1000) continue;
                var nextItemIndex = vector2Int.y * Instance.size.x + vector2Int.x;
                var item1 = Instance.items[nextItemIndex];
                var sq = squares[nextItemIndex];
                if (item1 != null) list[i] = item1;
            }

            return list; 
        }
        public Vector2Int[] GetCrossVectors(Vector2Int pos)
        {
            Vector2Int[] v = new Vector2Int[4];
            for (int i = 0; i < v.Length; i++)
            {
                v[i] = Vector2Int.left*1000;
            }
            for (int i = 0; i < around.Length; i++)
            {
                Vector2Int newPos = pos + around[i];
                if (!IsInsideField(newPos)) continue;
                v[i] = newPos;
            }
            return v;
        }

        public bool IsInsideField(Vector2Int newPos)
        {
            return newPos.x >= 0 && newPos.x < Instance.size.x && newPos.y >= 0 && newPos.y < Instance.size.y;
        }

        // public int GetIndex(Item itemMatching) => Array.IndexOf(items, itemMatching);

        public Vector2Int GetPosition(Item item, int index)
        {
            int y = index / Instance.size.x;
            int x = index - y * Instance.size.x;
            return new Vector2Int(x, y);
        }

        public Item GetItem(int x, int y)
        {
            if (x < 0 || x >= size.x) return null;
            if (y < 0 || y >= size.y) return null;
            var index = y * size.x + x;
            if (index < 0 || index >= items.Length) return null;
            return items[index];
        }

        public Vector2 GetWorldPosition(Vector2Int pos) => GetSquare(pos).GetWorldPosition();

        public List<Item> GetItemsAround(Vector2Int pos, int radius = 1)
        {
            List<Item> list = new List<Item>();
            for (int x = pos.x - radius; x <= pos.x + radius; x++)
            {
                for (int y = pos.y - radius; y <= pos.y + radius; y++)
                {
                    var item1 = Field.Instance.GetItem(x, y);
                    if (item1 != null)
                        list.Add(item1);
                }
            }
            return list;
        }

        public Item[] GetRow(int row) => items.Where(i => i != null && i.pos.y == row).ToArray();
        public Item[] GetColumn(int col) => items.Where(i => i != null && i.pos.x == col).ToArray();

        public void DestroyAround(Item item)
        {
            int score = 0;
            for (int x = item.pos.x - 1; x <= item.pos.x + 1; x++)
            {
                // if (x >= 0 && x < size.x)
                    // Field.Instance.blockColumn[x] = item.gameObject;
                for (int y = item.pos.y - 1; y <= item.pos.y + 1; y++)
                {
                    var item1 = Field.Instance.GetItem(x, y);

                }
            }
            item.DestroyItemFinish(0, false, "", false);

            LevelManager.Instance.ShowScorePop(score, item.transform.position);
        }

        public Item[] GetDoubleRocketLaunchHorizontal(Vector2Int pos)
        {
            Item[] items;
            Vector2Int[] l = new Vector2Int[3];
            l[0] = Field.Instance.IsInsideField(pos + Vector2Int.left) ? pos + Vector2Int.left : pos;
            l[1] = Field.Instance.IsInsideField(pos + Vector2Int.zero) ? pos + Vector2Int.zero : pos;
            l[2] = Field.Instance.IsInsideField(pos + Vector2Int.right) ? pos + Vector2Int.right : pos;
            items = l.SelectMany(i => Field.Instance.GetColumn(i.x)).Distinct().ToArray();
            return items;
        }

        public Item[] GetDoubleRocketLaunchVertical(Vector2Int pos)
        {
            Item[] items;
            Vector2Int[] l = new Vector2Int[3];
            l[0] = Field.Instance.IsInsideField(pos + Vector2Int.up) ? pos + Vector2Int.up : pos;
            l[1] = Field.Instance.IsInsideField(pos + Vector2Int.zero) ? pos + Vector2Int.zero : pos;
            l[2] = Field.Instance.IsInsideField(pos + Vector2Int.down) ? pos + Vector2Int.down : pos;
            items = l.SelectMany(i => Field.Instance.GetRow(i.y)).Distinct().ToArray();
            return items;
        }

        public List<Item> GetRandomItems(int count, bool simpleItem, bool notNear)
        {
            var list = items.ToList();
            if (simpleItem) list = items.WhereNotNull().Where(i => i.CompareTag("Item")).ToList();
            var list2 = new List<Item>();
            int i = 0;
            while (list2.Count < Mathf.Clamp(count, 0, items.Count()))
            {
                i++;
                if (i > 100) notNear = false;
                if(i>1000)
                {
                    if (count > list2.Count) break;
                }
                if (!list.Any()) return list;
                var newItem = list[Random.Range(0, list.Count)];
                if(notNear && (list2.Any(i=> Mathf.Abs(i.pos.x - newItem.pos.x)<=0) || list2.Any(i=> Mathf.Abs(i.pos.y - newItem.pos.y)<=0))) continue;
                if (list2.IndexOf(newItem) < 0)
                {
                    list2.Add(newItem);
                }
            }

            return list2;
        }

        //public void DestroyPinWheel(Item pinWheelBonus, Item secondBonus, Action callback)
        //{
        //   // StartCoroutine(DestroyPinWheelCor(pinWheelBonus, secondBonus, callback));
        //}

        //private IEnumerator DestroyPinWheelCor(Item pinWheelBonus, Item secondBonus, Action callback)
        //{
        //    int score = 0;
        //    var list = Field.Instance.items.Where(i => i != null && i.matchable && i.Color == pinWheelBonus.Color);
        //    List<Item> list2 = new List<Item>();
        //    foreach (var item1 in list)
        //    {
        //        var item = Field.Instance.CreateItem(secondBonus.name, item1.index, item1.pos);
        //        list2.Add(item);
        //        LevelManager.Instance.destroyingBonusesList.Add(item);
        //        item1.DestroyItemStart();
        //    }

        //    yield return new WaitForSeconds(0.2f);
        //    foreach (var item in list2)
        //    {
        //        if (item != null && (item.explodable || item.overlapItem != null))
        //        {
        //            item.DestroyItemStart();
        //            score += item.score;
        //        }
        //    }

        //    LevelManager.Instance.ShowScorePop(score, pinWheelBonus.transform.position);

        //    // pinWheelBonus.DestroyItem();
        //    secondBonus.DestroyItemStart();
        //    callback?.Invoke();
        //}

        public void PinwheelEffectFinish(Action callback, List<Item> list2, int sc, Item item, Item secondBonus = null)
        {
            StartCoroutine(PinwheelEffect(callback, list2, sc, item, secondBonus));
        }
        
        IEnumerator PinwheelEffect(Action callback, List<Item> list2, int sc, Item item, Item secondBonus = null)
        {
            secondBonus?.DestroyItemFinish();
            item.DestroyItemFinish();
            int countBonuses = 0;
            foreach (var item1 in list2)
            {
                if (item1 != null && item1.gameObject.activeSelf && item1.explodable)
                {
                   
                    yield return new WaitForSeconds(0.5f);
                }
                
            }

            yield return new WaitUntil(() => countBonuses >= list2.Count);
            LevelManager.Instance.ShowScorePop(sc, transform.position);


            callback?.Invoke();
        }

        public void DeleteItem(Item item)
        {
            int oldIndex = item.pos.y * Field.Instance.size.x + item.pos.x;
            items[oldIndex] = null;
        }

        public Item[] GetNearItems(Bounds boxBounds)
        {
            return items.Where(i => !(i is null) && boxBounds.Contains(i.transform.position)).ToArray();
        }
    }
}