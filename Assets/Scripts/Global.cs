using System.Collections.Generic;
using UnityEngine;

public class Global : MonoBehaviour
{
    // Tile related
    private Dictionary<double, Color> _tileColours = new()
    {
        // TODO: These will be replaced with textures at some point
        // Format:
        // Base colour, TileType number
        // Offset colour, TileType number + 0.5

        { 0, Color.black},                     // Black
        { 0.5, new Color32(25, 25, 25, 255) },   // Slightly lighter black

        { 1, new Color(119, 214, 104, 255)},   // Light green
        { 1.5, new Color32(79, 209, 58, 255)},   // Green

        { 2, new Color(91, 61, 7, 255)},       // Brown
        { 2.5, new Color32(116, 77, 9, 255)},    // Lighter brown

        { 3, new Color(9, 37, 116, 255)},      // Blue
        { 3.5, new Color32(13, 56, 176, 255)},   // Light blue
    };

    public Dictionary<double, Color> TileColours { get { return _tileColours; } }
}