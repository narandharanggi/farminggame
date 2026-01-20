using System.Collections.Generic;
using UnityEngine;

public class CommandQueue : MonoBehaviour
{
    public Queue<DroneCommandType> queue = new();

    public void Enqueue(DroneCommandType cmd)
    {
        queue.Enqueue(cmd);
    }

    public DroneCommandType? Dequeue()
    {
        return queue.Count > 0 ? queue.Dequeue() : null;
    }
}
