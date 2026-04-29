using UnityEngine;

public class PipeTeleport : MonoBehaviour
{
    [Header("Where the player comes out")]
    public Transform exitPoint;

    [Header("Which object can use the pipe")]
    public string playerTag = "Player";

    [Header("Optional cooldown so it doesn't instantly retrigger")]
    public float teleportCooldown = 0.5f;

    private bool canTeleport = true;

    private void OnTriggerEnter(Collider other)
    {
        if (!canTeleport) return;

        if (other.CompareTag(playerTag))
        {
            StartCoroutine(TeleportPlayer(other.transform));
        }
    }

    private System.Collections.IEnumerator TeleportPlayer(Transform player)
    {
        canTeleport = false;

        CharacterController cc = player.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        Rigidbody rb = player.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        player.position = exitPoint.position;
        player.rotation = exitPoint.rotation;

        yield return null;

        if (cc != null) cc.enabled = true;

        yield return new WaitForSeconds(teleportCooldown);
        canTeleport = true;
    }
}
