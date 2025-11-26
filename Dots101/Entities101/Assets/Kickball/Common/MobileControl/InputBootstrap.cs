using System;
using System.Collections;
using System.Collections.Generic;
using Tutorials.Kickball.Integrated;
using UnityEngine;

public class InputBootstrap : MonoBehaviour
{
    [SerializeField] bool enableVirtualInput = true;

    private void Awake()
    {
        Application.targetFrameRate = 120;
    }

    private void OnEnable()
    {
        if(enableVirtualInput)
        {
            KickballInputBridge.SetVirtualInputEnabled(true);
        }
    }

    private void OnDisable()
    {
        if (enableVirtualInput)
        {
            KickballInputBridge.SetVirtualInputEnabled(false);
        }
    }
}
