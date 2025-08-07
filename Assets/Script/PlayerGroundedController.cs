using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class PlayerGroundedController : MonoBehaviour
{
    [Header("Ground Check Settings e Reference to the groundcheck")]
    [SerializeField] private float checkDistance = 1.5f;
    [SerializeField] Transform groundCheck;

    public bool isGrounded;

    //action da chiamare in animationevent
    public void PlayFootStepSound()
    {
        int terrainLayer = GetTerrainLayerIndex();
        Debug.Log($"layer del terreno : {terrainLayer}");
        if(terrainLayer != -1)
        {
            isGrounded = true;
            AudioManager.Instance.RandomTerrainSound(terrainLayer);
        }
        else
        {
            isGrounded = false;
        }
    }

    private int GetTerrainLayerIndex()
    {
        if(Physics.Raycast(groundCheck.position, Vector3.down,out RaycastHit ray, checkDistance)){
            
        return ray.collider.gameObject.layer;
        }



            return -1;
    }
}