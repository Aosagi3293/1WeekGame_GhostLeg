using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class Line
{
    public Vector2 startPoints;
    public Vector2 endPoints;
}

public class MapManager : MonoBehaviour
{
    public static MapManager Instance;

    public List<Line> lines = new List<Line>();

    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for(int i = 0; i < lines.Count; i++)
        {
            
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
