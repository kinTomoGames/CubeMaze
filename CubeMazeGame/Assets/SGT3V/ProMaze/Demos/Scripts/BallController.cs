using UnityEngine;

namespace SGT3V.ProMaze.Examples
{
    [RequireComponent(typeof(Rigidbody))]
    public class BallController : MonoBehaviour
    {
        [SerializeField] private Transform camera;

        private Rigidbody rigidbody;
        private Vector3 motion;
        private float speed = 10;

        private void Start()
        {
            rigidbody = GetComponent<Rigidbody>();
        }

        private void Update()
        {
            motion.x = Input.GetAxis("Horizontal");
            motion.z = Input.GetAxis("Vertical");

            rigidbody.AddForce(motion * speed, ForceMode.Force);
        }

        private void LateUpdate()
        {
            camera.position = transform.position + new Vector3(0, 4, -2);
            camera.rotation = Quaternion.Euler(45, 0, 0);
        }
    }
}
