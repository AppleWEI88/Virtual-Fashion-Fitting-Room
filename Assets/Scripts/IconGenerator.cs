using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class IconGenerator : MonoBehaviour
{
    [System.Serializable]
    public class Entry { public GameObject item; public Image icon; }

    public Entry[] entries;
    public Transform facing;       // drag Ch26_nonPBR here
    public bool flipFront = false; // tick if icons show the back
    public int size = 128;
    public string layerName = "IconCapture";

    void Start() { StartCoroutine(Generate()); }

    static Bounds GetBounds(GameObject go)
    {
        bool first = true;
        Bounds total = new Bounds();
        foreach (var r in go.GetComponentsInChildren<Renderer>())
        {
            Bounds rb = r.bounds;
            var sk = r as SkinnedMeshRenderer;
            if (sk != null)
            {
                var m = new Mesh();
                sk.BakeMesh(m, true);
                var mat = Matrix4x4.TRS(sk.transform.position, sk.transform.rotation, Vector3.one);
                Bounds mb = m.bounds;
                bool f2 = true;
                for (int i = 0; i < 8; i++)
                {
                    Vector3 c = mb.center + Vector3.Scale(mb.extents,
                        new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1));
                    Vector3 w = mat.MultiplyPoint3x4(c);
                    if (f2) { rb = new Bounds(w, Vector3.zero); f2 = false; }
                    else rb.Encapsulate(w);
                }
                Destroy(m);
            }
            if (first) { total = rb; first = false; }
            else total.Encapsulate(rb);
        }
        return total;
    }

    IEnumerator Generate()
    {
        yield return null; // wait so OutfitManager finishes its own Start()
        int layer = LayerMask.NameToLayer(layerName);
        if (layer < 0) { Debug.LogWarning("Layer not found: " + layerName); yield break; }

        var rt = new RenderTexture(size, size, 16, RenderTextureFormat.ARGB32);
        var camGO = new GameObject("IconCam");
        var cam = camGO.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(1, 1, 1, 0);
        cam.cullingMask = 1 << layer;
        cam.orthographic = true;
        cam.targetTexture = rt;
        cam.enabled = false;

        foreach (var e in entries)
        {
            if (e.item == null || e.icon == null) continue;

            bool wasActive = e.item.activeSelf;
            e.item.SetActive(true);

            // move the item to the capture layer, remember the old layers
            var tr = e.item.GetComponentsInChildren<Transform>(true);
            var oldLayers = new int[tr.Length];
            for (int i = 0; i < tr.Length; i++)
            {
                oldLayers[i] = tr[i].gameObject.layer;
                tr[i].gameObject.layer = layer;
            }

            // frame the item from the front of the character
            Bounds b = GetBounds(e.item);
            float ext = Mathf.Max(b.extents.x, b.extents.y, b.extents.z);
            Vector3 front = (facing != null ? facing.forward : Vector3.forward);
            if (flipFront) front = -front;

            camGO.transform.position = b.center + front * (ext * 4f + 1f);
            camGO.transform.LookAt(b.center);
            cam.orthographicSize = ext * 1.15f;
            cam.nearClipPlane = 0.01f;
            cam.farClipPlane = ext * 10f + 10f;

            cam.enabled = true;
            yield return new WaitForEndOfFrame();
            cam.enabled = false;

            // copy the render texture into a sprite
            RenderTexture.active = rt;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.ReadPixels(new Rect(0, 0, size, size), 0, 0);
            tex.Apply();
            RenderTexture.active = null;

            e.icon.sprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
            e.icon.preserveAspect = true;

            // restore layers and the original active state
            for (int i = 0; i < tr.Length; i++) tr[i].gameObject.layer = oldLayers[i];
            e.item.SetActive(wasActive);
        }

        Destroy(camGO);
        rt.Release();
    }
}



