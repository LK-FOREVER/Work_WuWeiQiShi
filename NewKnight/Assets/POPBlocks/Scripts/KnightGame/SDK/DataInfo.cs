using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
namespace POPBlocks.Scripts
{
    [Serializable]
    public class DataInfo : MonoBehaviour
    {
        public static string nickname;//玩家ID编号
        public static int adult_level;//玩家年龄字段
      
        [System.Serializable]
        public class DataInfo1
        {
            public string account;//账号
            //public string describe;//描述
            //public string snake1;//蛇1属性
            //public string snake2;//蛇2属性
            //public string snake3;//蛇3属性
            //public string monster;//怪物属性
            //public string pops;//道具属性
            //public string configuration;//关卡怪物以及道具配置
            //public string reward;//奖励配置
            //public string buff1;//普通模式buff配置
            //public string buff2;//无尽模式buff配置
        }
        private static DataInfo _instance;
        public static DataInfo Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<DataInfo>();
                    if (_instance == null)
                    {
                        Debug.LogError("DataInfo instance not found, make sure to have one in the scene.");
                    }
                }
                return _instance;
            }
        }
        public DataInfo1 dataInfo;
        private void Awake()
        {
            if (_instance == null)
            {
                _instance = this;
                DontDestroyOnLoad(gameObject); // 保证单例不被销毁
            }
            else if (_instance != this)
            {
                Destroy(gameObject);
            }
        }
    }


    public class LoginParam
    {
        public string adult_level;
        public string is_holiday;
        public string user_id;
        public string nickname;
        public string timestamp;
    }

}


