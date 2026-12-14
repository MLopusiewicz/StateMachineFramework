using System;

namespace StateMachineFramework.Runtime {
    [Serializable]
    public class SpecialNode : Node {
        public bool canBeTarget;
        public bool canBeSource;
    }
}