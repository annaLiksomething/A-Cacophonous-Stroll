using OscJack;
using UnityEngine;

public class BlobCoordReceiver : MonoBehaviour
{
    [SerializeField] int udpPort = 9000;
    [SerializeField] string xAddress = "/blob0:u";
    [SerializeField] string yAddress = "/blob0:v";
    [SerializeField] private Solver fluidSolver;

    [Header("Interaction")]
    [SerializeField] bool enableInteraction = true;
    [SerializeField] float movementThreshold = 0.02f;
    [SerializeField] float cooldown = 0.1f;        
    [SerializeField] float lostTimeout = 0.5f;    

    OscServer server;
    public float xCoord;
    public float yCoord;

    int messageCount; 
    int lastSeenCount;
    float lastMessageTime;

    bool hasPrev;
    float prevX, prevY;
    float lastCheckTime = -1f;

    void OnEnable()
    {
        server = new OscServer(udpPort);

        server.MessageDispatcher.AddCallback(xAddress, (string address, OscDataHandle data) =>
        {
            xCoord = data.GetElementAsFloat(0);
            messageCount++;
        });

        server.MessageDispatcher.AddCallback(yAddress, (string address, OscDataHandle data) =>
        {
            yCoord = data.GetElementAsFloat(0);
        });
    }

    void OnDisable()
    {
        server?.Dispose();
        server = null;
    }

    void Update()
    {
        if (fluidSolver == null || !enableInteraction) return;

        // Detect whether OSC data is still arriving
        if (messageCount != lastSeenCount)
        {
            lastSeenCount = messageCount;
            lastMessageTime = Time.time;
        }
        if (lastSeenCount == 0) return;

        if (Time.time - lastMessageTime > lostTimeout)
        {
            hasPrev = false; // blob gone
            return;
        }

        float x = xCoord;
        float y = yCoord;
        if (!hasPrev)
        {
            prevX = x; prevY = y;
            hasPrev = true;
            lastCheckTime = Time.time;
            return;
        }

        if (Time.time - lastCheckTime < cooldown) return;

        float dx = x - prevX;
        float dy = y - prevY;
        float dist = Mathf.Sqrt(dx * dx + dy * dy);

        if (dist > movementThreshold)
            fluidSolver.TriggerBlobDisturbance(x, y);

        prevX = x; prevY = y;
        lastCheckTime = Time.time;
    }
}