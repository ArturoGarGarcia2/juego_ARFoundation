using UnityEngine;
using UnityEngine.XR.ARFoundation;
using TMPro;

public class FaceJumpController : MonoBehaviour
{
    public ARFace face;
    public Rigidbody playerRb;
    public PlayerJump player;

    public float jumpForce = 4f;
    public float pitchThreshold = -6f;
    public float cooldown = .8f;

    private bool headDown = false;
    private float lastJumpTime;

    public TextMeshProUGUI debug;
    public Material[] obstacleMaterials;
    public int color;


    void Update()
    {
        if(face == null || playerRb == null) return;

        Vector3 rotation = face.transform.localEulerAngles;
        float pitch = rotation.x;
        if(pitch > 180) pitch -= 360;

        if (pitch < pitchThreshold && !headDown)
        {
            headDown = true;
            ChangeColor();
        }

        if (pitch >= pitchThreshold)
        {
            headDown = false;
        }
    }

    void ChangeColor()
    {
        if (obstacleMaterials.Length > 0)
        {
            Renderer pr = player.GetComponent<Renderer>();
            if (pr != null)
            {
                color = Random.Range(0, obstacleMaterials.Length);
                pr.material = obstacleMaterials[color];
            }
        }
    }
}
