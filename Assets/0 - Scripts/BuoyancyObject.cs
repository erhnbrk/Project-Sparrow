using System.Collections.Generic;
using UnityEngine;

public class BuoyancyObject : MonoBehaviour
{
    public List<Transform> floaters;
    public float underwaterDrag = 3;
    public float underwaterAngularDrag = 1;
    public float airDrag = 0f;
    public float airAngularDrag = 0.05f;
    public float floatingPower = 15f;

    private Rigidbody _rb;
    private bool underwater;
    private WaterController _waterController;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        _waterController = WaterController.current;
    }

    private void FixedUpdate()
    {
        bool wasUnderwater = underwater;
        underwater = false;

        foreach (Transform floater in floaters)
        {
            float difference = floater.position.y - _waterController.getHeightAtPosition(floater.position);
            if (difference < 0)
            {
                _rb.AddForceAtPosition(Vector3.up * floatingPower * Mathf.Abs(difference), floater.position, ForceMode.Force);
                underwater = true;
            }
        }

        if (wasUnderwater != underwater)
        {
            SwitchState(underwater);
        }
    }

    private void SwitchState(bool isUnderwater)
    {
        _rb.linearDamping = isUnderwater ? underwaterDrag : airDrag;
        _rb.angularDamping = isUnderwater ? underwaterAngularDrag : airAngularDrag;
    }
}