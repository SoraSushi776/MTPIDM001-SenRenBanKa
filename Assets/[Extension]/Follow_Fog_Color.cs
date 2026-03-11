using UnityEngine;
using UnityEngine.UI;

public class Follow_Fog_Color : MonoBehaviour
{
    public Image[] images;
    Color tempColor;
    void Update()
    {
        if (RenderSettings.fogColor != tempColor)
        {
            tempColor = RenderSettings.fogColor;
            for (int i = 0; i < images.Length; i++)
            {
                if (images[i] != null)
                {
                    images[i].color = tempColor;
                }
            }
        }
    }
}
