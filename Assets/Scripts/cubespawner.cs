using UnityEngine;

public class cubespawner : MonoBehaviour
{
    public GameObject cube_prefab;
    public MeshRenderer plane;

    private float max_height = 2f;

    public void spawnCube()
    {
        Bounds bounds = plane.bounds;

        float randomX = Random.Range(bounds.min.x, bounds.max.x);
        float randomZ = Random.Range(bounds.min.z, bounds.max.z);

        // 3. Set the position (using the plane's Y center + your offset)
        Vector3 spawnPos = new Vector3(randomX, bounds.center.y + Random.Range(1f, max_height) , randomZ);

        // 4. Instantiate the cube
        Instantiate(cube_prefab, spawnPos, Random.rotationUniform);

    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
