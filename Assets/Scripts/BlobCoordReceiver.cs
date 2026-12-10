using OscJack;
using UnityEngine;

public class BlobCoordReceiver : MonoBehaviour
{
    [SerializeField] int udpPort = 9000;
    [SerializeField] int maxBlobs = 2;
    [SerializeField] string addressPrefix = "/blob";  // /blob0:u, /blob1:u ...
    [SerializeField] private Solver fluidSolver;

    [Header("Interaction")]
    [SerializeField] float movementThreshold = 0.02f;
    [SerializeField] float cooldown = 0.2f;
    [SerializeField] float lostTimeout = 0.5f;

    OscServer server;

    float[] xCoord, yCoord;
    int[] messageCount, lastSeenCount;
    float[] lastMessageTime;
    bool[] hasPrev;
    float[] prevX, prevY, lastCheckTime;

    void Allocate()
    {
        xCoord = new float[maxBlobs];
        yCoord = new float[maxBlobs];
        messageCount = new int[maxBlobs];
        lastSeenCount = new int[maxBlobs];
        lastMessageTime = new float[maxBlobs];
        hasPrev = new bool[maxBlobs];
        prevX = new float[maxBlobs];
        prevY = new float[maxBlobs];
        lastCheckTime = new float[maxBlobs];
    }

    void OnEnable()
    {
        Allocate();
        server = new OscServer(udpPort);

        for (int i = 0; i < maxBlobs; i++)
        {
            int idx = i;

            server.MessageDispatcher.AddCallback($"{addressPrefix}{idx}:u",
                (string address, OscDataHandle data) =>
                {
                    xCoord[idx] = data.GetElementAsFloat(0);
                    messageCount[idx]++;
                });

            server.MessageDispatcher.AddCallback($"{addressPrefix}{idx}:v",
                (string address, OscDataHandle data) =>
                {
                    yCoord[idx] = data.GetElementAsFloat(0);
                });
        }
    }

    void OnDisable()
    {
        server?.Dispose();
        server = null;
    }

    void Update()
    {
        if (fluidSolver == null || xCoord == null) return;

        for (int i = 0; i < maxBlobs; i++)
        {
            if (messageCount[i] != lastSeenCount[i])
            {
                lastSeenCount[i] = messageCount[i];
                lastMessageTime[i] = Time.time;
            }
            if (lastSeenCount[i] == 0) continue;

            if (Time.time - lastMessageTime[i] > lostTimeout)
            {
                hasPrev[i] = false; // blob gone
                continue;
            }

            float x = xCoord[i];
            float y = yCoord[i];

            if (!hasPrev[i])
            {
                prevX[i] = x; prevY[i] = y;
                hasPrev[i] = true;
                lastCheckTime[i] = Time.time;
                continue;
            }

            if (Time.time - lastCheckTime[i] < cooldown) continue;

            float dx = x - prevX[i];
            float dy = y - prevY[i];

            if (Mathf.Sqrt(dx * dx + dy * dy) > movementThreshold)
                fluidSolver.TriggerBlobDisturbance(x, y);

            prevX[i] = x; prevY[i] = y;
            lastCheckTime[i] = Time.time;
        }
    }
}