using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Composite = Unity.Behavior.Composite;

[Serializable, GeneratePropertyBag]
[NodeDescription(
    name: "FairRandom",
    story: "Fair Random decrease [DecreasePercent]",
    category: "Flow",
    id: "5ea7453df473de7c89f39ab6240cd5d4")]
public partial class FairRandomModifier : Composite
{
    // 10이면 선택된 자식의 확률이 10%p 감소합니다.
    [SerializeReference]
    public BlackboardVariable<float> DecreasePercent =
        new BlackboardVariable<float>(10f);

    // 1 = 0.01%, 10000 = 100%
    private const int Total = 10000;

    [NonSerialized] private int[] m_Weights;
    [NonSerialized] private Node m_SelectedChild;

    protected override Status OnStart()
    {
        m_SelectedChild = null;

        int count = Children.Count;
        if (count == 0)
            return Status.Failure;

        for (int i = 0; i < count; i++)
        {
            if (Children[i] == null)
                return Status.Failure;
        }

        // 최초 실행 또는 자식 수 변경 시에만 초기화합니다.
        if (m_Weights == null || m_Weights.Length != count)
            InitializeWeights(count);

        int selected = PickChild();
        m_SelectedChild = Children[selected];

        Redistribute(selected);

        return ToParentStatus(StartNode(m_SelectedChild));
    }

    protected override Status OnUpdate()
    {
        if (m_SelectedChild == null)
            return Status.Failure;

        return ToParentStatus(m_SelectedChild.CurrentStatus);
    }

    protected override void OnEnd()
    {
        if (m_SelectedChild != null &&
            (m_SelectedChild.CurrentStatus == Status.Running ||
             m_SelectedChild.CurrentStatus == Status.Waiting))
        {
            EndNode(m_SelectedChild);
        }

        m_SelectedChild = null;

        // 변경된 확률은 다음 선택에도 유지합니다.
    }

    private void InitializeWeights(int count)
    {
        m_Weights = new int[count];

        int share = Total / count;
        int remainder = Total % count;

        for (int i = 0; i < count; i++)
            m_Weights[i] = share + (i < remainder ? 1 : 0);
    }

    private int PickChild()
    {
        int roll = UnityEngine.Random.Range(0, Total);
        int cumulative = 0;

        for (int i = 0; i < m_Weights.Length; i++)
        {
            cumulative += m_Weights[i];

            if (roll < cumulative)
                return i;
        }

        throw new InvalidOperationException(
            "FairRandom 확률 합이 올바르지 않습니다.");
    }

    private void Redistribute(int selected)
    {
        int count = m_Weights.Length;

        if (count <= 1)
            return;

        float decrease = DecreasePercent != null
            ? DecreasePercent.Value
            : 0f;

        if (float.IsNaN(decrease))
            decrease = 0f;

        int requested = Mathf.RoundToInt(
            Mathf.Clamp(decrease, 0f, 100f) * 100f);

        int removed = Mathf.Min(requested, m_Weights[selected]);
        m_Weights[selected] -= removed;

        int share = removed / (count - 1);
        int remainder = removed % (count - 1);

        for (int i = 0; i < count; i++)
        {
            if (i == selected)
                continue;

            m_Weights[i] += share;

            // 나머지는 선택된 자식을 제외하고 왼쪽부터 배분합니다.
            if (remainder > 0)
            {
                m_Weights[i]++;
                remainder--;
            }
        }
    }

    private static Status ToParentStatus(Status childStatus)
    {
        if (childStatus == Status.Success ||
            childStatus == Status.Failure)
        {
            return childStatus;
        }

        return Status.Running;
    }
}