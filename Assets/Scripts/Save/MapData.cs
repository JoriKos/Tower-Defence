using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class MapData
{
    public MapArray _map = new();
}

[Serializable]
public class MapArray 
{
    public int[,] _mapGrid = new int[10,10];
}