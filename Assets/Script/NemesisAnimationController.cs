using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NemesisAnimationController : MonoBehaviour
{
    [Header("Animator Parameters")]
    [SerializeField] private string paramForward = "forward";
    [SerializeField] private float blendFactor = 2f;

    private Animator anim;

    private void Awake()
    {
        anim = GetComponentInChildren<Animator>();
    }


    public void UpdateMovementAnimation(float velocity) =>
        anim.SetFloat(paramForward, velocity * blendFactor);

}