using System.Collections.Generic;
using UnityEngine;

public enum BirdName
{
    blue,
    red,
    yellow,
}

public class BirdController : MonoBehaviour
{
    public BirdName birdName;
    public List<Bird> lsBird = new();
    public Transform startPosBird;
    public void Init()
    {
        SpawnBird();
    }

    private void SpawnBird()
    {
        var birdClone = Instantiate(GetBirdByName());
        birdClone.transform.position = startPosBird.position;
        Debug.Log(birdClone.name);
    }

    private Bird GetBirdByName()
    {
        foreach (var bird in lsBird)
        {
            if(bird.BirdName == birdName) 
            {
                return bird;
            }
        }
        return null;
    }
}

