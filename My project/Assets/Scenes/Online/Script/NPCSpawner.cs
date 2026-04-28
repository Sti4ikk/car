using UnityEngine;
using Photon.Pun;

public class NPCSpawner : MonoBehaviour
{
    [Header("Settings")]
    public GameObject npcPrefab;        
    public Transform[] spawnPoints;     

    private void Start()
    {
        if (!PhotonNetwork.IsMasterClient) return;

        foreach (Transform point in spawnPoints)
        {
            PhotonNetwork.Instantiate(npcPrefab.name, point.position, point.rotation);
        }
    }
}