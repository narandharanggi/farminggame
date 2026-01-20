using UnityEngine;

public class SimulationController : MonoBehaviour
{
    public Drone drone;
    public CommandQueue commands;
    public float tickRate = 0.5f;
    private float timer;

    void Update()
    {
        timer += Time.deltaTime;
        if(timer>= tickRate)
        {
            timer = 0f;
            ExecuteTick();
        }
    }
    
    void ExecuteTick()
    {
        var cmd = commands.Dequeue();
        if (cmd == null) return;

        switch (cmd)
        {
            case DroneCommandType.MoveUp:
                drone.Move(Vector2Int.up);
                break;
            case DroneCommandType.MoveDown:
                drone.Move(Vector2Int.down);
                break;
        }
    }
}
