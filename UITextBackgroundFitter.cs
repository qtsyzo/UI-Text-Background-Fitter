using UnityEngine;
using UnityEngine.UI;

[ExecuteAlways]
public class UITextBackgroundFitter : MonoBehaviour
{
    public RectTransform background;
    public Text text;

    public Vector2 padding = new Vector2(20f, 12f);
    public bool updateEveryFrame = true;

    void Reset()
    {
        background = GetComponent<RectTransform>();
        text = GetComponentInChildren<Text>();
    }

    void LateUpdate()
    {
        if (updateEveryFrame) Fit();
    }

    public void Fit()
    {
        if (!background || !text) return;

        var settings = text.GetGenerationSettings(text.rectTransform.rect.size);
        float w = text.cachedTextGeneratorForLayout.GetPreferredWidth(text.text, settings) / text.pixelsPerUnit;
        float h = text.cachedTextGeneratorForLayout.GetPreferredHeight(text.text, settings) / text.pixelsPerUnit;

        background.sizeDelta = new Vector2(w + padding.x, h + padding.y);
    }
}
