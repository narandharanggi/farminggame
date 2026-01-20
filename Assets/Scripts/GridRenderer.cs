using UnityEngine;

public class GridRenderer : MonoBehaviour
{
    public FarmGrid grid;
    public GameObject soilPrefab;
    void Start()
    {
        for(int x=0; x < grid.width;x++)
            for(int y=0; y < grid.height;y++)
            {
                Instantiate(soilPrefab, new Vector3(x,0,y), Quaternion.identity);
            }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
