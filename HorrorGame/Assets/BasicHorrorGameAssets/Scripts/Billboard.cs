using UnityEngine;

public class Billboard : MonoBehaviour
{
    // Update dipanggil setiap frame
    void LateUpdate()
    {
        // Mengatur rotasi objek agar selalu searah dengan rotasi kamera
        transform.LookAt(transform.position + Camera.main.transform.rotation * Vector3.forward,
                         Camera.main.transform.rotation * Vector3.up);
    }
}