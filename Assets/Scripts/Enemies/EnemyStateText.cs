using UnityEngine;

public class EnemyStateText : MonoBehaviour
{
    [SerializeField] private Camera targetCam;

    void LateUpdate()
    {
        if (!targetCam) targetCam = Camera.main;
        if (!targetCam) return;

        // El texto mira hacia la cámara
        transform.rotation = Quaternion.LookRotation(transform.position - targetCam.transform.position);
    }
}

