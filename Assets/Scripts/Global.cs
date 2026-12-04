using System.Collections.Generic;
using UnityEngine;

public class Global : MonoBehaviour
{
    // Tile related
    private Dictionary<int, Color> _tileColours = new()
    {
        // TODO: These will be replaced with textures at some point. Also replace with List or array
        // Format:
        // Base colour, TileType number
        // Offset colour, TileType number + 0.5

        { 0, Color.black},                       // Black
        { 1, new Color32(119, 214, 104, 255)},     // Light green
        { 2, new Color32(91, 61, 7, 255)},         // Brown
        { 3, new Color32(9, 37, 116, 255)},        // Blue
    };

    public Dictionary<int, Color> TileColours { get { return _tileColours; } }
}