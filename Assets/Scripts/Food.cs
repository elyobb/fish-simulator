using UnityEngine;

// The scene's Food object is the single reusable serving.
// The three prefab assets supply sprites only. No clones or physics callbacks needed.
[RequireComponent(typeof(SpriteRenderer))]
public class Food : MonoBehaviour
{
    [SerializeField] private GameObject[] foodPrefabs;
    [SerializeField] private TankSpawner tankSpawner;
    public Fish fish;

    private SpriteRenderer visual;
    public bool IsServed { get; private set; }

    private void Awake()
    {
        visual = GetComponent<SpriteRenderer>();
        visual.enabled = false;
        if (TryGetComponent<Collider>(out var hitbox)) hitbox.enabled = false;
        if (TryGetComponent<Rigidbody>(out var body)) body.isKinematic = true;
    }

    public void SpawnFood()
    {
        if (IsServed) return;
        if (!fish || !tankSpawner || foodPrefabs == null || foodPrefabs.Length == 0)
        {
            Debug.LogError("Assign the scene fish, tank spawner and food prefabs.", this);
            return;
        }
        if (!fish.IsAlive()) return;

        var prefab = foodPrefabs[Random.Range(0, foodPrefabs.Length)];
        if (!prefab || !prefab.TryGetComponent<SpriteRenderer>(out var source) || !source.sprite)
        {
            Debug.LogError("Food prefab needs a SpriteRenderer with a sprite.", this);
            return;
        }

        if (!tankSpawner.TryGetSpawnPosition(out var position)) return;
        transform.position = position;
        visual.sprite = source.sprite;
        visual.enabled = true;
        IsServed = true;
        fish.SetFishFoodTarget(transform);
    }

    public void ClearServing()
    {
        IsServed = false;
        visual.enabled = false;
    }
}
