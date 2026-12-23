using UnityEngine;

public class AutoWires : MonoBehaviour {

    public Transform ceiling;          // Auto-finds "floor(5)" if left empty
    public int wireCount = 8;
    public float sideSpreadMin = 3.5f;
    public float sideSpreadMax = 8.0f;
    public float minSag = 0.8f;
    public float maxSag = 2.5f;

    private LineRenderer[] lines;
    private Vector3[] localStartPoints;
    private Vector3[] worldCeilingHits;
    private float[] wireSags;

    void Start () {
        // Automatically find "floor(5)" if not dragged into the Inspector
        if (ceiling == null) {
            GameObject foundCeiling = GameObject.Find("floor(5)");
            if (foundCeiling != null) {
                ceiling = foundCeiling.transform;
            }
        }

        // Measure exact visual bounds of the Xbox 360
        Renderer[] renderers = GetComponentsInChildren<Renderer>();
        Bounds xboxBounds = new Bounds(transform.position, Vector3.zero);
        bool hasBounds = false;
        foreach (Renderer r in renderers) {
            if (!(r is LineRenderer)) {
                if (!hasBounds) {
                    xboxBounds = r.bounds;
                    hasBounds = true;
                } else {
                    xboxBounds.Encapsulate(r.bounds);
                }
            }
        }

        // Get exact underside height and width limits of floor(5)
        float ceilingY = transform.position.y + 10f;
        Bounds ceilingBounds = new Bounds(transform.position, Vector3.one * 20f);
        if (ceiling != null) {
            Renderer ceilRend = ceiling.GetComponent<Renderer>();
            if (ceilRend != null) {
                ceilingBounds = ceilRend.bounds;
                ceilingY = ceilingBounds.min.y; // Exact bottom face of floor(5)
            } else {
                ceilingY = ceiling.position.y;
            }
        }

        lines = new LineRenderer[wireCount];
        localStartPoints = new Vector3[wireCount];
        worldCeilingHits = new Vector3[wireCount];
        wireSags = new float[wireCount];

        Material mat = new Material(Shader.Find("Unlit/Color"));
        mat.color = new Color(0.08f, 0.08f, 0.08f);

        for (int i = 0; i < wireCount; i++) {
            GameObject wireObj = new GameObject("AutoWire_" + i);
            wireObj.transform.parent = transform;

            LineRenderer lr = wireObj.AddComponent<LineRenderer>();
            lr.positionCount = 16;
            float thickness = Random.Range(0.05f, 0.12f);
            lr.startWidth = thickness;
            lr.endWidth = thickness;
            lr.material = mat;
            lines[i] = lr;

            // Plug into the top surface of the Xbox 360
            float worldX = Random.Range(xboxBounds.min.x + 0.1f, xboxBounds.max.x - 0.1f);
            float worldZ = Random.Range(xboxBounds.min.z + 0.1f, xboxBounds.max.z - 0.1f);
            Vector3 worldStart = new Vector3(worldX, xboxBounds.max.y, worldZ);
            localStartPoints[i] = transform.InverseTransformPoint(worldStart);

            // Angle outward toward the underside of floor(5)
            float sideDirX = (worldX >= xboxBounds.center.x) ? 1f : -1f;
            float sideDirZ = (worldZ >= xboxBounds.center.z) ? 1f : -1f;

            float targetX = Mathf.Clamp(worldX + Random.Range(sideSpreadMin, sideSpreadMax) * sideDirX, ceilingBounds.min.x + 0.5f, ceilingBounds.max.x - 0.5f);
            float targetZ = Mathf.Clamp(worldZ + Random.Range(sideSpreadMin, sideSpreadMax) * sideDirZ, ceilingBounds.min.z + 0.5f, ceilingBounds.max.z - 0.5f);

            worldCeilingHits[i] = new Vector3(targetX, ceilingY, targetZ);
            wireSags[i] = Random.Range(minSag, maxSag);
        }
    }

    void Update () {
        for (int i = 0; i < wireCount; i++) {
            Vector3 start = transform.TransformPoint(localStartPoints[i]);
            Vector3 end = worldCeilingHits[i];

            for (int p = 0; p < 16; p++) {
                float t = p / 15f;
                Vector3 pos = Vector3.Lerp(start, end, t);
                pos.y -= Mathf.Sin(t * Mathf.PI) * wireSags[i];
                lines[i].SetPosition(p, pos);
            }
        }
    }
}
