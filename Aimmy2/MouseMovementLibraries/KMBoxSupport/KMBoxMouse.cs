using System.Net;
using KMBox.NET;
using KMBox.NET.Structures;

namespace MouseMovementLibraries.KMBoxSupport
{
    internal static class KMBoxMouse
    {
        private static KmBoxClient? _client;
        private static bool _isConnected = false;

        private static float _mercy = 0.27f;
        
        public static async Task<bool> Initialize(string ipAddress, int port, string mac)
        {
            try
            {
                _client = new KmBoxClient(IPAddress.Parse(ipAddress), port, mac);
                _isConnected = await _client.Connect();
                return _isConnected;
            }
            catch
            {
                _isConnected = false;
                return false;
            }
        }
        
        public static void Disconnect()
        {
            _client = null;
            _isConnected = false;
        }
        
        public static bool IsConnected => _isConnected && _client != null;
        
        public static async Task Move(int x, int y)
        {
            if (!IsConnected) return;
            
            try
            {
                await _client!.MouseMoveSimple((short)x, (short)y);
            }
            catch
            {
                // Handle connection errors silently
            }
        }
        
        public static async Task Click(bool down)
        {
            if (!IsConnected) return;
            
            try
            {
                if (down)
                    await _client!.MouseLeftClick();
                else
                    await _client!.AllMouseButtonsUp();
            }
            catch
            {
                // Handle connection errors silently
            }
        }
        
        public static async Task MoveRelative(int deltaX, int deltaY)
        {
            if (!IsConnected) return;
            deltaX = (int)(deltaX * _mercy);
            deltaY = (int)(deltaY * _mercy);
            try
            {
                await _client!.MouseMoveSimple((short)deltaX, (short)deltaY);
            }
            catch
            {
                // Handle connection errors silently
            }
        }
    }
}