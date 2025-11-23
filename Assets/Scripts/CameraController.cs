using UnityEngine;
using Unity.Cinemachine;
using UnityEngine.InputSystem;


public class CameraController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private float rotationSpeed = 100f;

    private Transform controllerTransform;
    private Vector3 inputMoveDirection;
    private Vector3 moveVector;
    private Vector3 rotationVector;

    private static bool Focused
    {
        get => Cursor.lockState == CursorLockMode.Locked;
        set
        {
            Cursor.lockState = value ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !value;
        }
    }

    private void Awake()
    {
        controllerTransform = transform;
    }

    private void Update()
    {
        HandleMovement();
        HandleRotation();
    }

    private void HandleMovement()
    {
        moveVector = (controllerTransform.forward * inputMoveDirection.z) + (controllerTransform.right * inputMoveDirection.x);
        controllerTransform.position += moveVector * (moveSpeed * Time.deltaTime);
    }

    private void HandleRotation()
    {
        controllerTransform.eulerAngles += rotationVector * (rotationSpeed * Time.deltaTime);
    }


    public void Move(InputAction.CallbackContext context)
    {
        if (!Focused) return;

        if (context.performed)
        {
            inputMoveDirection.x = context.ReadValue<Vector2>().x;
            inputMoveDirection.z = context.ReadValue<Vector2>().y;
        }

        if (context.canceled)
        {
            inputMoveDirection = Vector3.zero;
        }
    }

    public void Look(InputAction.CallbackContext context)
    {
        if (!Focused) return;

        if (context.performed)
        {
            rotationVector.y = context.ReadValue<Vector2>().x;
            rotationVector.x = -context.ReadValue<Vector2>().y;
        }

        if (context.canceled)
        {
            rotationVector = Vector3.zero;
        }
    }

    public void Unfocus(InputAction.CallbackContext context)
    {

        if (context.performed)
        {
            Focused = false;
        }
    }

    public void Focus(InputAction.CallbackContext context)
    {

        if (context.performed)
        {
            Focused = true;
        }
    }
}
