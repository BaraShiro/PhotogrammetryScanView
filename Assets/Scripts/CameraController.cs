using UnityEngine;
using Unity.Cinemachine;
using UnityEngine.InputSystem;


public class CameraController : MonoBehaviour
{
    private const int MIN_POS = -20;
    private const int MAX_POS = 20;

    public float moveSpeed = 10f;
    public float lookSensitivity = 1;

    private Transform controllerTransform;
    private Vector3 inputMoveDirection;
    private Vector2 inputRotationVector;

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
        ClampPosition();
    }

    private void HandleMovement()
    {
        Vector3 moveVector = (controllerTransform.forward * inputMoveDirection.z) +
                             (controllerTransform.right * inputMoveDirection.x) +
                             (controllerTransform.up * inputMoveDirection.y);
        controllerTransform.position += moveVector * (moveSpeed * Time.deltaTime);
    }

    private void HandleRotation()
    {
        Vector2 mouseDelta = inputRotationVector * lookSensitivity;
        Quaternion horiz = Quaternion.AngleAxis(mouseDelta.x, Vector3.up);
        Quaternion vert = Quaternion.AngleAxis(mouseDelta.y, Vector3.right);
        controllerTransform.rotation = horiz * controllerTransform.rotation * vert;
    }

    private void ClampPosition()
    {
        Vector3 clampedPosition = controllerTransform.position;
        clampedPosition.x = Mathf.Clamp(controllerTransform.position.x, MIN_POS, MAX_POS);
        clampedPosition.y = Mathf.Clamp(controllerTransform.position.y, MIN_POS, MAX_POS);
        clampedPosition.z = Mathf.Clamp(controllerTransform.position.z, MIN_POS, MAX_POS);

        controllerTransform.position = clampedPosition;
    }

    public void Move(InputAction.CallbackContext context)
    {
        if (!Focused)
        {
            return;
        }

        if (context.performed)
        {
            inputMoveDirection.x = context.ReadValue<Vector2>().x;
            inputMoveDirection.z = context.ReadValue<Vector2>().y;
        }

        if (context.canceled)
        {
            inputMoveDirection.x = 0;
            inputMoveDirection.z = 0;
        }
    }

    public void MoveVertically(InputAction.CallbackContext context)
    {
        if (!Focused)
        {
            return;
        }

        if (context.performed)
        {
            inputMoveDirection.y = context.ReadValue<float>();
        }

        if (context.canceled)
        {
            inputMoveDirection.y = 0;
        }
    }

    public void Look(InputAction.CallbackContext context)
    {
        if (!Focused)
        {
            return;
        }

        if (context.performed)
        {
            inputRotationVector.y = -context.ReadValue<Vector2>().y;
            inputRotationVector.x = context.ReadValue<Vector2>().x;
        }

        if (context.canceled)
        {
            inputRotationVector = Vector2.zero;
        }
    }

    public void Unfocus(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Focused = false;
            inputMoveDirection = Vector3.zero;
            inputRotationVector = Vector2.zero;
        }
    }

    public void Focus(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Focused = !Focused;
        }
    }
}
