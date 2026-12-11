using Hypernex.CCK;
using Hypernex.Networking;
using Hypernex.Networking.Messages;
using Hypernex.Networking.Server;
using Hypernex.Networking.Server.SandboxedClasses;
using HypernexSharp;
using Nexport;

HypernexObject hypernexObject;
bool end = false;

ServerLogger logger = new ServerLogger();
logger.SetLogger();

logger.Log("Hypernex GameServer");
logger.Log("-------------------");

logger.Log("Initializing Dependencies...");
if (!Directory.Exists("ytdlp"))
{
    Directory.CreateDirectory("ytdlp");
    await YoutubeDLSharp.Utils.DownloadYtDlp("ytdlp");
}
Streaming.ytdlp.YoutubeDLPath = Path.Combine("ytdlp", YoutubeDLSharp.Utils.YtDlpBinaryName);
logger.Log("Initialized Dependencies!");

logger.Log("Starting Instance...");
hypernexObject = new HypernexObject(new HypernexSettings
{
    TargetDomain = ServerConfig.LoadedConfig.ServerDomain,
    IsHTTP = true,
    APIVersion = "v2"
});
// TODO: Get InstanceMeta
// TODO: Replace HypernexObject with new
HypernexInstance instance = new HypernexInstance(null, null,
    new ServerSettings(ServerConfig.LoadedConfig.LocalIp, ServerConfig.LoadedConfig.Port, true,
        ServerConfig.LoadedConfig.UseMultithreading, ServerConfig.LoadedConfig.ThreadUpdate,
        ServerConfig.LoadedConfig.UseIPV6), null,
    c =>
    {
        foreach (NexboxScript script in c.Item2)
        {
            ScriptHandler s = new ScriptHandler(c.Item1);
            s.LoadAndExecuteScript(script, ServerConfig.LoadedConfig.UseMultithreading);
        }
    }, i =>
    {
        foreach (ScriptHandler scriptHandler in new List<ScriptHandler>(ScriptHandler.Instances))
        {
            if (scriptHandler.Compare(i))
                scriptHandler.Dispose();
        }
        // TODO: send destroy message
    });
instance.StartServer();
Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine($"Server started and listening on {ServerConfig.LoadedConfig.LocalIp}:{ServerConfig.LoadedConfig.Port}");
while (true)
{
    Thread.Yield();
    if (HandleCommand(Console.ReadLine() ?? String.Empty))
        break;
}
Console.ForegroundColor = ConsoleColor.DarkCyan;
Console.WriteLine("Goodbye!");
Environment.Exit(0);

const string COMMANDS = "instances - Gets a list of all open instances\n" +
                        "exit - Safely shuts down the server and all instances\n" +
                        "help - Shows a list of all commands";

bool HandleCommand(string input)
{
    string[] s = input.Split(" ");
    if(s.Length <= 0)
        return false;
    switch (s[0].ToLower())
    {
        case "exit":
            end = true;
            break;
        case "help":
            logger.Log(COMMANDS);
            break;
    }
    if(!end)
        return false;
    return true;
}

void OnInstance(HypernexInstance instance)
{
    instance.OnMessage += (id, meta, channel) =>
    {
        ClientIdentifier clientIdentifier = instance.GetClientIdentifierFromUserId(id);
        if (clientIdentifier != null)
            MessageHandler.HandleMessage(instance, meta, channel, clientIdentifier);
    };
    instance.OnClientConnect += userid =>
    {
        if (MessageHandler.ObjectHandler.Objects.ContainsKey(instance.InstanceId))
        {
            Dictionary<string, List<WorldObjectUpdate>> d =
                MessageHandler.ObjectHandler.Objects[instance.InstanceId];
            foreach (WorldObjectUpdate worldObjectUpdate in d.Values.SelectMany(
                         worldObjectUpdates => worldObjectUpdates))
            {
                ClientIdentifier clientIdentifier = instance.GetClientIdentifierFromUserId(userid);
                byte[] msg = Msg.Serialize(worldObjectUpdate);
                instance.SendMessageToClient(clientIdentifier, msg);
            }
        }
    };
    instance.OnClientDisconnect +=
        userid => MessageHandler.ObjectHandler.RemovePlayerFromWorldObjects(instance, userid);
}