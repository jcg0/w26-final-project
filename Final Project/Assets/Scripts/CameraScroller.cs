using UnityEngine;

[RequireComponent(typeof(Camera))]
// Keeps the camera in a simple top-down view and lets the player pan around the map.
public class CameraScroller : MonoBehaviour
{
    [SerializeField] private float panSpeed = 12f;
    [SerializeField] private float panBorderThickness = 20f;
    [SerializeField] private float cameraHeight = 10f;
    [SerializeField] private float orthographicSize = 6f;
    [SerializeField] private bool centerOnBattlefieldAtStart = true;

    private void Start()
    {
        Camera sceneCamera = GetComponent<Camera>();

        // A top-down strategy view is easiest to read with an orthographic camera.
        sceneCamera.orthographic = true;
        sceneCamera.orthographicSize = orthographicSize;

        Vector3 pos = transform.position;
        pos.y = cameraHeight;

        if (centerOnBattlefieldAtStart)
        {
            HexBoard board = Object.FindFirstObjectByType<HexBoard>();
            if (board != null)
            {
                Vector3 battlefieldCenter = board.GetBattlefieldCenter();
                pos.x = battlefieldCenter.x;
                pos.z = battlefieldCenter.z;
            }
        }

        transform.position = pos;
        transform.rotation = Quaternion.Euler(90f, 0f, 0f);
    }

    private void Update()
    {
        // Move only across the map plane and keep the camera height fixed.
        Vector3 pos = transform.position;

        if (Input.mousePosition.x >= Screen.width - panBorderThickness)
        {
            pos.x += panSpeed * Time.deltaTime;
        }

        if (Input.mousePosition.x <= panBorderThickness)
        {
            pos.x -= panSpeed * Time.deltaTime;
        }

        if (Input.mousePosition.y >= Screen.height - panBorderThickness)
        {
            pos.z += panSpeed * Time.deltaTime;
        }

        if (Input.mousePosition.y <= panBorderThickness)
        {
            pos.z -= panSpeed * Time.deltaTime;
        }

        if (Input.GetKey(KeyCode.W))
        {
            pos.z += panSpeed * Time.deltaTime;
        }

        if (Input.GetKey(KeyCode.S))
        {
            pos.z -= panSpeed * Time.deltaTime;
        }

        if (Input.GetKey(KeyCode.A))
        {
            pos.x -= panSpeed * Time.deltaTime;
        }

        if (Input.GetKey(KeyCode.D))
        {
            pos.x += panSpeed * Time.deltaTime;
        }

        pos.y = cameraHeight;
        transform.position = pos;
    }
}
