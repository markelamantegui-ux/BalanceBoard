using System.Collections;
using UnityEngine;

public class PlatformTilter : MonoBehaviour
{
    [Header("Tilt Settings")]
    public float minAngle = 5f;      // minimum tilt in degrees
    public float maxAngle = 15f;     // maximum tilt in degrees
    public float tiltTime = 1.5f;    // time to rotate towards a tilt
    public float holdTime = 1f;      // time to hold the tilt
    public float pauseBetweenTilts = 0.5f; // time back at flat before next tilt

    private Quaternion baseRotation;

    private void Start()
    {
        baseRotation = transform.rotation;
        StartCoroutine(TiltLoop());
    }

    private IEnumerator TiltLoop()
    {
        while (true)
        {
            // 1) Pick a random cardinal axis: ±X or ±Z
            // 0 = +X, 1 = -X, 2 = +Z, 3 = -Z
            int dirIndex = Random.Range(0, 4);
            Vector3 axis;

            switch (dirIndex)
            {
                case 0: axis = Vector3.right; break;   // tilt "east"
                case 1: axis = Vector3.left; break;   // tilt "west"
                case 2: axis = Vector3.forward; break;   // tilt "north"
                default: axis = Vector3.back; break;   // tilt "south"
            }

            // 2) Choose random angle within range
            float angle = Random.Range(minAngle, maxAngle);

            // 3) Compute target rotation relative to base rotation
            Quaternion targetRotation = baseRotation * Quaternion.AngleAxis(angle, axis);

            // 4) Smoothly rotate from current to target
            float t = 0f;
            Quaternion startRot = transform.rotation;

            while (t < tiltTime)
            {
                t += Time.deltaTime;
                float lerp = Mathf.Clamp01(t / tiltTime);
                transform.rotation = Quaternion.Slerp(startRot, targetRotation, lerp);
                yield return null;
            }

            // 5) Hold that tilt
            yield return new WaitForSeconds(holdTime);

            // 6) Smoothly return to flat baseRotation
            t = 0f;
            startRot = transform.rotation;
            while (t < tiltTime)
            {
                t += Time.deltaTime;
                float lerp = Mathf.Clamp01(t / tiltTime);
                transform.rotation = Quaternion.Slerp(startRot, baseRotation, lerp);
                yield return null;
            }

            // 7) Short pause before next random tilt
            yield return new WaitForSeconds(pauseBetweenTilts);
        }
    }
}
