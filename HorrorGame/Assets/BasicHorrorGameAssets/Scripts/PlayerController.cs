using System.Collections;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public Camera playerCam;

    // Movement
    public float walkSpeed = 5f;
    public float runSpeed = 10f;
    public float gravity = 10f;

    // Camera Look
    public float lookSpeed = 2f;
    public float lookXLimit = 75f;

    // Run Camera Feel
    public float runFOVBoost = 10f;   // tambahan FOV saat lari
    public float fovSmooth = 8f;

    // Footsteps
    public AudioClip[] footstepSounds;
    public Transform footstepPoint;
    public AudioSource audioSource;

    Vector3 moveDirection;
    float rotationX;
    float rotationY;

    bool isWalking;
    bool footstepRunning;

    CharacterController controller;
    float baseFOV;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        baseFOV = playerCam.fieldOfView; // SIMPAN FOV NORMAL
    }

    void Update()
    {
        // ===== INPUT =====
        bool isRunning = Input.GetMouseButton(1); // RMB = RUN

        float speed = isRunning ? runSpeed : walkSpeed;

        float inputZ = Input.GetAxis("Vertical");
        float inputX = Input.GetAxis("Horizontal");

        Vector3 forward = transform.forward;
        Vector3 right = transform.right;

        moveDirection = (forward * inputZ + right * inputX) * speed;

        if (!controller.isGrounded)
            moveDirection.y -= gravity * Time.deltaTime;

        controller.Move(moveDirection * Time.deltaTime);

        // ===== CAMERA LOOK (RESPONSIVE FPS) =====
        rotationX -= Input.GetAxis("Mouse Y") * lookSpeed;
        rotationX = Mathf.Clamp(rotationX, -lookXLimit, lookXLimit);
        rotationY += Input.GetAxis("Mouse X") * lookSpeed;

        playerCam.transform.localRotation = Quaternion.Euler(rotationX, 0, 0);
        transform.rotation = Quaternion.Euler(0, rotationY, 0);

        // ===== RUN CAMERA FEEL (FOV MELEBAR, BUKAN ZOOM) =====
        float targetFOV = isRunning ? baseFOV + runFOVBoost : baseFOV;
        playerCam.fieldOfView = Mathf.Lerp(
            playerCam.fieldOfView,
            targetFOV,
            Time.deltaTime * fovSmooth
        );

        // ===== FOOTSTEP =====
        if ((inputX != 0 || inputZ != 0) && !isWalking && !footstepRunning)
        {
            isWalking = true;
            StartCoroutine(PlayFootsteps(isRunning ? 0.3f : 0.5f));
        }
        else if (inputX == 0 && inputZ == 0)
        {
            isWalking = false;
        }
    }

    IEnumerator PlayFootsteps(float delay)
    {
        footstepRunning = true;

        while (isWalking)
        {
            if (footstepSounds.Length > 0)
            {
                audioSource.transform.position = footstepPoint.position;
                audioSource.clip = footstepSounds[Random.Range(0, footstepSounds.Length)];
                audioSource.Play();
            }
            yield return new WaitForSeconds(delay);
        }

        footstepRunning = false;
    }
}
