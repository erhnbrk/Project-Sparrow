using UnityEngine;

public class WheelRotator : MonoBehaviour {
	public static WheelRotator Instance;

	[SerializeField] private float turningSpeed = 1f;
	[SerializeField] public float maxTurnAngle = 360;

	public float _angle {private set; get;}

	private bool _getInput = false;
	private BoatController _boatController;
	
	private void Awake() {
		if (Instance != null) Destroy(this);

		Instance = this;
	}

	private void Start() {
		_angle = 0;
		_boatController = FindObjectOfType<BoatController>();

	}

	// Update is called once per frame
	void Update() {
		if (_getInput)
		{
			HandleInput();
		}
			
	}

	public void SetInput()
	{
		_getInput = !_getInput;
	}
	
	private void HandleInput()
	{
		TurnShip(Input.GetAxis("Horizontal"));

		if (_boatController == null) return;
		//Forward Force
		if (Input.GetKey(KeyCode.W)) 
		{
			_boatController.GoForward();
		}
	}
	
	private void TurnShip(float input) {
		if ((_angle < -maxTurnAngle && input > 0) || (_angle > maxTurnAngle && input < 0) || (_angle <= maxTurnAngle && _angle >= -maxTurnAngle && input != 0)) {
			Vector3 turnAmt = Vector3.forward * input * turningSpeed * Time.deltaTime;
			_angle += turnAmt.z;
			transform.Rotate(-turnAmt, Space.Self);
		}
	}
	
}
