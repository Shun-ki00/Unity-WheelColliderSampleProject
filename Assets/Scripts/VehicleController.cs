using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class VehicleController : MonoBehaviour
{
    // 車両重心
    [SerializeField] private Transform _centerOfMass;
    // ホイールモデル
    [SerializeField] private GameObject _wheelObject;
    // ホイールコライダー
    [SerializeField] private WheelCollider[] _wheels;

    [Header("車両設定")]

    [SerializeField] float steerSpeed = 4f;   // 切り始めの速さ
    [SerializeField] float returnSpeed = 6f;  // 戻りの速さ

    //駆動させるタイヤ
    [SerializeField] private float[]_driveWheels = new float[] { 0f, 0f, 1.0f, 1.0f };
    //ハンドル操作で曲がるタイヤ
    [SerializeField] float[]_steerWheels = new float[] { 1.0f, 1.0f, 0f, 0f };
    
    [Space]
    //車のパワー
    [SerializeField] private float _accelPower = 1000f;
    //最大でハンドルが切れるタイヤの角度
    [SerializeField] private float _handleAngle = 45f;
    //ブレーキの力
    [SerializeField] private float _brakePower = 1000f;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI _speedText;
    

    private Rigidbody _rb = null;
    private PlayerInputSystem _playerInputSystem = null;
    private Transform[] _wheelObjects = null;

    private float _steering = 0.0f;
    private float _steeringCurrent = 0.0f;
    private float _accelerator = 0.0f;
    private float _brake = 0.0f;

    private void Awake()
    {
        _wheels = GetComponentsInChildren<WheelCollider>();
        _rb = this.GetComponent<Rigidbody>();

        // 重心設定
        _rb.centerOfMass = _centerOfMass.localPosition;

        // ホイール見た目オブジェクト設定
        if (_wheelObject != null)
        {
            GameObject wheels = new GameObject("Wheels");

            _wheelObjects = new Transform[_wheels.Length];

            for (int i = 0; i < _wheels.Length; i++)
            {
                var wheel = _wheels[i];

                var obj = Instantiate(
                    _wheelObject,
                    wheel.transform.position,
                    Quaternion.identity,
                    wheels.transform
                );

                obj.name = $"WheelMesh_{i}";
                _wheelObjects[i] = obj.transform;
            }

            wheels.transform.SetParent(this.transform.Find("Models"), false);
        }

        _playerInputSystem = new PlayerInputSystem();

        _playerInputSystem.Player.Steering.performed += OnSteering;
        _playerInputSystem.Player.Steering.canceled += OnSteering;
        _playerInputSystem.Player.Accelerator.performed += OnAccelerator;
        _playerInputSystem.Player.Accelerator.canceled += OnAccelerator;
        _playerInputSystem.Player.Brake.performed += OnBrake;
        _playerInputSystem.Player.Brake.canceled += OnBrake;

        // 有効化
        _playerInputSystem.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        // 入力がある方向へ切る / 入力が0ならセンターへ戻す
        float speed = Mathf.Abs(_steering) > 0.001f ? steerSpeed : returnSpeed;

        _steeringCurrent = Mathf.MoveTowards(
            _steeringCurrent,
            _steering,
            speed * Time.deltaTime
        );

        this.VehicleControll();

        if (_speedText == null) return;

        float speedMps = _rb.linearVelocity.magnitude;
        float speedKmph = speedMps * 3.6f;

        _speedText.text = $"{speedKmph:F0} km/h";
    }

    private void LateUpdate()
    {
        if(_wheelObjects == null) return;

        // ホイール見た目の更新
       for(int i = 0; i < _wheels.Length; i++)
       {
            this.UpdateWheelMesh(_wheels[i], _wheelObjects[i]);
       }
    }

    private void OnDestroy()
    {
       // 無効化
        _playerInputSystem?.Dispose();
    }

    private void OnSteering(InputAction.CallbackContext context)
    {
        _steering = context.ReadValue<float>();
    }

    private void OnAccelerator(InputAction.CallbackContext context)
    {
        _accelerator = context.ReadValue<float>();
    }

    private void OnBrake(InputAction.CallbackContext context)
    {
        _brake = context.ReadValue<float>();
    }

    private void VehicleControll()
    {
        for (int i = 0; i < _wheels.Length; i++)
        {
            _wheels[i].motorTorque = _accelerator * _driveWheels[i] * _accelPower;
            _wheels[i].steerAngle = _steeringCurrent * _steerWheels[i] * _handleAngle;
            _wheels[i].brakeTorque = _brake * _brakePower;
        }
    }

    private void UpdateWheelMesh(WheelCollider collider , Transform mesh)
    {
        if (mesh == null) return;

        Vector3 pos;
        Quaternion rot;
        collider.GetWorldPose(out pos, out rot);
        mesh.position = pos;
        mesh.rotation = rot;
    }
   
}
