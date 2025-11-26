using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace TCPIP_Server
{
    internal class HandleClient
    {
        TcpClient clientSocket = null;
        public Dictionary<TcpClient, string> clientList = null;

        public void startClient(TcpClient clientSocket, Dictionary<TcpClient, string> clientList)
        {
            this.clientSocket = clientSocket;
            this.clientList = clientList;

            Thread t_handler = new Thread(doChat);
            t_handler.IsBackground = true;
            t_handler.Start();
        }

        public delegate void MessageDisplayHandler(string message, string userName);
        public event MessageDisplayHandler OnReceived;

        public delegate void DisconnectedHandler(TcpClient clientSocket);
        public event DisconnectedHandler OnDisconnected;

        private void doChat()
        {
            NetworkStream stream = null;

            try
            {
                byte[] buffer = new byte[1024];
                string msg = string.Empty;
                int bytes = 0;

                while (true)
                {
                    stream = clientSocket.GetStream();
                    bytes = stream.Read(buffer, 0, buffer.Length);

                    msg = Encoding.Unicode.GetString(buffer, 0, bytes);

                    // 메시지 종료 구분자 없으면 무시
                    if (!msg.Contains("$"))
                        continue;

                    msg = msg.Substring(0, msg.IndexOf("$"));

                    // 딕셔너리 키 존재 여부 확인
                    if (!clientList.ContainsKey(clientSocket))
                        continue;

                    OnReceived?.Invoke(msg, clientList[clientSocket]);
                }
            }
            catch (SocketException se)
            {
                Trace.WriteLine($"DoChat - SocketException : {se.Message}");

                if (clientSocket != null)
                {
                    OnDisconnected?.Invoke(clientSocket);
                    stream?.Close();
                    clientSocket.Close();
                }
            }
            catch (Exception ex)
            {
                Trace.WriteLine($"DoChat - Exception : {ex.Message}");

                if (clientSocket != null)
                {
                    OnDisconnected?.Invoke(clientSocket);
                    stream?.Close();
                    clientSocket.Close();
                }
            }
        }
    }
}
