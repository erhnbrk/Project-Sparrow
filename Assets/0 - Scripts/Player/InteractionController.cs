using System;
using System.Numerics;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.InputSystem;
using Quaternion = UnityEngine.Quaternion;
using Vector3 = UnityEngine.Vector3;

public class InteractionController : NetworkBehaviour
{
    
    // Assuming you have a CharacterController component attached to your player GameObject
    public bool _isInteracting;
    private WheelRotator _wheelRotator;
    
    [SerializeField] private Camera cam;
    [SerializeField] private LayerMask interactableLayerMask;
    
    private void Start()
    {
        if (!IsOwner) return;
        
        cam.gameObject.SetActive(true);
        GetComponent<PlayerInput>().enabled = true;
    }
    private void Update()
    {
        if (!IsOwner) return;
        HandleInteraction();
    }
    private void HandleInteraction()
    {
        if (_isInteracting)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                _wheelRotator.SetInput();
                _isInteracting = false;
                //GetComponent<Collider>().material = normalMaterial;
            }

            return;
        }

        if (CheckInteraction())
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                _wheelRotator = CheckInteraction();
                _wheelRotator.SetInput();
                _isInteracting = true;
                //GetComponent<Collider>().material = interactionMaterial;
            }
        }
    }
    private WheelRotator CheckInteraction()
    {
        RaycastHit hit;

        if (Physics.Raycast(cam.transform.position, cam.transform.forward, out hit, 2, interactableLayerMask))
        {
            return hit.transform.GetComponent<WheelRotator>();
        }

        return null;
    }
}