using Unity.Mathematics;
using UnityEngine;

[RequireComponent(typeof(CharacterInput))]
[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed;
    [SerializeField] private float jumpHeight;
    private CharacterInput _input;
    private CharacterController _controller;
    [SerializeField] private Detector _detector;

    private float _horizontalVelocity;
    private Vector3 _verticalVelocity;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _input = GetComponent<CharacterInput>();
        _controller = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 HorizontalMove = (moveSpeed * _input.inputMove.magnitude * Time.deltaTime) * transform.forward ;

        if (_detector.isTouched)
        {
            _verticalVelocity = Vector3.zero;
            if (_input.jumpInput)
            {
                _verticalVelocity = Vector3.up * Mathf.Sqrt((jumpHeight * -2f * Physics.gravity.y));
                _input.jumpInput = false;
            }
        }
        else
        {
            _verticalVelocity += Physics.gravity * Time.deltaTime;
        }
        
        _controller.Move(HorizontalMove);
        
        Quaternion Inputrotation = Quaternion.LookRotation(new Vector3(_input.inputMove.x,0, _input.inputMove.y),Vector3.up);
        Quaternion cameraRotation = Camera.main.transform.rotation;


        Quaternion rotation = Quaternion.Euler(0, cameraRotation.eulerAngles.y, 0) * Inputrotation;
        _controller.Move(HorizontalMove * Time.deltaTime + _verticalVelocity *  Time.deltaTime);

        if (HorizontalMove.sqrMagnitude > 0.001f)
        {
            transform.rotation = Inputrotation;
        }
        
        
    }

    public void OnLandingBegin()
    {
        Debug.Log("is landing");
    }

    public void OnLandingEnd()
    {
        
    }
}
