/*using UnityEngine;

public class ModelRotator : MonoBehaviour
{
    public float rotateSpeed = 5f;
    public GameObject targetObject;

    private bool isDragging = false;
    private Vector3 lastMousePosition;

    void Update()
    {
        // 射线检测，检查鼠标是否在当前管理的物体上
        if (Input.GetMouseButtonDown(0) && targetObject != null)
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                // 只有点击在目标物体上才开始拖拽
                if (hit.collider.gameObject == targetObject ||
                    hit.collider.transform.IsChildOf(targetObject.transform))
                {
                    isDragging = true;
                    lastMousePosition = Input.mousePosition;
                }
            }
        }
        else if (Input.GetMouseButtonUp(0))
        {
            isDragging = false;
        }

        if (isDragging && Input.GetMouseButton(0) && targetObject != null)
        {
            Vector3 delta = Input.mousePosition - lastMousePosition;
            float rotX = delta.x * rotateSpeed * Time.deltaTime;
            float rotY = delta.y * rotateSpeed * Time.deltaTime;
            targetObject.transform.Rotate(Vector3.up, -rotX, Space.World);
            targetObject.transform.Rotate(Vector3.right, rotY, Space.World);
            lastMousePosition = Input.mousePosition;
        }
    }
}
*/

using UnityEngine;

public class ModelRotator : MonoBehaviour
{
    public float rotateSpeed = 5f;
    private Vector3 lastMousePosition;
    private bool isDragging;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            isDragging = true;
            lastMousePosition = Input.mousePosition;
        }
        else if (Input.GetMouseButtonUp(0))
        {
            isDragging = false;
        }

        if (isDragging && Input.GetMouseButton(0))
        {
            Vector3 delta = Input.mousePosition - lastMousePosition;
            float rotX = delta.x * rotateSpeed * Time.deltaTime;
            float rotY = delta.y * rotateSpeed * Time.deltaTime;
            transform.Rotate(Vector3.up, -rotX, Space.World);
            transform.Rotate(Vector3.right, rotY, Space.World);
            lastMousePosition = Input.mousePosition;
        }
    }
}