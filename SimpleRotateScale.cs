using UnityEngine;

public class SimpleRotateScale : MonoBehaviour
{
    private float rotationSpeed = 0.2f;
    private float scaleSpeed = 0.005f;

    void Update()
    {
        if (Input.touchCount == 1)
        {
            Touch t = Input.GetTouch(0);
            if (t.phase == TouchPhase.Moved)
            {
                float rotY = -t.deltaPosition.x * rotationSpeed;
                transform.Rotate(0f, rotY, 0f, Space.World);
            }
        }
        else if (Input.touchCount == 2)
        {
            Touch t1 = Input.GetTouch(0);
            Touch t2 = Input.GetTouch(1);
            float prevDistance = (t1.position - t1.deltaPosition - (t2.position - t2.deltaPosition)).magnitude;
            float currentDistance = (t1.position - t2.position).magnitude;
            float difference = currentDistance - prevDistance;
            float newScale = Mathf.Clamp(transform.localScale.x + difference * scaleSpeed, 0.05f, 3f);
            transform.localScale = Vector3.one * newScale;
        }
    }
}