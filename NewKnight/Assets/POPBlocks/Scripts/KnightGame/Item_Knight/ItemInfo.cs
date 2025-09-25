using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemInfo : MonoBehaviour
{
    public enum ItemState
    {
        None,
        Clickable,
        Moveable,
        Win,
        Ton //障碍

    }
    public ItemState State = ItemState.None;

    public enum PlayerDrictionState
    {
        None,
        UP,
        Down,
        Left,
        Right


    }




}
