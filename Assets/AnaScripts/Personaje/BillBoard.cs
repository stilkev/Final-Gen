using UnityEngine;

public class BillBoard : MonoBehaviour
{
    [SerializeField] float cameraForwardOffset = 1.8f;

    Vector3 baseLocalPosition;
    bool hasBasePosition;

    void Awake()
    {
        baseLocalPosition = transform.localPosition;
        hasBasePosition = true;
    }

    void LateUpdate()
    {
        Camera cam = Camera.main;
        if (cam == null) return;

        if (!hasBasePosition)
        {
            baseLocalPosition = transform.localPosition;
            hasBasePosition = true;
        }

        Vector3 anchorWorld = transform.parent != null
            ? transform.parent.TransformPoint(baseLocalPosition)
            : baseLocalPosition;

        transform.position = anchorWorld - cam.transform.forward * cameraForwardOffset;
        transform.rotation = cam.transform.rotation;
    }
}
