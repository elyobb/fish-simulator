using UnityEngine;

public class TankSpawner : MonoBehaviour
{
    [SerializeField] private BoxCollider spawnArea;
    [SerializeField] private Transform sand;
    // Measured in tank-local units above the upper surface of the sand.
    [SerializeField, Min(0f)] private float heightAboveSand = 0.5f;

    public bool TryGetSpawnPosition(out Vector3 position)
    {
        position = default;
        if (!spawnArea || !sand || !sand.TryGetComponent<BoxCollider>(out var floor))
        {
            Debug.LogError("Assign the tank area and Sand with its BoxCollider.", this);
            return false;
        }

        // In Game.unity the tank collider covers just its center. The sand
        // spans the aquarium floor. Keep clear of the sides and front glass.
        var tank = spawnArea.transform;
        var surface = sand.TransformPoint(floor.center + Vector3.up * (floor.size.y * 0.5f));
        var center = tank.InverseTransformPoint(surface);
        float halfWidth = tank.InverseTransformVector(
            sand.TransformVector(Vector3.right * (floor.size.x * 0.5f))).magnitude;
        center.x += Random.Range(-0.85f, 0.85f) * halfWidth;
        center.y += heightAboveSand;
        center.z = spawnArea.center.z;
        position = tank.TransformPoint(center);
        return true;
    }
}
