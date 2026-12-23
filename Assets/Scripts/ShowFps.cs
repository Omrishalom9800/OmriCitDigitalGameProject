
using UnityEngine;

public class FPSTest : MonoBehaviour
{
    private float deltaTime;

    [SerializeField] private int fontSize = 32;

    private GUIStyle style;

    private void Update()
    {
        deltaTime +=
            (Time.unscaledDeltaTime - deltaTime) * 0.1f;
    }

    private void OnGUI()
    {
        if (style == null)
        {
            style = new GUIStyle(GUI.skin.label);
            style.fontSize = fontSize;
            style.fontStyle = FontStyle.Bold;
            style.normal.textColor = Color.white;
        }

        float fps = 1f / deltaTime;

        GUI.Box(new Rect(10, 10, 220, 60), "");

        GUI.Label(
            new Rect(20, 15, 200, 50),
            "FPS: " + Mathf.RoundToInt(fps),
            style
        );
    }
}
