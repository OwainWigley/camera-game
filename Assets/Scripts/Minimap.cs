using UnityEngine;

public class Minimap : MonoBehaviour
{
    public float heightAbovePlayer = 5f;
    public Transform player;

    private void LateUpdate()
    {
        if (player != null)
        {
            transform.position = new Vector3(player.position.x, player.position.y + heightAbovePlayer, player.position.z);
        }
    }
}
