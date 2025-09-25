using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DelayDestory : MonoBehaviour
{

    void Start()
    {
        Invoke("DelayTimeDestory", 2);
    }

    public void DelayTimeDestory()
    {
        Destroy(this.gameObject);
    }
}
