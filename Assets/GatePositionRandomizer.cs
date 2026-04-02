using UnityEngine;
using System.Collections;

public class GateTester : MonoBehaviour
{
    [Header("Random Range Settings")]
    public float minX = -5f;
    public float maxX = 5f;
    public float minZ = 2f;
    public float maxZ = 10f;

    [Header("Timer Settings")]
    [Range(0.5f, 5f)]
    public float interval = 2.0f; 
    public bool autoMove = true;


    void Start()
    {
        StartCoroutine(RandomizeRoutine());
        RandomizePosition();
    }

    IEnumerator RandomizeRoutine()
    {
        while (true) 
        {
            if (autoMove)
            {
                RandomizePosition();
            }
            yield return new WaitForSeconds(2);
        }
    }

    public void RandomizePosition()
    {
        float newX = Random.Range(minX, maxX);
        float newZ = Random.Range(minZ, maxZ);

        // Transform.position refers to the object this script is attached to
        transform.position = new Vector3(newX, transform.position.y, newZ);
        
        Debug.Log($"Gate moved to: {transform.position}");
    }

    // Optional: Press 'R' while the game is running to test the movement
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            RandomizePosition();
        }
    }
}