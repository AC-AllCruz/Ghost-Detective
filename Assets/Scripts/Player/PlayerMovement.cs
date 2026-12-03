using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Rendering;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float walkSpeed = 4f;
    [SerializeField] private float runSpeed = 7f;


    [Header("References")]
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private CinemachineCamera CinemachineCamera;
    [SerializeField] private FlashlightController flashlight;

    [Header("Camera Setting")]
    [SerializeField] private float NormalLensField;
    [SerializeField] private float RunLensField;
    [SerializeField] private float UVLightLensField;

    [Header("Animation")]
    [SerializeField] private Animator animator;
    private Rigidbody rb;
    private Vector3 moveDir;
    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }
    private void Start()
    {
        if(CinemachineCamera != null) NormalLensField = CinemachineCamera.Lens.FieldOfView;
       
    
    }
    private void Update()
    {     
        HandleInput();
        UpdateAnimation();
    }
    private void FixedUpdate()
    {
        Move();
        UpdateCameraFOV();
    }

    private void UpdateAnimation()
    {
        float moveAmount = moveDir.magnitude;

        float value = 0f;

        if (moveAmount > 0.1f)
        {
            value = Input.GetAxisRaw("Vertical") >= 0
                ? 1f
                : -1f;
        }

        animator.SetFloat("MoveSpeed", value, 0.1f, Time.deltaTime);
    }

    private void HandleInput()
    {
        if (GameManager.instance.CurrentState != GameState.Playing) return;
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        Vector3 camForward = cameraTransform.forward;
        Vector3 camRight = cameraTransform.right;

        camForward.y = 0f;
        camRight.y = 0f;

        moveDir = camForward * vertical + camRight * horizontal;
        moveDir.Normalize();
    }

    private void Move()
    {
        if (GameManager.instance.CurrentState != GameState.Playing) return;
        float currentSpeed = Input.GetKey(KeyCode.LeftShift) ? runSpeed : walkSpeed; //กด shift เพื่อวิ่ง

        Vector3 targetposition = rb.position + moveDir * currentSpeed * Time.fixedDeltaTime;
        rb.MovePosition(targetposition);
    }
   
    private void UpdateCameraFOV()
    {
        if (GameManager.instance.CurrentState != GameState.Playing) return;
        if (CinemachineCamera != null && flashlight != null)
        {
            float targetFOV = NormalLensField;

            if (Input.GetKey(KeyCode.LeftShift))
            {
                targetFOV = RunLensField;
            }
            
            if (flashlight != null && flashlight.IsUVMode)
            {
                targetFOV = UVLightLensField;
            }

            CinemachineCamera.Lens.FieldOfView = Mathf.Lerp(CinemachineCamera.Lens.FieldOfView, targetFOV, Time.deltaTime * 5f);
        }
    }
}