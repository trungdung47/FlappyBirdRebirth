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
    public void Init()
    {
        SpawnBird();
    }

    private void SpawnBird()
    {
        var birdClone = Instantiate(GetBirdByName());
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

