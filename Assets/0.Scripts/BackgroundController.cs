using UnityEngine;

public class BackgroundController : MonoBehaviour
{
    private float startPos;
    private GameObject cam;
    public float parallaxEffect;

    
    private void Start()
    {
        startPos = transform.position.x;
        cam = Camera.main.gameObject;
    }

    private void FixedUpdate()
    {
        float distance = cam.transform.position.x * parallaxEffect;

        transform.position = new Vector3(startPos + distance, transform.position.y, transform.position.z);
    }
}
