using DG.Tweening;
using UnityEngine;

namespace _Members.LYW._01.Scripts.UI
{
    public class SpinEffect : MonoBehaviour
    {
        [Header("Spin")]
        [SerializeField] private Vector3 spinVec1;
        
        [Header("TermSpin")]
        [SerializeField] private float spinTerm;
        [SerializeField] private Vector3 spinVec2;
        [SerializeField] private float spinSpeed;
        [SerializeField] private Ease spinEase;

        private float lastSpinTime = 0;
        
        private void Update()
        {
            if (spinTerm == 0)
                transform.Rotate(spinVec1 * Time.deltaTime);
            else
            {
                if (lastSpinTime + spinTerm < Time.unscaledTime)
                {
                    transform.DORotate(spinVec2, spinSpeed, RotateMode.LocalAxisAdd)
                        .SetEase(spinEase);
                    lastSpinTime = Time.unscaledTime;
                }
            }
        }
    }
}
