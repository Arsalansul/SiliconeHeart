using UnityEngine;

[System.Serializable]
public class BuildingConfig
{
    public string id;
    public GridSize size;
    public BuildingVisuals visuals;
}

[System.Serializable]
public class GridSize
{
    public int width;
    public int height;
    
    public Vector2Int ToVector2Int() => new Vector2Int(width, height);
}

[System.Serializable]
public class BuildingVisuals
{
    public string prefabPath;
    public string spritePath;
}