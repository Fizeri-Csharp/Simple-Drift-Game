using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Roads List", menuName = "MoonCsharp/Create Roads List",order = 1)]
public class RoadsList : ScriptableObject
{
    public List<Road> roads_List = new(); 
}
[System.Serializable]
public class Road
{
    public string name;
    public Sprite Preview;
    public string SceneName;
}

