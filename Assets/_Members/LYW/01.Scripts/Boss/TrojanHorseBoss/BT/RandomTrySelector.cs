using System;
using System.Collections.Generic;
using Unity.Behavior;
using Unity.Properties;

namespace _Members.LYW.TrojanMotionPolish
{
    [Serializable, GeneratePropertyBag]
    [NodeDescription(name: "Random Try Selector", story: "Try branches in random order", category: "Flow/Trojan Motion", id: "47c68646d0aa4074984295bec31bb879")]
    public partial class RandomTrySelector : Composite
    {
        private readonly List<Node> _remaining = new List<Node>();
        private Node _selected;

        protected override Status OnStart()
        {
            _remaining.Clear();
            _remaining.AddRange(Children);
            return TryNext();
        }

        protected override Status OnUpdate()
        {
            if (_selected.CurrentStatus == Status.Failure) return TryNext();
            return _selected.CurrentStatus == Status.Success ? Status.Success : Status.Waiting;
        }

        private Status TryNext()
        {
            while (_remaining.Count > 0)
            {
                int index = UnityEngine.Random.Range(0, _remaining.Count);
                _selected = _remaining[index];
                _remaining.RemoveAt(index);
                Status result = StartNode(_selected);
                // 범위 밖인 분기는 BT의 거리 조건에서 실패하므로 다른 후보를 고른다.
                if (result != Status.Failure)
                    return result == Status.Success ? Status.Success : Status.Waiting;
            }
            return Status.Failure;
        }
    }
}
