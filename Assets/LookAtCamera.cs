using UnityEngine;

public class ARMenuLookAtCamera : MonoBehaviour
{
    void LateUpdate()
    {
        if (Camera.main == null) return;

        transform.LookAt(Camera.main.transform);
        transform.Rotate(0, 180, 0); // corrige espejo
    }
}

