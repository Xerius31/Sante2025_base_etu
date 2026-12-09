
using System;
using UnityEngine;

public class raycasting : MonoBehaviour
{
    /* --- Raycast --- */

    public float distance = 2f;
    public int numberOfRays = 90;
    public float ratioMin = 0.15f;

    /* --- Vibration --- */

    public int max_intensity = 140;
    public bool useMock = true;
    private VibrationManager vibManager;
    public int duration = 200;

    private bool isVibrating = false;

    /* --- Choice logic --- */

    private Directions? last_direction = null;

    [Range(0, 100)]
    public int seuil_min = 20;

    [Range(0, 100)]
    public int seuil_critique = 80;

    private int[] currentIntensities = { 0, 0, 0, 0 };

    /* --- Direction selection --- */

    public Directions? Chose(int[] intensities)
    {
        Directions? nextDirection = null;
        int maxIntensity = seuil_min * max_intensity / 100;

        foreach (Directions dir in Enum.GetValues(typeof(Directions)))
        {
            if (intensities[(int)dir] <= seuil_min * max_intensity / 100)
                continue;

            // Prefer a different direction from the previous vibration.
            if (last_direction.HasValue &&
                dir == last_direction.Value)
                continue;

            if (intensities[(int)dir] > maxIntensity)
            {
                maxIntensity = intensities[(int)dir];
                nextDirection = dir;
            }
        }

        // An alternative obstacle was found.
        if (nextDirection.HasValue)
        {
            last_direction = nextDirection;
            return nextDirection;
        }

        // Keep the previous direction if it is still detected.
        if (last_direction.HasValue &&
            intensities[(int)last_direction.Value] > seuil_min * max_intensity / 100)
        {
            return last_direction;
        }

        // No obstacle detected.
        last_direction = null;
        return null;
    }

    public bool IsContinue(Directions dir, int[] intensities)
    {
        return intensities[(int)dir] > seuil_critique * max_intensity / 100;
    }

    /* --- Unity functions --- */

    public void Start()
    {
        vibManager = new VibrationManager(useMock, duration);
        vibManager.InitDriver();
    }

    void OnApplicationQuit()
    {
        if (vibManager != null)
        {
            vibManager.Disconnect();
            vibManager = null;
        }

        isVibrating = false;
        last_direction = null;
    }

    void FixedUpdate()
    {
        if (numberOfRays <= 0 || distance <= 0)
            return;

        int[] nbOfRaysTrigger = { 0, 0, 0, 0 };

        float[] distMin =
        {
            Mathf.Infinity,
            Mathf.Infinity,
            Mathf.Infinity,
            Mathf.Infinity
        };

        // Visualize sector boundaries.
        Debug.DrawRay(transform.position,
            transform.TransformDirection(Vector3.forward) * distance * 1.1f,
            Color.red);

        Debug.DrawRay(transform.position,
            transform.TransformDirection(Vector3.back) * distance * 1.1f,
            Color.red);

        Debug.DrawRay(transform.position,
            transform.TransformDirection(Vector3.right) * distance * 1.1f,
            Color.red);

        Debug.DrawRay(transform.position,
            transform.TransformDirection(Vector3.left) * distance * 1.1f,
            Color.red);

        float ratio = 360f / numberOfRays;

        for (int i = 0; i < numberOfRays; i++)
        {
            RaycastHit hit;

            Vector3 localDirection =
                Quaternion.Euler(0f, i * ratio, 0f) * Vector3.forward;

            // Convert local direction to world direction only once.
            Vector3 direction =
                transform.TransformDirection(localDirection).normalized;

            if (Physics.Raycast(transform.position, direction, out hit, distance))
            {
                int dir = AffectDirection(localDirection);

                nbOfRaysTrigger[dir]++;

                distMin[dir] = Mathf.Min(distMin[dir], hit.distance);

                Debug.DrawRay(transform.position, direction * hit.distance, Color.yellow);
            }
            else
            {
                Debug.DrawRay(transform.position, direction * distance, Color.white);
            }
        }

        // Calculate obstacle intensities.
        int[] intensities = { 0, 0, 0, 0 };

        int minRays = Mathf.Max(1, Mathf.CeilToInt(Mathf.Clamp01(ratioMin) * numberOfRays / 4f));

        for (int i = 0; i < 4; i++)
        {
            if (nbOfRaysTrigger[i] >= minRays)
            {
                float normalizedDistance = distMin[i] / distance;

                intensities[i] = Mathf.Clamp(
                    (int)(max_intensity *
                    (1f - normalizedDistance * normalizedDistance)),
                    0,
                    max_intensity
                );
            }
        }

        currentIntensities = intensities;

        if (!isVibrating)
        {
            PlayNextVibration();
        }
    }

    /* --- Alternating vibration logic --- */


    private async void PlayNextVibration()
    {
        if (isVibrating || vibManager == null)
            return;

        Directions? dir = Chose(currentIntensities);

        // No obstacle detected: stop the sequence.
        if (!dir.HasValue)
        {
            last_direction = null;
            return;
        }

        int[] newInt = { 0, 0, 0, 0 };
        newInt[(int)dir.Value] = currentIntensities[(int)dir.Value];

        isVibrating = true;

        try
        {
            Debug.Log($"Starting vibration: {dir.Value}");

            if (IsContinue(dir.Value, newInt))
                await vibManager.playContinue(newInt);
            else
                await vibManager.playOne(newInt);
        }
        catch (Exception e)
        {
            Debug.LogError($"Vibration error: {e}");
        }
        finally
        {
            isVibrating = false;
        }

        // Only restart if an obstacle is still detected.
        bool obstacleDetected = false;

        foreach (int intensity in currentIntensities)
        {
            if (intensity > seuil_min)
            {
                obstacleDetected = true;
                break;
            }
        }

        if (obstacleDetected)
            PlayNextVibration();
        else
            last_direction = null;
    }

    /* --- Direction classification (vector3 to Direction) --- */

    int AffectDirection(Vector3 localDirection)
    {
        if (localDirection.z > 0)
        {
            if (localDirection.z > Mathf.Abs(localDirection.x))
                return (int)Directions.FORWARD;

            return localDirection.x > 0 ? (int)Directions.RIGHT : (int)Directions.LEFT;
        }
        else
        {
            if (Mathf.Abs(localDirection.z) > Mathf.Abs(localDirection.x))
                return (int)Directions.BACK;

            return localDirection.x > 0 ? (int)Directions.RIGHT : (int)Directions.LEFT;
        }
    }
}

public enum Directions { FORWARD, BACK, RIGHT, LEFT }
