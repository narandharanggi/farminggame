using UnityEngine;

public class Drone : MonoBehaviour
{
    public Vector2Int gridPos;

    public void Move(Vector2Int dir)
    {
        gridPos += dir;
        transform.position = new Vector3(gridPos.x, 0.5f, gridPos.y);
    }
}

public enum DroneCommandType
{
    MoveUp,
    MoveDown,
    MoveLeft,
    MoveRight,
    Plant,
    Harvest
}
