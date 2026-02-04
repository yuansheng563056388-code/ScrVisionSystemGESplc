using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ScrVisionSystem.HAL
{
    public class TcpClient
    {
        private Socket watchSocket;
        private Socket clientSocket;

        private bool m_Connected;
        private string m_IP;
        private int m_Port;
        private string m_ClientRecStr;


        public delegate Task AsyncEventHandler(object sender, EventArgs e);
        public event AsyncEventHandler Recived;

        /// <summary>
        /// 客户端连接状态
        /// </summary>
        public bool Connected
        {
            get
            {
                return m_Connected;
            }
        }

        /// <summary>
        ///客户端IP地址
        /// </summary>
        public string IpAddress
        {
            get
            {
                return m_IP;
            }
            set
            {
                m_IP = value;
            }
        }

        /// <summary>
        /// 客户端端口号
        /// </summary>
        public int Port
        {
            get
            {
                return m_Port;
            }
            set
            {
                m_Port = value;
            }
        }

        /// <summary>
        /// 接收字符串
        /// </summary>
        public string ReciveStr
        {
            get
            {
                return m_ClientRecStr;
            }
            set
            {
                if (m_ClientRecStr != value)
                {
                    m_ClientRecStr = value;
                }
            }
        }


        /// <summary>
        /// TCP客户端构造函数
        /// </summary>
        /// <param name="ip">客户端IP</param>
        /// <param name="port">客户端端口号</param>
        /// <param name="hexEnable">16进制使能</param>
        public TcpClient(string ip, int port)
            : base()
        {
            this.IpAddress = ip;
            this.Port = port;
        }

        /// <summary>
        /// TCP客户端构造函数
        /// </summary>
        public TcpClient() { }

        /// <summary>
        /// 打开TCP客户端
        /// </summary>
        public void Open()
        {
            if (Connected) return;

            try
            {
                watchSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                IPEndPoint ipEndPoint = new IPEndPoint(IPAddress.Parse(IpAddress), Port);
                //watchSocket.SendTimeout = 1000;
                //watchSocket.ReceiveTimeout = 1000;
                if (!Ping(IpAddress)) return;

                watchSocket.Connect(ipEndPoint);
                Thread th = new Thread(ClientReciveFun);

                th.IsBackground = true;
                th.Priority = ThreadPriority.Highest;
                th.Start(watchSocket);
                m_Connected = true;
            }
            catch { }
            {
            }
        }

        /// <summary>
        /// 接收函数
        /// </summary>
        /// <param name="obj"></param>
        private void ClientReciveFun(object obj)
        {
            try
            {
                clientSocket = obj as Socket;
                byte[] buffer = new byte[1024 * 1024 * 1];

                while (clientSocket.Connected && clientSocket != null)
                {
                    try
                    {
                        int length = clientSocket.Receive(buffer, buffer.Length, SocketFlags.None);
                        if (length <= 0)
                        {
                            m_Connected = false;
                            Open();
                        }
                        ReciveStr = Encoding.Default.GetString(buffer, 0, length);

                        if (Recived != null)
                        {
                            Recived.Invoke(null, null);
                        }
                    }
                    catch
                    {
                        m_Connected = false;
                        Open();
                    }
                }
            }
            catch { }
        }

        /// <summary>
        /// 客户端发送函数
        /// </summary>
        /// <param name="str">发送内容</param>
        /// <param name="cr">是否加回车换行</param>
        public void Send(string str, bool cr = false)
        {
            if (clientSocket == null) return;

            try
            {
                if (cr) str += "\r\n";

                if (!clientSocket.Connected)
                {
                    Open();
                }

                clientSocket.Send(Encoding.Default.GetBytes(str));
            }
            catch
            {
            }
        }

        public void Send(byte[] bytes)
        {
            try
            {
                if (!clientSocket.Connected) return;
                clientSocket.Send(bytes);
            }
            catch
            {
            }
        }

        /// <summary>
        /// 客户端关闭函数
        /// </summary>
        public void Close()
        {
            try
            {
                watchSocket.Shutdown(SocketShutdown.Both);
                watchSocket.Close();
            }
            catch { }
        }

        private bool Ping(string ip)
        {
            Ping pingSender = new Ping();

            try
            {
                PingReply reply = pingSender.Send(ip, 120); // 120 是超时时间（单位为毫秒）

                return reply.Status == IPStatus.Success;
            }
            catch (PingException e)
            {
                return false;
            }
        }
    }
}

