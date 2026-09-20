using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(LineRenderer))]
[RequireComponent(typeof(EdgeCollider2D))]
public class ShieldController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform core;

    [Header("Shield Geometry")]
    [SerializeField] private float radius = 3f;
    [SerializeField] private float arcAngleDegrees = 40f;
    [SerializeField] private int segmentCount = 20;
    [SerializeField] private float lineWidth = .2f;

    [Header("Movement")]
    [SerializeField] private float rotationSpeed = 120f;

    private LineRenderer lineRenderer;
    private EdgeCollider2D edgeCollider;
    private float currentOrbitAngle = 0f;

    private PlayerControls controls;
    private float rotateInput; // -1 (full CCW) to +1 (full CW), from keyboard or stick

    private void Awake()
    {
        Debug.Log($"Keyboard: {Keyboard.current}");
        Debug.Log($"Gamepad: {Gamepad.current}");

        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.useWorldSpace = true;
        lineRenderer.loop = false;
        lineRenderer.startWidth = lineWidth;
        lineRenderer.endWidth = lineWidth;

        edgeCollider = GetComponent<EdgeCollider2D>();
        edgeCollider.edgeRadius = lineWidth / 2f; //Gives the thin edge some real thickness to collide with

        controls = new PlayerControls();
    }

    private void OnEnable()
    {
        Debug.Log("ShieldController OnEnable");

        controls.Gameplay.RotateShield.performed += OnRotateInput;
        controls.Gameplay.RotateShield.canceled += OnRotateInput;

        controls.Gameplay.Enable();

        Debug.Log($"Gameplay enabled: {controls.Gameplay.enabled}");
        Debug.Log($"RotateShield enabled: {controls.Gameplay.RotateShield.enabled}");
        Debug.Log($"RotateShield bindings: {controls.Gameplay.RotateShield.bindings.Count}");
    }

    private void OnDisable()
    {
        controls.Gameplay.RotateShield.performed -= OnRotateInput;
        controls.Gameplay.RotateShield.canceled -= OnRotateInput;
        controls.Gameplay.Disable();
        Debug.Log("ShieldController OnDisable");
    }

    public void OnRotateInput(InputAction.CallbackContext context)
    {
        rotateInput = context.ReadValue<float>();
        Debug.Log("Rotate Input Called");
    }

    private void Update()
    {
        

        currentOrbitAngle += rotateInput * rotationSpeed * Time.deltaTime;
        currentOrbitAngle = (currentOrbitAngle % 360f + 360f) % 360f;

        UpdateShieldShape();
    }

    // Tier effectValues on the Shield Size UpgradeData should be absolute radius
    // values (e.g. 3.5, 4.5, 6 - not multipliers like 1.2/1.5/2.0), since this sets
    // radius directly. Safe to call again after a save load without stacking.
    public void SetShieldSize(float newSize)
    {
        radius = newSize;
    }

    private void UpdateShieldShape()
    {
        Vector3 corePosition = core != null ? core.position : Vector3.zero;

        lineRenderer.positionCount = segmentCount;
        Vector2[] colliderPoints = new Vector2[segmentCount];

        float halfArc = arcAngleDegrees / 2f;

        for (int i = 0; i < segmentCount; i++)
        {
            //Interpolate across the arc, centered on currentOrbitAngle
            float t = (float)i / (segmentCount - 1);
            float angleDegrees = currentOrbitAngle - halfArc + (arcAngleDegrees * t);
            float angleRadians = angleDegrees * Mathf.Deg2Rad;

            //0 degrees = straight up. Positive angle rotates clockwise.
            float x = Mathf.Sin(angleRadians) * radius;
            float y = Mathf.Cos(angleRadians) * radius;

            Vector3 worldPoint = corePosition + new Vector3(x, y, 0f);
            lineRenderer.SetPosition(i, worldPoint);

            //Edgecollider2d points are in LOCAL space, so convert from world to local
            colliderPoints[i] = transform.InverseTransformPoint(worldPoint);
        }

        edgeCollider.points = colliderPoints;
    }
}