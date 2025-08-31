using UnityEngine;
using UnityEngine.UI;

public class RandomColorButton : MonoBehaviour
{
    public Button targetButton;

    public void ChangeColor()
    {
        if (targetButton == null) return;

        // Luo satunnainen väri (RGB 0–1)
        Color randomColor = new Color(Random.value, Random.value, Random.value);
        targetButton.GetComponent<Image>().color = randomColor;
    }
}
