using NaughtyAttributes;
using StateMachineFramework.Runtime;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestInput : MonoBehaviour
{
    public string key;
    StateMachine sm;
    private void Awake() {
        sm = GetComponent<StateMachine>();
    }

    [Button]
    public void Fire() {
        sm.parameters.SetTrigger(key);
    }
}
