using System.Diagnostics;
using Mmo.Server;
using Mmo.Shared;

// Boucle à pas fixe : la simulation avance toujours de 1/TickRate seconde par tick,
// quelle que soit la vitesse de la machine. Le réseau, lui, est lu à chaque tour de boucle.

string configPath = Path.Combine(AppContext.BaseDirectory, "config", "server.json");
ServerConfig config = ServerConfig.Load(configPath);

using var server = new GameServer(config);
server.Start();
Console.WriteLine($"Mmo.Server démarré (protocole v{ProtocolVersion.Current}) sur le port UDP {server.Port}, {config.TickRate} ticks/s. Ctrl+C pour arrêter.");

var running = true;
Console.CancelKeyPress += (_, e) =>
{
    e.Cancel = true; // on sort proprement de la boucle au lieu de tuer le processus
    running = false;
};

var clock = Stopwatch.StartNew();
double tickInterval = config.TickInterval;
double nextTick = 0;

while (running)
{
    server.PollNetwork();

    double now = clock.Elapsed.TotalSeconds;
    int ticksThisLoop = 0;
    while (now >= nextTick && ticksThisLoop < 5) // max 5 ticks de rattrapage (évite la spirale si la machine rame)
    {
        server.Tick();
        nextTick += tickInterval;
        ticksThisLoop++;
    }

    if (now >= nextTick)
    {
        nextTick = now; // trop en retard : on abandonne le rattrapage
    }

    Thread.Sleep(1);
}

Console.WriteLine("Arrêt du serveur.");
