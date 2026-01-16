using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UI_MiniHealthBar : MonoBehaviour
{
    private Entity entity;


    private void Awake()
    {
        entity = GetComponentInParent<Entity>();
    }
    private void OnEnable()
    {
        entity.OnFliopped += HandleFlip;
    }
    private void OnDisable()
    {
        entity.OnFliopped -= HandleFlip;
    }
    private void HandleFlip() => transform.rotation = Quaternion.identity;
}
