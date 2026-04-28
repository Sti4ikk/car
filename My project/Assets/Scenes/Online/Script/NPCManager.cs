using UnityEngine;
using Photon.Pun;

public class NPCManager : MonoBehaviourPun
{
    [Header("Wheel Colliders")]
    public WheelCollider frontLeftCollider;
    public WheelCollider frontRightCollider;
    public WheelCollider rearLeftCollider;
    public WheelCollider rearRightCollider;

    [Header("Wheel Meshes")]
    public Transform frontLeftMesh;
    public Transform frontRightMesh;
    public Transform rearLeftMesh;
    public Transform rearRightMesh;

    [Header("Movement Settings")]
    public float motorTorque = 300f;
    public float maxSpeed = 30f;

    private Rigidbody rb;
    private bool isStopped = false;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        if (!PhotonNetwork.IsMasterClient) return;

        if (!isStopped)
            Drive();
        else
            Stop();

        UpdateWheelMeshes();
    }

    private void Drive()
    {
        float currentSpeed = rb.linearVelocity.magnitude * 3.6f;

        if (currentSpeed < maxSpeed)
        {
            rearLeftCollider.motorTorque = motorTorque;
            rearRightCollider.motorTorque = motorTorque;
        }
        else
        {
            rearLeftCollider.motorTorque = 0f;
            rearRightCollider.motorTorque = 0f;
        }

        frontLeftCollider.brakeTorque = 0f;
        frontRightCollider.brakeTorque = 0f;
        rearLeftCollider.brakeTorque = 0f;
        rearRightCollider.brakeTorque = 0f;
    }

    private void Stop()
    {
        rearLeftCollider.motorTorque = 0f;
        rearRightCollider.motorTorque = 0f;

        frontLeftCollider.brakeTorque = Mathf.Infinity;
        frontRightCollider.brakeTorque = Mathf.Infinity;
        rearLeftCollider.brakeTorque = Mathf.Infinity;
        rearRightCollider.brakeTorque = Mathf.Infinity;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!PhotonNetwork.IsMasterClient) return;

        if (other.CompareTag("NPCStop"))
        {
            photonView.RPC("RPC_SetStopped", RpcTarget.All, true);
        }

        if (other.CompareTag("TriggerDeleteNPC"))
        {
            PhotonNetwork.Destroy(gameObject);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (!PhotonNetwork.IsMasterClient) return;

        if (other.CompareTag("NPCStop"))
        {
            photonView.RPC("RPC_SetStopped", RpcTarget.All, false);
        }
    }

    [PunRPC]
    private void RPC_SetStopped(bool stopped)
    {
        isStopped = stopped;
    }

    private void UpdateWheelMeshes()
    {
        UpdateWheel(frontLeftCollider, frontLeftMesh);
        UpdateWheel(frontRightCollider, frontRightMesh);
        UpdateWheel(rearLeftCollider, rearLeftMesh);
        UpdateWheel(rearRightCollider, rearRightMesh);
    }

    private void UpdateWheel(WheelCollider col, Transform mesh)
    {
        if (mesh == null) return;
        col.GetWorldPose(out Vector3 pos, out Quaternion rot);
        mesh.position = pos;
        mesh.rotation = rot;
    }
}