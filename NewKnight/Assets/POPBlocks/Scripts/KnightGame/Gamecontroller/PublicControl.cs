using POPBlocks.Scripts.Items;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PublicControl : MonoBehaviour
{
    public static PublicControl Instance;
    public int winCount;
    public Item tempItem;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        { 
            Destroy(Instance);
        }
        winCount = 0;
    }
}
