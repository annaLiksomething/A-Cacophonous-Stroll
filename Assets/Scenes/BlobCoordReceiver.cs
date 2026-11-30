using OscJack;
using UnityEngine;

public class BlobCoordReceiver : MonoBehaviour
{
    [Header("OSC Settings")]
    [SerializeField] int udpPort = 9000;
    [SerializeField] string xAddress = "/blob0:u";
    [SerializeField] string yAddress = "/blob0:v";

    OscServer server;
    public float xCoord = 0.5f;
    public float yCoord = 0.5f;

    void OnEnable()
    {
        server = new OscServer(udpPort);
        server.MessageDispatcher.AddCallback(xAddress, (string addr, OscDataHandle data) =>
        {
            xCoord = data.GetElementAsFloat(0);
        });
        server.MessageDispatcher.AddCallback(yAddress, (string addr, OscDataHandle data) =>
        {
            yCoord = data.GetElementAsFloat(0);
        });

    }


    void OnDisable()
    {
        server?.Dispose();
        server = null;

        if (heightPrev != null) heightPrev.Release();
        if (heightCurr != null) heightCurr.Release();
        if (heightNext != null) heightNext.Release();
        if (normalRT != null) normalRT.Release();
    }
}