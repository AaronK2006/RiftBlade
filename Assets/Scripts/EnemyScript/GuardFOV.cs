using UnityEngine;
using UnityEngine.Rendering.Universal;

// Attach to a child GameObject on the guard (the FOV child).
// Draws the visible cone mesh and handles line-of-sight detection.
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class GuardFOV : MonoBehaviour
{
    [Header("Vision")]
    public float viewDistance = 5f;
    [Range(10f, 180f)] public float fovAngle = 90f;
    public LayerMask obstacleLayer;
    public LayerMask playerLayer;

    [Header("Cone Visual")]
    [SerializeField] private Color  coneColor       = new Color(1f, 0.95f, 0.4f, 0.22f);
    [SerializeField] private int    meshResolution   = 24;
    [SerializeField] private string sortingLayerName = "Default";
    [SerializeField] private int    sortingOrder     = 1;

    [Header("Light (URP 2D — optional)")]
    [SerializeField] private Light2D spotLight;

    private MeshFilter   _meshFilter;
    private MeshRenderer _meshRenderer;
    private Mesh         _mesh;

    // Read by GuardController every frame
    public Transform DetectedPlayer { get; private set; }

    private void Awake()
    {
        _meshFilter   = GetComponent<MeshFilter>();
        _meshRenderer = GetComponent<MeshRenderer>();

        Shader shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default")
                     ?? Shader.Find("Sprites/Default");

        _meshRenderer.material             = new Material(shader);
        _meshRenderer.material.color       = coneColor;
        _meshRenderer.sortingLayerName     = sortingLayerName;
        _meshRenderer.sortingOrder         = sortingOrder;

        _mesh = new Mesh { name = "GuardFOV" };
        _meshFilter.mesh = _mesh;

        if (spotLight != null)
            spotLight.pointLightOuterRadius = viewDistance;
    }

    private void LateUpdate()
    {
        RebuildMesh();
        DetectedPlayer = ScanForPlayer();
    }

    // Fan mesh that clips at walls
    private void RebuildMesh()
    {
        float half = fovAngle * 0.5f;
        float step = fovAngle / meshResolution;

        var verts = new Vector3[meshResolution + 2];
        var tris  = new int[meshResolution * 3];

        verts[0] = Vector3.zero;

        for (int i = 0; i <= meshResolution; i++)
        {
            float deg      = -half + step * i;
            float rad      = deg * Mathf.Deg2Rad;
            var   localDir = new Vector3(Mathf.Cos(rad), Mathf.Sin(rad), 0f);
            var   worldDir = transform.TransformDirection(localDir);

            RaycastHit2D hit = Physics2D.Raycast(transform.position, worldDir, viewDistance, obstacleLayer);
            float dist = hit ? hit.distance : viewDistance;

            verts[i + 1] = localDir * dist;
        }

        for (int i = 0; i < meshResolution; i++)
        {
            tris[i * 3]     = 0;
            tris[i * 3 + 1] = i + 1;
            tris[i * 3 + 2] = i + 2;
        }

        _mesh.Clear();
        _mesh.vertices  = verts;
        _mesh.triangles = tris;
        _mesh.RecalculateNormals();
    }

    // Returns player Transform if inside cone AND line-of-sight is clear
    private Transform ScanForPlayer()
    {
        var cols = Physics2D.OverlapCircleAll(transform.position, viewDistance, playerLayer);
        foreach (var col in cols)
        {
            Vector2 toPlayer = (col.transform.position - transform.position).normalized;
            float   angle    = Vector2.Angle(transform.right, toPlayer);

            if (angle <= fovAngle * 0.5f)
            {
                RaycastHit2D los = Physics2D.Linecast(transform.position, col.transform.position, obstacleLayer);
                if (!los) return col.transform;
            }
        }
        return null;
    }
}
