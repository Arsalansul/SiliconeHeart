using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class MapConfig
{
    public List<CompletedBuilding> completedBuildings = new List<CompletedBuilding>();
}

[System.Serializable]
public class CompletedBuilding
{
    public string id;
    public Vector3 position;
}