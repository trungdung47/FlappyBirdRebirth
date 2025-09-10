using System.Collections.Generic;
using UnityEngine;


public class PipeController : MonoBehaviour
{
    public float speed;
    public Pipe pipePrefab;
    public Transform PosSpawn;
    public List<GameObject> lsPipe = new List<GameObject>();

    public void Init()
    {
        Invoke(nameof(SpawnPipe), 1f);
    }

    public void SpawnPipe()
    {
        var PipeClone = SimplePool2.Spawn(pipePrefab);
        PipeClone.transform.position = RandomY();
        PipeClone.InitSpeed(speed);
        Invoke(nameof(SpawnPipe), 1f);
    }

    private Vector3 RandomY()
    {
        float ranY = Random.Range(-1f, 4.5f);
        return
            PosSpawn.position = new Vector3(PosSpawn.position.x, ranY, PosSpawn.position.z);
    }
}