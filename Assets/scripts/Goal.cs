
using UnityEngine;

public class CatGoal : MonoBehaviour
{
    public Transform player;
    public GameObject gate;
    public float winDistance = 1.5f;

    private bool won = false;

    void Update()
    {
        if (won || player == null)
            return;

        if (gate != null && gate.activeSelf)
            return;

        float distance = Vector3.Distance(
            player.position, transform.position);

        if (distance <= winDistance)
        {
            won = true;
        }
    }

    void OnGUI()
    {
        if (!won)
            return;

        float w = Screen.width;
        float h = Screen.height;

        GUI.Box(
            new Rect(w / 2 - 200, h / 2 - 85, 400, 170),
            "");

        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = 32;
        style.alignment = TextAnchor.MiddleCenter;
        style.normal.textColor = Color.white;

        GUI.Label(
            new Rect(w / 2 - 200, h / 2 - 70, 400, 65),
            "You found the cat!",
            style);

        style.fontSize = 20;

        GUI.Label(
            new Rect(w / 2 - 200, h / 2, 400, 60),
            "Level completed!",
            style);
    }
}
