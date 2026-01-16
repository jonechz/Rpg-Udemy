using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Entity_SFX : MonoBehaviour
{
    private AudioSource audioSource;

    [Header("SFX Name")]
    [SerializeField] private string attackHit;
    [SerializeField] private string attackMiss;
    [Space]
    [SerializeField] private float sountDistance = 15f;
    [SerializeField] private bool showGizmo;


    private void Awake()
    {
        audioSource = GetComponentInChildren<AudioSource>();
    }
    public void PlayAttackHit()
    {
        AudioManager.instance.PlaySFX(attackHit, audioSource,sountDistance);
    }

    public void PlayAttackMiss()
    {
        AudioManager.instance.PlaySFX(attackMiss, audioSource, sountDistance);
    }

    private void OnDrawGizmos()
    {
        if(showGizmo)
        {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position,sountDistance);

        }
    }
}
