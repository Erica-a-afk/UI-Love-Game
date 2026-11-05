using DevLib.ModuleSystem;
using DG.Tweening;
using UnityEngine;

namespace _Members.LYW._01.Scripts.SO
{
    public enum MoveType
    {
        Rigidbody2D,
        DOTween
    }

    public enum Rigidbody2DForceType
    {
        AddForce,
        LinearVelocity
    }

    // ------------------------------------------
    
    public enum DOTweenForceType
    {
        DOMove,
        DOJump
    }

    public enum DOTweenEaseType
    {
        Select,
        Custom
    }
    
    // ------------------------------------------

    public enum ChaseType
    {
        None,
        Target,
        Position
    }
    [CreateAssetMenu(fileName = "MoveDataSO", menuName = "SO/MoveDataSO", order = 0)]
    public class MoveDataSO : ScriptableObject
    {
        [Header("MoveType")]
        [SerializeField] public MoveType moveType;
        
        //Rigidbody2D
        [Header("Rigidbody2D")]
        [SerializeField] public Rigidbody2DForceType rigidbody2DForceType;
        
        //Rigidbody2DForceType 에 따라 아래 둘 중 하나
        [Header("AddForce")]
        [SerializeField] public ForceMode2D forceMode;
        [SerializeField] public float force;
        
        [Header("LinearVelocity")]
        [SerializeField] public float speed;
        
        // ------------------------------------------
        
        //DOTween
        [Header("DOTween")]
        [SerializeField] public float duration;
        
        [Header("DOTweenEaseType")]
        [SerializeField] public DOTweenEaseType DOTweenEaseType;

        //DOTweenEaseType 에 따라 아래 둘 중 하나
        [Header("Select")]
        [SerializeField] public Ease ease;
        
        [Header("Custom")]
        [SerializeField]
        public AnimationCurve easeCurve =
            AnimationCurve.Linear(0f, 0f, 1f, 1f);
        
        // ------------------------------------------
        
        //All
        [Header("ChaseType")]
        [SerializeField] public ChaseType chaseType;
        
        //ChaseType 에 따라 아래 셋 중 하나
        
        //자신의 위치에서 offset 만큼 이동
        [Header("None")]
        [SerializeField] public bool nothingN;
        
        [Header("Target")]
        [SerializeField] public bool nothingT;
        
        [Header("Position")]
        [SerializeField] public Vector2 dirVec;

        
        //Rigidbody2D, DOTween 둘다 마지막에 무조건 포함
        [Header("Require")]
        [SerializeField] public Vector2 offset;
        [SerializeField] public bool normalize;
    }
}