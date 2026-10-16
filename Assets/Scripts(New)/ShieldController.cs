using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(LineRenderer))] //Line renderer will be replaced by an asset in the future
[RequireComponent(typeof(EdgeCollider2D))]
public class ShieldController : MonoBehaviour
{
    [Header("Dependencies")]
    [SerializeField] private Transform core; //Parent object of the main shield

    [Header("Shield Geometry")]
    private float radius = 1.5f;
    [SerializeField] private float arcAngleDegrees = 40f;
    [SerializeField] private int segmentCount = 20;
    [SerializeField] private float lineWidth = 5f;

    [Header("Movement")]
    private float rotationSpeed = 120f;

    [Header("Other")]
    private LineRenderer lineRenderer;
    private EdgeCollider2D edgeCollider;
    private float currentOrbitAngle = 0f;
    private PlayerControls controls;
    private float rotateInput;
    [SerializeField] private ShieldData data;

    private void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.useWorldSpace = true;
        lineRenderer.loop = false;
        lineRenderer.startWidth = lineWidth;
        lineRenderer.endWidth = lineWidth;

        edgeCollider = GetComponent<EdgeCollider2D>();
        edgeCollider.edgeRadius = lineWidth / 2f;

        controls = new PlayerControls();
    }

    private void OnEnable()
    {
        controls.Gameplay.RotateShield.performed += OnRotateInput;
        controls.Gameplay.RotateShield.canceled += OnRotateInput;
        controls.Gameplay.Enable();

        data.shieldRadiusChangeEvent.AddListener(ChangeRadius);
        data.shieldRotSpeedChangeEvent.AddListener(ChangeRotationSpeed);
    }

    private void OnDisable()
    {
        controls.Gameplay.RotateShield.performed -= OnRotateInput;
        controls.Gameplay.RotateShield.canceled -= OnRotateInput;
        controls.Gameplay.Disable();

        data.shieldRadiusChangeEvent.RemoveListener(ChangeRadius);
        data.shieldRotSpeedChangeEvent.RemoveListener(ChangeRotationSpeed);
    }

    private void Update()
    {
        currentOrbitAngle += rotateInput * rotationSpeed * Time.deltaTime;
        currentOrbitAngle = (currentOrbitAngle % 360f + 360f) % 360f;
        UpdateShieldShape();
    }

    private void ChangeRadius(float r) => radius = r;
    private void ChangeRotationSpeed(float s) => rotationSpeed = s;

    public void OnRotateInput(InputAction.CallbackContext context) => rotateInput = context.ReadValue<float>();

    private void UpdateShieldShape()
    {
        Vector3 corePos = core != null ? core.position : Vector3.zero;

        lineRenderer.positionCount = segmentCount;
        Vector2[] colliderPoints = new Vector2[segmentCount];

        float halfArc = arcAngleDegrees / 2f;

        for (int i = 0; i < segmentCount; i++)
        {
            //Interpolate across the arc, centered on currentOrbitAngle
            float t = (float)i / (segmentCount - 1);
            float angleDegrees = currentOrbitAngle - halfArc + (arcAngleDegrees * t);
            float angleRadians = angleDegrees * Mathf.Deg2Rad;

            //0 degrees = straigth up. Positive angle rotates clockwise.
            float x = Mathf.Sin(angleRadians) * radius;
            float y = Mathf.Cos(angleRadians) * radius;

            Vector3 worldPoint = corePos + new Vector3(x, y, 0f);
            lineRenderer.SetPosition(i, worldPoint);

            //Edgecollider2d points are in LOCAL space, so convert from world to local
            colliderPoints[i] = transform.InverseTransformPoint(worldPoint);
        }

        edgeCollider.points = colliderPoints;
    }
}
