using UnityEngine;

public class AimRaycast : MonoBehaviour
{
    public Camera fpsCamera;
    public float rayDistance = 100f;
    public LayerMask hitLayer;

    public bool isHitEnemy;
    public RaycastHit hitInfo;

    void Update()
    {
        Ray ray = new Ray(
            fpsCamera.transform.position,
            fpsCamera.transform.forward
        );

        Debug.DrawRay(ray.origin, ray.direction * rayDistance, Color.red);

        if (Physics.Raycast(ray, out hitInfo, rayDistance, hitLayer))
        {
            isHitEnemy = hitInfo.collider.CompareTag("Enemy");
        }
        else
        {
            isHitEnemy = false;
        }
    }
}
