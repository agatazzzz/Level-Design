
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooting : MonoBehaviour
{
    public float shootingRange = 50f;
    public GameObject gate;

    private Camera playerCamera;
    private int totalTargets;
    private int hitTargets;

    void Start()
    {
        playerCamera = GetComponent<Camera>();

        totalTargets =
            GameObject.FindGameObjectsWithTag("Target").Length;
    }

    void Update()
    {
        if (Mouse.current == null)
            return;

        if (Cursor.lockState != CursorLockMode.Locked)
            return;

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Shoot();
        }
    }

    void Shoot()
    {
        Ray ray = playerCamera.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f));

        if (Physics.Raycast(ray, out RaycastHit hit, shootingRange))
        {
            if (hit.collider.CompareTag("Target"))
            {
                Destroy(hit.collider.gameObject);
                hitTargets++;

                if (hitTargets >= totalTargets)
                {
                    if (gate != null)
                        gate.SetActive(false);
                }
            }
        }
    }

    void OnGUI()
    {
        float x = Screen.width / 2f;
        float y = Screen.height / 2f;

        GUI.color = Color.black;

        GUI.DrawTexture(
            new Rect(x - 9, y - 2, 18, 4),
            Texture2D.whiteTexture);

        GUI.DrawTexture(
            new Rect(x - 2, y - 9, 4, 18),
            Texture2D.whiteTexture);

        GUI.color = Color.white;

        GUI.DrawTexture(
            new Rect(x - 8, y - 1, 16, 2),
            Texture2D.whiteTexture);

        GUI.DrawTexture(
            new Rect(x - 1, y - 8, 2, 16),
            Texture2D.whiteTexture);

        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = 22;
        style.normal.textColor = Color.white;

        GUI.Label(
            new Rect(20, 20, 500, 40),
            "Targets: " + hitTargets + " / " + totalTargets,
            style);

        if (totalTargets > 0 && hitTargets >= totalTargets)
        {
            GUI.Label(
                new Rect(20, 55, 500, 40),
                "Gate unlocked!",
                style);
        }
    }
}
