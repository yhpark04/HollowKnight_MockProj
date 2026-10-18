using UnityEngine;
using System.Collections.Generic;

public class MinimapSystemManager : MonoBehaviour
{
    public static MinimapSystemManager Instance;

    private readonly HashSet<string> _discoveredRooms = new HashSet<string>();


    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }
    public void DiscoverRoom(string roomName)
    {
        if (!string.IsNullOrEmpty(roomName) || !_discoveredRooms.Contains(roomName))
        {
            _discoveredRooms.Add(roomName);
            // UI UPDATE
        }
    }

    //public bool RoomIsDiscovered(string roomName)
    //{
    //    //return _discoveredRooms.Contains(roomName));
    //}

}
