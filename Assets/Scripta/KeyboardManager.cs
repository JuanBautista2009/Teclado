using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KeyboardManager : MonoBehaviour
{
    public Key [] Keys;

    void Start()
    {
        Keys = GameObject.FindObjectsOfType<Key>();
        
    }

    void Update()
    {
        
    }
}
