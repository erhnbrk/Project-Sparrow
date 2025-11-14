using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BoatController : MonoBehaviour
{
	
    private Rigidbody rigidbody;

	[SerializeField] private float ForwardForce = 10;
	[SerializeField] private float TurningTorque = 50;

    // Start is called before the first frame update
    private void Awake()
    {
        rigidbody = GetComponent<Rigidbody>();
        rigidbody.interpolation = RigidbodyInterpolation.Interpolate;
        rigidbody.isKinematic = false;
    }
    
    public void GoForward()
    {
        rigidbody.AddForce(transform.forward * ForwardForce, ForceMode.Acceleration);

        Vector3 torque = torque = new Vector3(0, TurningTorque * WheelRotator.Instance._angle, 0);
        rigidbody.AddTorque(torque);
    }
}
