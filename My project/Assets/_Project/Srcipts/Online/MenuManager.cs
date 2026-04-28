using UnityEngine;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine.UI;

public class MenuManager : MonoBehaviourPunCallbacks
{
    public InputField create;
    public InputField join;
    public InputField create1;
    public InputField join1;

    public void CreateRoom()
    {
        RoomOptions roomOptions = new RoomOptions();
        roomOptions.MaxPlayers = 2;
        PhotonNetwork.CreateRoom(create.text, roomOptions);
       //PhotonNetwork.LoadLevel("Loading");
    }
    public void JoinRoom()
    {
        PhotonNetwork.JoinRoom(create1.text);
        //PhotonNetwork.LoadLevel("Loading");
    }
    public override void OnJoinedRoom()
    {
        PhotonNetwork.LoadLevel("SampleScene");
    }

}