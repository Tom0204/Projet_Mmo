using System.Collections.Generic;
using LiteNetLib;
using LiteNetLib.Utils;
using Mmo.Shared;
using Mmo.Shared.Net;
using Mmo.Shared.Sync;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace Mmo.Client.Network
{
    /// <summary>
    /// Se connecte au serveur, envoie les touches du joueur (ZQSD / WASD / flèches)
    /// et affiche une capsule par joueur d'après les snapshots du serveur.
    /// Le client n'a AUCUNE autorité : il ne calcule pas sa position, il l'affiche.
    /// </summary>
    public sealed class NetworkClient : MonoBehaviour
    {
        [Header("Serveur")]
        [SerializeField] private string serverAddress = "127.0.0.1";
        [SerializeField] private int serverPort = NetDefaults.DefaultPort;

        [Header("Affichage")]
        [Tooltip("Retard volontaire de l'affichage, pour interpoler entre deux snapshots.")]
        [SerializeField] private float interpolationDelay = 0.1f;
        [SerializeField] private Color localPlayerColor = new Color(0.2f, 0.6f, 1f);
        [SerializeField] private Color otherPlayerColor = new Color(1f, 0.45f, 0.2f);

        private readonly EventBasedNetListener _listener = new EventBasedNetListener();
        private readonly NetDataWriter _writer = new NetDataWriter();
        private readonly SnapshotMessage _snapshot = new SnapshotMessage();
        private readonly ServerClock _serverClock = new ServerClock();
        private readonly Dictionary<int, PlayerView> _views = new Dictionary<int, PlayerView>();
        private readonly HashSet<int> _seenThisSnapshot = new HashSet<int>();
        private readonly List<int> _toRemove = new List<int>();

        private NetManager _net;
        private NetPeer _server;
        private int _localPlayerId = -1;
        private int _tickRate = 20;
        private float _inputTimer;
        private uint _inputSequence;

        private void Start()
        {
            // Sans ça, une fenêtre sans le focus arrête de tourner et le serveur la déconnecte :
            // indispensable pour tester deux clients sur le même PC.
            Application.runInBackground = true;

            _listener.PeerConnectedEvent += peer => Debug.Log($"[réseau] connecté à {peer}");
            _listener.PeerDisconnectedEvent += OnDisconnected;
            _listener.NetworkReceiveEvent += OnReceive;

            _net = new NetManager(_listener);
            _net.Start();
            Handshake.Write(_writer, ProtocolVersion.Current);
            _server = _net.Connect(serverAddress, serverPort, _writer);
            Debug.Log($"[réseau] connexion à {serverAddress}:{serverPort}…");
        }

        private void Update()
        {
            if (_net == null)
            {
                return;
            }

            _net.PollEvents();
            _serverClock.Advance(Time.deltaTime);

            // On envoie les entrées au rythme du serveur (20 fois/s), pas à chaque frame.
            _inputTimer += Time.deltaTime;
            float interval = 1f / _tickRate;
            if (_inputTimer >= interval)
            {
                _inputTimer %= interval;
                SendInput();
            }

            double renderTime = _serverClock.Now - interpolationDelay;
            foreach (PlayerView view in _views.Values)
            {
                view.Render(renderTime);
            }
        }

        private void SendInput()
        {
            if (_server == null || _server.ConnectionState != ConnectionState.Connected || _localPlayerId < 0)
            {
                return;
            }

            Vector2 move = ReadMoveInput();
            var input = new PlayerInputMessage { Sequence = ++_inputSequence, MoveX = move.x, MoveZ = move.y };
            _writer.Reset();
            input.Write(_writer);
            _server.Send(_writer, DeliveryMethod.Sequenced);
        }

        private static Vector2 ReadMoveInput()
        {
            Vector2 move = Vector2.zero;
#if ENABLE_INPUT_SYSTEM
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null)
            {
                // Les touches sont nommées d'après un clavier QWERTY : wKey = Z sur un AZERTY.
                if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) move.y += 1f;
                if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) move.y -= 1f;
                if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) move.x += 1f;
                if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) move.x -= 1f;
            }
#else
            move = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
#endif
            return Vector2.ClampMagnitude(move, 1f);
        }

        private void OnReceive(NetPeer peer, NetPacketReader reader, byte channel, DeliveryMethod deliveryMethod)
        {
            if (reader.TryGetByte(out byte type))
            {
                switch ((MessageType)type)
                {
                    case MessageType.Welcome:
                        if (WelcomeMessage.TryRead(reader, out WelcomeMessage welcome))
                        {
                            _localPlayerId = welcome.PlayerId;
                            _tickRate = welcome.TickRate;
                            Debug.Log($"[réseau] je suis le joueur {_localPlayerId} (serveur à {_tickRate} ticks/s)");
                        }

                        break;

                    case MessageType.Snapshot:
                        // On attend d'avoir reçu notre id (Welcome) pour savoir quelle capsule est la nôtre.
                        if (_localPlayerId >= 0 && SnapshotMessage.TryRead(reader, _snapshot))
                        {
                            ApplySnapshot();
                        }

                        break;
                }
            }

            reader.Recycle();
        }

        private void ApplySnapshot()
        {
            double serverTime = (double)_snapshot.Tick / _tickRate;
            _serverClock.OnServerTime(serverTime);

            _seenThisSnapshot.Clear();
            foreach (PlayerState state in _snapshot.Players)
            {
                _seenThisSnapshot.Add(state.Id);
                if (!_views.TryGetValue(state.Id, out PlayerView view))
                {
                    view = SpawnView(state.Id);
                    _views.Add(state.Id, view);
                }

                view.Buffer.Add(serverTime, state.X, state.Z);
            }

            // Un joueur absent du snapshot s'est déconnecté : on retire sa capsule.
            _toRemove.Clear();
            foreach (int id in _views.Keys)
            {
                if (!_seenThisSnapshot.Contains(id))
                {
                    _toRemove.Add(id);
                }
            }

            foreach (int id in _toRemove)
            {
                Destroy(_views[id].gameObject);
                _views.Remove(id);
            }
        }

        private PlayerView SpawnView(int playerId)
        {
            bool isLocal = playerId == _localPlayerId;
            GameObject capsule = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            capsule.name = isLocal ? $"Joueur {playerId} (moi)" : $"Joueur {playerId}";
            Destroy(capsule.GetComponent<Collider>()); // pas de physique côté client pour l'instant
            capsule.GetComponent<Renderer>().material.color = isLocal ? localPlayerColor : otherPlayerColor;

            PlayerView view = capsule.AddComponent<PlayerView>();
            if (isLocal && Camera.main != null && Camera.main.TryGetComponent(out FollowCamera follow))
            {
                follow.Target = capsule.transform;
            }

            return view;
        }

        private void OnDisconnected(NetPeer peer, DisconnectInfo info)
        {
            Debug.LogWarning($"[réseau] déconnecté : {info.Reason}. Le serveur est-il lancé ?");
            _localPlayerId = -1;
            foreach (PlayerView view in _views.Values)
            {
                Destroy(view.gameObject);
            }

            _views.Clear();
        }

        private void OnDestroy()
        {
            // Prévient le serveur tout de suite au lieu d'attendre son délai d'expiration.
            _net?.Stop();
            _net = null;
        }
    }
}
