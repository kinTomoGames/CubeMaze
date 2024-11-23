using UnityEngine;

namespace SGT3V.ProMaze.Examples
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private Vector2 pitchMinMax = new Vector2(-45, 45);
        [SerializeField] private float mouseSensitivity = 10;
        [SerializeField] private float walkSpeed = 2;
        [SerializeField] private Transform playerCamera;

        private float pitch;
        private float yaw;
        private Vector3 motion;
        private CharacterController characterController;

        private Vector3 currentRotation;
        private Vector3 currentVelocity;
        private readonly float smoothTime = 0.1f;

        private void Start()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            characterController = GetComponent<CharacterController>();
        }

        private void Update()
        {
            motion.x = Input.GetAxis("Horizontal");
            motion.z = Input.GetAxis("Vertical");

            Quaternion lookRotation = playerCamera.rotation;
            lookRotation.eulerAngles = new Vector3(0, lookRotation.eulerAngles.y, 0);
            motion = lookRotation * motion;

            characterController.Move(motion * (Time.deltaTime * walkSpeed));
        }

        private void LateUpdate()
        {
            RotateCam();
        }

        private void RotateCam()
        {
            yaw += Input.GetAxis("Mouse X") * mouseSensitivity;
            pitch -= Input.GetAxis("Mouse Y") * mouseSensitivity;
            pitch = Mathf.Clamp(pitch, pitchMinMax.x, pitchMinMax.y);

            currentRotation =
                Vector3.SmoothDamp(currentRotation, new Vector3(pitch, yaw), ref currentVelocity, smoothTime);
            playerCamera.eulerAngles = currentRotation;
        }
    }
}
