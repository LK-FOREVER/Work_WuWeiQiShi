using POPBlocks.Scripts;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NoviceGuideCanvas : MonoBehaviour
{
    public static NoviceGuideCanvas Instance;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else if (Instance != this)
            Destroy(gameObject);
        DontDestroyOnLoad(this);
    }
}
