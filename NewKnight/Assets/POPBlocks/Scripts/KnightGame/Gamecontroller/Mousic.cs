using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Mousic : MonoBehaviour
{

    public AudioSource audioSource;
    public Slider sliderMusic;
    public Slider sliderMus;


    private void Start()
    {
        sliderMusic.onValueChanged.AddListener(OnSliderValueChanged);
    }

    private void OnSliderValueChanged(float arg0)
    {
       audioSource.volume = sliderMusic.value;
    }
}
