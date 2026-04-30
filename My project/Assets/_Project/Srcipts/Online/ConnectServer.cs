using UnityEngine;
using Photon.Pun;
using UnityEngine.SceneManagement;

/// <summary>
/// Подключается к мастер-серверу Photon при старте и загружает сцену главного меню после успешного соединения.
/// </summary>
public class ConnectServer : MonoBehaviourPunCallbacks
{
    /// <summary>Инициирует подключение к серверу Photon с настройками из PhotonServerSettings.</summary>
    private void Start()
    {
        PhotonNetwork.ConnectUsingSettings();
    }

    /// <summary>Вызывается Photon SDK после успешного подключения к мастер-серверу. Загружает сцену "MenuScene".</summary>
    public override void OnConnectedToMaster()
    {
        SceneManager.LoadScene("MenuScene");
    }
}