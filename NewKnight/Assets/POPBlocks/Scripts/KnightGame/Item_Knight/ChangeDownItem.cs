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
    public class ChangeDownItem : Item
    {
        public delegate void OnValueChange(GameObject obj);
        public static event OnValueChange ValueChangedDown;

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
                if (ValueChangedDown != null)
                {
                    ValueChangedDown(collision.gameObject);

                   
                }
            }
            // 向下碰到横蓝
            if (collision.gameObject.tag == "HengBlueItem" && isSelect)
            {
                collision.transform.GetComponent<BlueItem>().hengBlueOrShuBlue = HengBlueOrShuBlueState.Shu;
                collision.transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("KhightPlayerIcon/ShuBlue");
            }

        }
        private void OnClickBlueOrdinary()
        {
            //点击改变方向变成蓝色标记
            if (this.isOrdinaryToBlue)
            {
                ItemUIChange(this, Item.pathBlueTag);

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
                Invoke("ResetDown", 2);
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
                Invoke("ResetDown", 2);
            }


            foreach (var item in Field.Instance.alllist)
            {
                if (item.isOrdinaryToFourGreen)
                {

                    ResetItem(item);
                }
            }
        }


        private void ResetDown()
        {

            ItemUIChange(this, Item.pathOrdinaryDown);
        }











    }


}