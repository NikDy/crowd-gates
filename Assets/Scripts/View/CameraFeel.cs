using CrowdGates.Crowds;
using CrowdGates.Track;
using UnityEngine;

namespace CrowdGates.View
{
    /// <summary>
    /// Camera feel on top of <see cref="CameraFollow"/>: steering roll,
    /// FOV kick on gate pass and a short shake on casualties.
    /// Runs after CameraFollow so position and rotation stay decoupled.
    /// </summary>
    [DefaultExecutionOrder(200)]
    public sealed class CameraFeel : MonoBehaviour
    {
        [SerializeField] private CrowdRunner runner;
        [SerializeField] private GateRow[] rows;
        [SerializeField] private Saw saw;
        [SerializeField] private float rollPerVelocity = 0.5f;
        [SerializeField] private float maxRoll = 5f;
        [SerializeField] private float rollSharpness = 6f;
        [SerializeField] private float fovKick = 4f;
        [SerializeField] private float fovDecay = 6f;
        [SerializeField] private float shakeAmplitude = 0.7f;
        [SerializeField] private float shakeDecay = 7f;

        private new Camera camera;
        private float baseFov;
        private Vector3 baseEuler;
        private float roll;
        private float kick;
        private float shake;

        private void Awake()
        {
            camera = GetComponent<Camera>();
            baseFov = camera.fieldOfView;
            baseEuler = transform.localEulerAngles;
        }

        private void OnEnable()
        {
            foreach (var row in rows)
                row.Passed += OnPassed;
            saw.Killed += OnKilled;
        }

        private void OnDisable()
        {
            foreach (var row in rows)
                row.Passed -= OnPassed;
            saw.Killed -= OnKilled;
        }

        private void OnPassed(Gate gate, GateEffect effect) => kick = fovKick;

        private void OnKilled(int count) => shake = shakeAmplitude * Mathf.Clamp01(count / 5f);

        private void LateUpdate()
        {
            var blend = 1f - Mathf.Exp(-rollSharpness * Time.deltaTime);
            var targetRoll = Mathf.Clamp(-runner.LateralVelocity * rollPerVelocity, -maxRoll, maxRoll);
            roll = Mathf.Lerp(roll, targetRoll, blend);
            kick = Mathf.Lerp(kick, 0f, 1f - Mathf.Exp(-fovDecay * Time.deltaTime));
            shake = Mathf.Lerp(shake, 0f, 1f - Mathf.Exp(-shakeDecay * Time.deltaTime));

            var shakeX = (Random.value - 0.5f) * shake;
            var shakeY = (Random.value - 0.5f) * shake;
            transform.localRotation = Quaternion.Euler(baseEuler.x + shakeX, baseEuler.y + shakeY, baseEuler.z + roll);
            camera.fieldOfView = baseFov + kick;
        }
    }
}