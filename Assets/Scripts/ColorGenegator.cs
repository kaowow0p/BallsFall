using UnityEngine;

public static class ColorGenegator 
{
    public static Color GetRandomColor()
    {
        return Random.ColorHSV();
    }
}
