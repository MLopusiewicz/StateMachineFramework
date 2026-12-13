using Unity.Collections;
using UnityEngine;


namespace StateMachineFramework.Runtime {
    public class StateMachineDebug : MonoBehaviour {
        StateMachine sm;
        [ReadOnly]
        public Node currentNode;
        private void Start() {
            sm = GetComponent<StateMachine>();
            sm.logic.OnNodeEnter += OnEntered;
        }


        void OnEntered(Node n) {
            currentNode = n;
            Debug.Log($"[GameLoop]: Entering {n.name}");
        }
    }
}