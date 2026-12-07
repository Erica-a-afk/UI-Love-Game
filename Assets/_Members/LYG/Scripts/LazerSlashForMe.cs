using System;
using System.Collections.Generic;
using _Members.All._GameModule;
using _Members.All._Interface;
using _Members.LYW._01.Scripts.Utility;
using DG.Tweening;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using Random = UnityEngine.Random;

namespace _Members.LYG.Scripts
{
public class LazerSlashForMe : MonoBehaviour
{
    [SerializeField] private GameObject obj;
    [SerializeField] private AnimationCurve ease;
    [SerializeField] private AnimationCurve ease2;
    public bool noSpin; 
    private CinemachineImpulseSource IS;
    public float interval = 0;
    private List<SpriteRenderer> srs = new();
    private List<Transform> trs = new();
    private Rigidbody2D rb;

    public ComparableNotifyBeforeAfterValue<bool> isEnd = new();
    
    public int randAngle;

    private void Awake()
    {
        IS = GetComponent<CinemachineImpulseSource>();
        rb = GetComponent<Rigidbody2D>();
        
        var sr = GetComponentsInChildren<SpriteRenderer>(true);
        srs.AddRange(sr);
        var tr = GetComponentsInChildren<Transform>(true);
        trs.AddRange(tr);
        
        foreach(var tr1 in trs)
        {
            if (tr1.CompareTag("Slash"))
            {
                Vector3 pos = tr1.localPosition;
                pos.y = Random.Range(-25, 25);
                tr1.localPosition = pos;
            }
        }
        
        S();
    }

    private void S()
    {
        Sequence seq = DOTween.Sequence().SetLink(transform.parent.gameObject, LinkBehaviour.KillOnDestroy);
        
        if(!noSpin)
            seq.Append(obj.transform.DORotate(new Vector3(0, 0, 180 + randAngle), 0.67f, RotateMode.LocalAxisAdd).SetEase(ease));
        else
        {
            seq.Append(obj.transform.DORotate(new Vector3(0, 0, 180 + randAngle), 0f, RotateMode.LocalAxisAdd).SetEase(ease));
            seq.AppendInterval(0.67f);
        }
        
        seq.JoinCallback(() =>
        {
            foreach (var sr in srs)
            {
                if (sr.CompareTag("Red"))
                {
                    sr.DOColor(Color.white, 0.6f) .SetLink(sr.gameObject);;
                }
            }
        });
        seq.JoinCallback(() =>
        {
            foreach (var tr in trs)
            {
                if (tr.CompareTag("Lazer"))
                {
                    if (tr.CompareTag("Red"))
                    {
                        tr.DOScaleX(5f, 0.67f) .SetLink(tr.gameObject);;
                    }
                    else
                    {
                        tr.DOScaleX(0.6f, 0.67f) .SetLink(tr.gameObject);;
                    }
                }
            }
        });
        seq.JoinCallback(() =>
        {
            foreach (var tr in trs)
            {
                if (tr.CompareTag("Lazer"))
                {
                    if(!noSpin)
                        tr.DOScaleY(1f, 1.25f) .SetLink(tr.gameObject);
                    else
                    {
                        tr.DOScaleY(1f, 0.55f) .SetLink(tr.gameObject);
                    }
                }
            }
        });
        
        seq.AppendInterval(interval);
        
        seq.AppendCallback(() =>
        {
            foreach (var tr in trs)
            {
                if (tr.CompareTag("Lazer"))
                {
                    tr.gameObject.SetActive(false);
                }
                else if (tr.CompareTag("Slash"))
                {
                    tr.gameObject.SetActive(true);
                }
            }
            
            var contacts = new List<Collider2D>();
            rb.GetContacts(contacts);

            foreach (var c in contacts)
            {
                c.TryGetComponent(out IDamageable damageable);
                if (damageable != null && c.gameObject.layer == LayerMask.NameToLayer("Boss"))
                    damageable.ApplyDamage(
                        new DamageData(gameObject, 10, c.ClosestPoint(transform.position)));
            }
            
        });
        seq.JoinCallback(() =>
        {
            foreach (var tr in trs)
            {
                if (tr.CompareTag("Slash"))
                {
                    tr.DOScaleX(0f, 0.25f).SetEase(ease2).SetLink(tr.gameObject);;
                    tr.DOScaleY(3f, 0.25f).SetEase(ease2).SetLink(tr.gameObject);;
                }
            }

            foreach (var sr in srs)
            {
                if (sr.CompareTag("Red"))
                {
                    sr.DOColor(Color.white, 1f).SetEase(ease2).SetLink(sr.gameObject);;
                }
            }
        });
        seq.AppendInterval(0.48f);
        seq.AppendCallback(() =>
        {
            foreach (var tr in trs)
            {
                isEnd.Value = true;
                tr.gameObject.SetActive(false);
            }
        });
    }
}

}
