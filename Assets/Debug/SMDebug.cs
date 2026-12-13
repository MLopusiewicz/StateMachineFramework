using StateMachineFramework.Runtime;
using UnityEngine;

public class SMDebug : MonoBehaviour {

    StateMachine sm;
    private void Awake() {
        sm = GetComponent<StateMachine>();
    }
    private void Start() {

        sm.logic.OnNodeEnter += DDD;
    }

    public void DDD(Node node) {
        Debug.Log(node.name);
    }
}
