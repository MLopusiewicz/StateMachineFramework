using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
namespace StateMachineFramework.Runtime {

    public class StateMachine : MonoBehaviour {

        public ParameterController parameters;
        public StateMachineLogic logic;

        [SerializeReference]
        List<Node> _nodes = new() {
        new TreeNode() { name = "Root" },
        new SpecialNode() { name = "Any State",
            canBeSource = true,
            canBeTarget = false }
    };

        [SerializeReference]
        List<IParameter> _parameters = new();

        public TreeNode RootTree => (TreeNode)_nodes[0];
        public Node AnyState => _nodes[1];
        public List<Node> Nodes => _nodes;
        public List<IParameter> GetAllParameters => _parameters;

        private void Awake() {
            logic = new StateMachineLogic(_nodes, _parameters);
            parameters = new ParameterController(_parameters);

            logic.Awake(this.gameObject);
        }

        #region 
        private void Start() => logic.Start();

        private void Update() => logic.Update();

        private void LateUpdate() => logic.LateUpdate();
        private void OnDestroy() => logic.Dispose();

        #endregion

#if UNITY_EDITOR
        private void OnValidate() {
            if (UnityEditor.SerializationUtility.HasManagedReferencesWithMissingTypes(this)) {
                SerializationUtility.ClearAllManagedReferencesWithMissingTypes(this);
                EditorUtility.SetDirty(this);
            }

            _nodes.RemoveAll(n => n == null);
            for (int i = 0; i < _nodes.Count; i++) {
                var a = _nodes[i];
                if (a == RootTree)
                    continue;
                if (a is SpecialNode)
                    continue;

                ValidateNode(a);
            }

        }

        void ValidateNode(Node n) {
            
            if (n.parent == null) {
                Debug.LogWarning($"[SMF] Parentless node {n}, moved to root");
                n.parent = RootTree;
                RootTree.nodes.Add(n);
                n.position = _nodes[1].position + Vector2.one * 10;
            } else {
                if (!(n.parent as TreeNode).nodes.Contains(n)) {
                    Debug.LogWarning($"[SMF] Node {n} is not contained in its parent's nodes list, adding it.");
                    (n.parent as TreeNode).nodes.Add(n);
                }
            }
            foreach (var a in n.transitions) {
                ValidateTransition(a);
            }
        }
        void ValidateTransition(Transition t) {
            if (t.source == null || t.target == null) {
                Debug.LogWarning($"[SMF] Transition {t} has null source or target, removing it.");
            }
        }
#endif
    }
}