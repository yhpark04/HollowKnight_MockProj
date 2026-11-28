using UnityEngine;

public class BackgroundController : MonoBehaviour
{
    //private float startPos;
    private GameObject cam;
    private float lastCamX;
    public float parallaxEffect;

    
    private void Start()
    {
        //startPos = transform.position.x;
        cam = Camera.main.gameObject;
        lastCamX = cam.transform.position.x;
    }

    private void FixedUpdate()
    {
        float deltaX = cam.transform.position.x - lastCamX;

        transform.position += new Vector3(deltaX * (1 - parallaxEffect), 0, 0);
        lastCamX = cam.transform.position.x;
        //transform.position = new Vector3(startPos + distance, transform.position.y, transform.position.z);
    }
}
