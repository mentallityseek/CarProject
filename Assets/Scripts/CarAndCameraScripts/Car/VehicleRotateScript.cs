using UnityEngine;

class VehicleRotateScript : Car
{
    [Header("Vehicle Settings")]
    protected override float _enginePower { get { return 3500f; } }

    protected override float _carHealth { get { return 80f; } }

    private float _currentHealth;


    protected override float _wheelMaxAngle { get { return 25f; } }

    [Header("Physx wheels")]
    

    [SerializeField] Transform _transformLR; //поля трансформации колес
    [SerializeField] Transform _transformLB; //поля трансформации колес
    [SerializeField] Transform _transformRR; //поля трансформации колес
    [SerializeField] Transform _transformRB; //поля трансформации колес

    [Header("Collider Wheels")]

    [SerializeField] WheelCollider _colliderLR; //поля коллайдера колес
    [SerializeField] WheelCollider _colliderLB; //поля коллайдера колес
    [SerializeField] WheelCollider _colliderRR; //поля коллайдера колес
    [SerializeField] WheelCollider _colliderRB; //поля коллайдера колес

    protected override void Drive()
    {
        _colliderLR.motorTorque = Input.GetAxis("Vertical") * _enginePower; 
        _colliderRR.motorTorque = Input.GetAxis("Vertical") * _enginePower;

        if (Input.GetKey(KeyCode.Space)) 
        {
            _colliderLR.brakeTorque = 3000f;
            _colliderRB.brakeTorque = 3000f;
            _colliderRR.brakeTorque = 3000f;
            _colliderLB.brakeTorque = 3000f;
        }
        else 
        {
            _colliderLR.brakeTorque = 0f;
            _colliderRB.brakeTorque = 0f;
            _colliderRR.brakeTorque = 0f;
            _colliderLB.brakeTorque = 0f;
        }

        _colliderLR.steerAngle = _wheelMaxAngle * Input.GetAxis("Horizontal"); //поворот коллайдеров колес
        _colliderRR.steerAngle = _wheelMaxAngle * Input.GetAxis("Horizontal"); //поворот коллайдеров колес


    }

    protected override void WheelRotate(WheelCollider collider, Transform transform)
    {
        base.WheelRotate(collider, transform);
    }

    public override void TakeDamage(int Damage)
    {
        _currentHealth -= Damage;
        if(_currentHealth <= 0)
        {
            SaveCameraBeforeDestruction();
            Destroy(gameObject);
        }

    }

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        _currentHealth = _carHealth;
        
    }

    
    void FixedUpdate()
    {
        Drive();

        WheelRotate(_colliderLR, _transformLR);
        WheelRotate(_colliderRB, _transformRB);
        WheelRotate(_colliderLB, _transformLB);
        WheelRotate(_colliderRR, _transformRR);
    }

    public override float CurrentHealth 
    {
        get => _currentHealth;
        set => _currentHealth = value;
    }
}
