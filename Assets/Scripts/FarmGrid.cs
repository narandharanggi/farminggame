using UnityEngine;

public enum TileType { Empty, Soil, Crop }

public class FarmGrid : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public int width = 10;
    public int height = 10;

    public TileType[,] tiles;
    
    void Awake()
    {
        tiles = new TileType[width, height];

        for (int i = 0; i < width; i++)
            for (int j = 0; j < height; j++)
                tiles[i, j] = TileType.Soil;
    }
}
