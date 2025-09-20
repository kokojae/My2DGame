using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float smoothSpeed = 0.125f;
    [SerializeField] private Vector3 offset = new Vector3(0, 1, -10);

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    void LateUpdate()
    {
        if (target == null)
            return;

        // 목표 위치 계산
        Vector3 desiredPosition =
        target.position + offset;

        // 부드러운 이동
        Vector3 smoothedPosition = Vector3.Lerp(
        transform.position,
        desiredPosition,
        smoothSpeed
        );

        transform.position = smoothedPosition;
    }

}
