using System;
using System.Collections.Generic;
using UnityEngine;

namespace StateMachineFramework.Runtime {

    [Serializable]
    public class Transition {
        [SerializeReference]
        public Node source, target;

        public List<TransitionCondition> conditions = new();
        public bool Evaluate() {
            foreach (var condition in conditions) {
                if (condition.Evaluate() == false)
                    return false;
            }
            return true;
        }
        public bool Evaluate(IParameter paramChanged) {
            foreach (var condition in conditions) {
                if (condition.parameter == paramChanged) {
                    if (condition.Evaluate() == true)
                        return true;
                }
            }
            return false;
        }

        public override string ToString() {
            return $"{source.name} -> {target.name}";
        }
    }
}