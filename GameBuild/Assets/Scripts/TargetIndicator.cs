using UnityEngine;
using UnityEngine.UI;

public class TargetIndicator : MonoBehaviour
{
    public Transform target;         // The GolfManager will assign this
    public float edgeBuffer = 50f;   // How far from the screen edge?

    private RectTransform rectTransform;
    private Image arrowImage;
    private Camera mainCamera;

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        arrowImage = GetComponent<Image>();
        mainCamera = Camera.main;

        // Hide by default
        if (arrowImage != null) arrowImage.enabled = false;
    }

    void Update()
    {
        if (target == null || arrowImage == null)
        {
            arrowImage.enabled = false;
            return;
        }

        // 1. Convert World Position to Screen Position
        Vector3 screenPos = mainCamera.WorldToScreenPoint(target.position);

        // 2. Check if it is BEHIND the camera
        bool isBehind = screenPos.z < 0;

        // 3. Check if it is OFF-SCREEN
        // (0,0 is bottom-left, Screen.width,Screen.height is top-right)
        bool isOffScreen = isBehind ||
                           screenPos.x <= edgeBuffer ||
                           screenPos.x >= Screen.width - edgeBuffer ||
                           screenPos.y <= edgeBuffer ||
                           screenPos.y >= Screen.height - edgeBuffer;

        if (isOffScreen)
        {
            ShowIndicator(screenPos, isBehind);
        }
        else
        {
            // If on screen, hide the arrow
            arrowImage.enabled = false;
        }
    }

    void ShowIndicator(Vector3 screenPos, bool isBehind)
    {
        arrowImage.enabled = true;

        Vector3 screenCenter = new Vector3(Screen.width, Screen.height, 0) / 2;

        // Calculate Direction from Center to Target
        Vector3 dir = screenPos - screenCenter;

        // FLIP logic: If the target is behind us, the screenPos inverts, 
        // so we must flip the direction vector to point correctly.
        if (isBehind)
        {
            dir *= -1;
        }

        // 1. ROTATE the arrow to point in that direction
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        rectTransform.rotation = Quaternion.Euler(0, 0, angle + 90);
        // Note: "- 90" assumes your arrow sprite points UP. If it points RIGHT, remove -90.

        // 2. POSITION the arrow at the edge of the screen
        // We normalize the direction and push it out to the edge
        Vector3 clampedPos = screenCenter + dir.normalized * (Mathf.Min(Screen.width, Screen.height) / 2 - edgeBuffer);

        // (Optional: A more complex "Clamp to box" math exists, but this circular clamp is smoother)
        rectTransform.position = clampedPos;
    }
}