using System;
using System.Collections.Generic;
namespace StateMachineFramework.Runtime {
    public static class SMHelper {
        public static Node FindCommonAncestor(Node a, Node b) {
            var ancestorsA = GetAncestors(a);
            var ancestorsB = GetAncestors(b);
            for (int i = 0; i < ancestorsB.Count; i++) {
                if (ancestorsA.Contains(ancestorsB[i]))
                    return ancestorsB[i];
            }
            throw new Exception($"This should never happen \n{a}\n{b}}}");
        }

        public static List<Node> GetAncestors(Node a) {
            List<Node> list = new List<Node> { a };
            while (list[^1].parent != null) {
                list.Add(list[^1].parent);
            }
            return list;
        }

        public static IEnumerable<Node> TraverseUpwards(Node origin) {
            var current = origin;
            while (current != null) {
                yield return current;
                current = current.parent;
            }
        }
    }
}