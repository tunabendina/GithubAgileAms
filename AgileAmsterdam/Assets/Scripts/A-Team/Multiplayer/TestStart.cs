using FishNet;
using UnityEngine;
using UnityEngine.InputSystem;
using System;
using System.Collections;
using System.Collections.Generic;

public enum ConnectionType
{
    Host,
    Client
}

public class TestStart : MonoBehaviour
{
    private void Start()
    {
#if UNITY_EDITOR
        if ParrelSync.ClonesManager.IsClone())
        {

        }
    }
}