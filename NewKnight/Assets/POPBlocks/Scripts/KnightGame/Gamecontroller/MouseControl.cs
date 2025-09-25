using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MouseControl : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {

            Vector2 mousepos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Collider2D hitcoll = Physics2D.OverlapPoint(mousepos);

            if (hitcoll != null)
            {
                if (hitcoll.gameObject.tag == "Player")
                {
                    // 点击是玩家  就让玩家移动
                   // hitcoll.gameObject.GetComponent<Player>().isMove = true;

                }
            }


        }



    }

}
