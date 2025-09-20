using UnityEngine;

public class ParallaxBackground : MonoBehaviour
{
    [SerializeField] private float parallaxFactor = 0.5f;
    private Transform cameraTransform;
    private Vector3 lastCameraPosition;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cameraTransform = Camera.main.transform;
        lastCameraPosition = cameraTransform.position;
    }

    // Update is called once per frame
    void Update()
    {

    }

    void LateUpdate()
    {
        Vector3 deltaMovement =
        cameraTransform.position - lastCameraPosition;

        transform.position += new Vector3(
        deltaMovement.x * parallaxFactor,
        deltaMovement.y * parallaxFactor * 0.5f,
        0
        );

        lastCameraPosition = cameraTransform.position;
    }

}
