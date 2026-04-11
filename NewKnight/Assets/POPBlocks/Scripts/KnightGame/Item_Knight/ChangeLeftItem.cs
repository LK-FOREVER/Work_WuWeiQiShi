using POPBlocks.Scripts.LevelHandle;
using POPBlocks.Scripts.Utils;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms;


namespace POPBlocks.Scripts.Items
{
    // 左向
    public class ChangeLeftItem : Item
    {
        public delegate void OnValueChange(GameObject obj );
        public static event OnValueChange ValueChangedleft;

        public delegate void OnHengBlueChange(Item item);
        public static event OnHengBlueChange ValueHengBlueChangeMove;

        public delegate void OnXieGreeChange(Item item);
        public static event OnXieGreeChange ValueXieGreeChangeMove;


        public delegate void OnFouGreenChange(Item item);
        public static event OnFouGreenChange ValueFourGreenChangeMove;

        private bool isSelect = false;


        private void OnMouseDown()
        {
            if (GlobalState.AllowOnMouseDown)
            {
                return;
            }
            OnClickBlueOrdinary();

            OnClickGreeOrdinary();
            OnClickFourGreenOrdinary();
        }
        public void OnTriggerEnter2D(Collider2D collision)
        {
            //主角碰到left
            if (collision.gameObject.tag == "Player")
            {
                if (ValueChangedleft != null)
                {
                    ValueChangedleft(collision.gameObject);


                }
            }



            // 向左碰到横蓝
            if (collision.gameObject.tag == "ShuBlueItem" && isSelect)
            {
                collision.transform.GetComponent<BlueItem>().hengBlueOrShuBlue = HengBlueOrShuBlueState.Heng;
                collision.transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("KhightPlayerIcon/HengBlue");
            }


        }

        private void OnClickBlueOrdinary()
        {
            //点击改变方向变成蓝色标记
            if (this.isOrdinaryToBlue)
            {
                ItemUIChange(this, pathBlueTag);
                this.isOrdinaryToBlue = false;

                isSelect = true;
                if (ValueHengBlueChangeMove != null)
                {
                    ValueHengBlueChangeMove(this);
                }

                PublicControl.Instance.tempItem = this;
                PlayerPrefs.SetString("strItemTag", this.tag);
                Invoke("ResetUP", 2);
            }

            //点击变成蓝色的普通块
            foreach (var item in Field.Instance.alllist)
            {
                if (item.isOrdinaryToBlue)
                {

                    ResetItem(item);
                }
            }


        }


        private void OnClickGreeOrdinary()
        {
            if (this.isOrdinaryToGreed)
            {
                ItemUIChange(this, Item.pathGreeTag);
                this.isOrdinaryToGreed = false;

                if (ValueXieGreeChangeMove != null)
                {
                    ValueXieGreeChangeMove(this);
                }
                PublicControl.Instance.tempItem = this;
                PlayerPrefs.SetString("strItemTag", this.tag);
                Invoke("ResetLeft", 2);
            }


            foreach (var item in Field.Instance.alllist)
            {
                if (item.isOrdinaryToGreed)
                {

                    ResetItem(item);
                }
            }
        }

        private void OnClickFourGreenOrdinary()
        {
            if (this.isOrdinaryToFourGreen)
            {
                ItemUIChange(this, Item.pathFourGreenTag);
                this.isOrdinaryToFourGreen = false;

                if (ValueFourGreenChangeMove != null)
                {
                    ValueFourGreenChangeMove(this);
                }
                PublicControl.Instance.tempItem = this;
                PlayerPrefs.SetString("strItemTag", this.tag);
                Invoke("ResetLeft", 2);
            }


            foreach (var item in Field.Instance.alllist)
            {
                if (item.isOrdinaryToFourGreen)
                {

                    ResetItem(item);
                }
            }
        }

        private void ResetLeft()
        {

            ItemUIChange(this, Item.pathOrdinaryLeft);
        }
    }


}