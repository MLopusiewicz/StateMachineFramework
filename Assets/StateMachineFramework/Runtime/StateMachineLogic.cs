using System;
using System.Collections.Generic;
using UnityEngine;

namespace StateMachineFramework.Runtime {
    public class StateMachineLogic {

        public event Action<Node> OnNodeEnter, OnNodeExit;
        public List<Node> nodes;
        public Node AnyStateNode => nodes[1];
        public TreeNode RootTree => (TreeNode)nodes[0];
        public Node activeNode;


        bool updating = false;
        List<IParameter> dirtyParams = new();

        public StateMachineLogic(List<Node> nodes, List<IParameter> parameters) {
            this.nodes = nodes;
            foreach (var a in parameters) {
                a.OnValueChanged += () => ParameterChanged(a);
            }

        }

        public void ParameterChanged(IParameter paramChanged) {
            if (updating) {
                dirtyParams.Add(paramChanged);
            } else {
                CheckTransition(paramChanged);
            }
        }


        public bool CheckTransition(IParameter paramChanged) {
            foreach (var transition in AnyStateNode.transitions) {
                if (transition.conditions.Count == 0) //skipping invalidTransitions
                    continue;
                else {
                    if (transition.Evaluate(paramChanged)) {
                        Move(transition);
                        return true;
                    }
                }
            }

            foreach (var a in SMHelper.TraverseUpwards(activeNode)) {
                if (TryMove(a, paramChanged))
                    return true;
            }
            return false;
        }

        public bool TryMove(Node from, IParameter param) {
            foreach (var transition in from.transitions) {
                if (transition.Evaluate(param)) {
                    Move(transition);
                    return true;
                }
            }
            return false;
        }

        void Move(Transition t) {
            ResetUsedTriggers(t);

            if (t.source == AnyStateNode)
                t.source = activeNode;

            var commonAncestor = SMHelper.FindCommonAncestor(t.source, t.target);

            foreach (var a in SMHelper.TraverseUpwards(t.target)) {
                if (a == commonAncestor)
                    break;
                ExitNode(a);
            }

            EnterNode(t.target);
            return;

            //bool reentry = activeNodes.Contains(t.target);

            //Node commonAncestor = t.source;
            //if (t.source == null)
            //    commonAncestor = this.activeNodes[^1];
            //var targetAncestors = SMHelper.GetAncestors(t.target);

            //while (!targetAncestors.Contains(commonAncestor)) {
            //    ExitNode(commonAncestor);
            //    commonAncestor = commonAncestor.parent;
            //}

            //int index = targetAncestors.IndexOf(commonAncestor);
            //for (int i = index - 1; i >= 0; i--) {
            //    EnterNode(targetAncestors[i]);
            //}

            //if (reentry) {
            //    ExitNode(t.target);
            //    EnterNode(t.target);
            //}

            //transitionsBlocked = false;
            //CheckTransitions();

        }

        void EnterNode(Node node) {
            activeNode = node;
            node.Enter();
            OnNodeEnter?.Invoke(node);

            var t = GetFirstValid(node);
            if (t != null)
                Move(t);
        }

        void ExitNode(Node node) {
            node.Exit();
            OnNodeExit?.Invoke(node);
        }

        public Transition GetFirstValid(Node n) {
            foreach (var a in n.transitions) {
                if (a.Evaluate())
                    return a;
            }
            return null;
        }

        public void Awake(GameObject parent) {
            foreach (var node in nodes) {
                foreach (var behaviour in node.behaviours) {
                    behaviour.Awake(parent);
                }
            }
        }
        public void Start() {
            foreach (var node in nodes) {
                foreach (var behaviour in node.behaviours) {
                    behaviour.Start();
                }
            }
            EnterNode(RootTree);
        }

        void ResetUsedTriggers(Transition t) {
            foreach (var a in t.conditions) {
                if (a.parameter is TriggerParameter tp) {
                    tp.SetValue(false);
                }
            }
        }

        public void Update() {
            updating = true;
            foreach (var a in SMHelper.TraverseUpwards(activeNode)) {
                foreach (var behaviour in a.behaviours) {
                    behaviour.Update();
                }
            }
            updating = false;
            foreach (var param in dirtyParams) {
                if (CheckTransition(param)) {
                    dirtyParams.Remove(param);
                    break;
                }
            }
        }

        public void LateUpdate() {
            updating = true;
            foreach (var a in SMHelper.TraverseUpwards(activeNode)) {
                foreach (var behaviour in a.behaviours) {
                    behaviour.LateUpdate();
                }
            }
            updating = false;

            foreach (var param in dirtyParams) {
                if (CheckTransition(param)) {
                    dirtyParams.Remove(param);
                    break;
                }
            }
        }
        public void Dispose() {
            foreach (var node in nodes) {
                foreach (var behaviour in node.behaviours) {
                    behaviour.OnDestroy();
                }
            }
        }
    }
}