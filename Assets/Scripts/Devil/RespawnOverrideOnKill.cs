using UnityEngine;

public class RespawnOverrideOnKill : MonoBehaviour
{
    [SerializeField] private Transform respawnPoint;
    [SerializeField] private Transform wallpaper;

    public void Apply()
    {
        if (respawnPoint == null || wallpaper == null)
            return;

        SaveManager.SetRespawnPoint(
            respawnPoint.position,
            wallpaper.name);
    }
}
