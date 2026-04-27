using UnityEngine;

public class PipeSpawnScript : MonoBehaviour
{
    public GameObject pipe;
    // how many seconds it should be between spawns
    public float spawnRate = 2; 
    // the number that counts up, private bc we won't be changing it anywhere
    private float timer = 0;
    public float heightOffset = 10;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spawnPipe();
    }

    // Update is called once per frame
    void Update()
    {
        // if timer is less than spawnrate, count timer up by one
        if (timer < spawnRate)
        {
            // timer += Time.deltaTime;
            timer = timer + Time.deltaTime; // creates number that counts up every frame
        }
        // if not (timer met or exeeded spawn rate) then spawn pipe and start timer again
        else
        {
            spawnPipe();
            timer = 0;
        }
            
    }
    void spawnPipe()
    {
        float lowestPoint = transform.position.y - heightOffset;
        float highestPoint = transform.position.y + heightOffset;

        Instantiate(pipe, new Vector3(transform.position.x, Random.Range(lowestPoint,highestPoint), 0), transform.rotation);
    }
}
