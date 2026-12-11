using CommandLine;

namespace Hypernex.Networking.Server;

public class ServerConfig
{
    public static ServerConfig LoadedConfig { get; private set; } = Parser.Default.ParseArguments<ServerConfig>(Environment.GetCommandLineArgs()).Value;

    [Option('d', "domain", Required = true, HelpText = "The domain of the API server")]
    public string ServerDomain { get; set; }
    [Option('i', "id", Required = true, HelpText = "The GameServerId this instance will identify as")]
    public string GameServerId { get; set; }
    [Option('t', "token", Required = true, HelpText = "The Token used to authenticate the instance")]
    public string GameServerToken { get; set; }
    [Option('p', "port", Required = true, HelpText = "The port the instance will run on")]
    public int Port { get; set; }
    [Option('a', "ip", Required = false, HelpText = "The local IP address to broadcast on")]
    public string LocalIp { get; set; } = "0.0.0.0";
    [Option('m', "multithread", Required = false, HelpText = "Whether or not to use multiple threads")]
    public bool UseMultithreading { get; set; } = true;
    [Option('s', "sleep", Required = false, HelpText = "How long to sleep the thread for each loop")]
    public int ThreadUpdate { get; set; } = 10;
    [Option('v', "ipv6", Required = false, HelpText = "Enable IPV6 support")]
    public bool UseIPV6 { get; set; }
}