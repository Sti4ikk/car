using UnityEngine;
using System.Collections;
using Photon.Pun;

public class TrafficLightTrigger : MonoBehaviourPun
{
    [Header("Traffic Lights")]
    public Light[] greenLights;
    public Light[] yellowLights;
    public Light[] redLights;

    [Header("Settings")]
    public float greenBlinkInterval = 0.3f;
    public int greenBlinkCount = 6;
    public float yellowDuration = 1.5f;
    public float redDuration = 3f;
    public float greenDuration = 0f;

    [Header("Objects To Lift When Red")]
    public GameObject[] objectsToLiftOnRed;
    public float liftHeight = 10f;

    [Header("Objects To Lower On TriggerBackCube")]
    public GameObject[] objectsToLowerOnBack;
    public float lowerHeight = 10f;

    private bool triggered = false;

    private void Start()
    {
        SetLightsLocal(5f, 0f, 0f);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!PhotonNetwork.IsMasterClient) return;

        if (other.CompareTag("TriggerLight") && !triggered)
        {
            Debug.LogWarning("TriggerLight");
            triggered = true;
            StartCoroutine(TrafficSequence());
        }

        if (other.CompareTag("TriggerBackCube"))
        {
            photonView.RPC("RPC_LowerObjects", RpcTarget.All);
        }
    }

    private IEnumerator TrafficSequence()
    {
        // Зелёный
        photonView.RPC("RPC_SetLights", RpcTarget.All, 5f, 0f, 0f);
        yield return new WaitForSeconds(greenDuration);

        // Зелёный моргает
        for (int i = 0; i < greenBlinkCount; i++)
        {
            photonView.RPC("RPC_SetLights", RpcTarget.All, 5f, 0f, 0f);
            yield return new WaitForSeconds(greenBlinkInterval);
            photonView.RPC("RPC_SetLights", RpcTarget.All, 0f, 0f, 0f);
            yield return new WaitForSeconds(greenBlinkInterval);
        }

        // Жёлтый
        photonView.RPC("RPC_SetLights", RpcTarget.All, 0f, 5f, 0f);
        yield return new WaitForSeconds(yellowDuration);

        // Красный + поднимаем объекты
        photonView.RPC("RPC_SetLights", RpcTarget.All, 0f, 0f, 5f);
        photonView.RPC("RPC_LiftObjects", RpcTarget.All);
        yield return new WaitForSeconds(redDuration);

        // Жёлтый
        photonView.RPC("RPC_SetLights", RpcTarget.All, 0f, 5f, 0f);
        yield return new WaitForSeconds(yellowDuration);

        // Зелёный финал
        photonView.RPC("RPC_SetLights", RpcTarget.All, 5f, 0f, 0f);
        triggered = false;
    }

    // Локальное применение (используется в Start)
    private void SetLightsLocal(float green, float yellow, float red)
    {
        foreach (var l in greenLights) if (l != null) l.intensity = green;
        foreach (var l in yellowLights) if (l != null) l.intensity = yellow;
        foreach (var l in redLights) if (l != null) l.intensity = red;
    }

    [PunRPC]
    private void RPC_SetLights(float green, float yellow, float red)
    {
        SetLightsLocal(green, yellow, red);
    }

    [PunRPC]
    private void RPC_LiftObjects()
    {
        foreach (GameObject obj in objectsToLiftOnRed)
        {
            if (obj != null)
            {
                Vector3 newPos = obj.transform.position;
                newPos.y += liftHeight;
                obj.transform.position = newPos;
            }
        }
    }

    [PunRPC]
    private void RPC_LowerObjects()
    {
        foreach (GameObject obj in objectsToLowerOnBack)
        {
            if (obj != null)
            {
                Vector3 newPos = obj.transform.position;
                newPos.y -= lowerHeight;
                obj.transform.position = newPos;
            }
        }
    }
}