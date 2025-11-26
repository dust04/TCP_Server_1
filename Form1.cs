using System.Net;
using System.Net.Sockets;
using System.Text;
using TCPIP_Server;

namespace TCP_Server
{
    public partial class Form1 : Form
    {
        TcpListener server = null; // 서버
        TcpClient clientSocket = null; // 소켓

        string date; // 날짜
        private Dictionary<TcpClient, string> clientList = new Dictionary<TcpClient, string>(); // 각 클라이언트 마다 리스트에 추가
        private int PORT = 5000; // 포트 정보

        public Form1()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Form Load 이벤트
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Form1_Load(object sender, EventArgs e)
        {
            InitForm();
            this.Text = "Server";
            txtIP.Text = "";
            txtIP.Text = GetLocalIP();
            txtPort.Text = PORT.ToString();
        }

        private void InitForm()
        {
            txtIP.Text = "";
            txtPort.Text = "";
            txtMessage.Text = "";
            richTextBox1.Text = "";
            listBox1.Items.Clear();
        }

        /// <summary>
        /// IP 가져오기
        /// </summary>
        /// <returns></returns>
        private string GetLocalIP()
        {
            IPHostEntry host = Dns.GetHostEntry(Dns.GetHostName());

            string localIP = string.Empty;

            for (int i = 0; i < host.AddressList.Length; i++)
            {
                if (host.AddressList[i].AddressFamily == AddressFamily.InterNetwork)
                {
                    localIP = host.AddressList[i].ToString();
                    break;
                }
            }

            return localIP;
        }

        /// <summary>
        /// 서버 실행 버튼 클릭 이벤트
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>


        /// <summary>
        /// Socket 초기화
        /// </summary>
        private void InitSocket()
        {
            server = new TcpListener(IPAddress.Parse(txtIP.Text), int.Parse(txtPort.Text)); // 서버 객체 생성 및 IP주소와 Port번호를 할당
            clientSocket = default(TcpClient); // 소켓 설정
            server.Start(); // 서버 시작
            DisplayText("System : Server 시작");

            while (true)
            {
                try
                {
                    clientSocket = server.AcceptTcpClient(); // client 소켓 접속 허용

                    NetworkStream stream = clientSocket.GetStream();
                    byte[] buffer = new byte[1024]; // 버퍼
                    int bytes = stream.Read(buffer, 0, buffer.Length);
                    string userName = Encoding.Unicode.GetString(buffer, 0, bytes);
                    userName = userName.Substring(0, userName.IndexOf("$")); // client 사용자 명
                    DisplayText("System : [" + userName + "] 접속");

                    clientList.Add(clientSocket, userName); // cleint 리스트에 추가
                    SendMessageAll(userName + " 님이 입장하셨습니다.", "", false); // 모든 client에게 메세지 전송
                    SetUserList(userName, "I");

                    HandleClient h_client = new HandleClient(); // 클라이언트 추가
                    h_client.OnReceived += new HandleClient.MessageDisplayHandler(OnReceived);
                    h_client.OnDisconnected += new HandleClient.DisconnectedHandler(h_client_OnDisconnected);
                    h_client.startClient(clientSocket, clientList);
                }
                catch (SocketException se) { break; }

                catch (Exception ex) { break; }
            }

            clientSocket.Close(); // client 소켓 닫기

            server.Stop(); // 서버 종료
        }

        /// <summary>
        /// Cleint 접속 해제 핸들러
        /// </summary>
        /// <param name="clientSocket">Client 정보</param>
        private void h_client_OnDisconnected(TcpClient clientSocket)
        {
            if (clientList.ContainsKey(clientSocket))
            {
                clientList.Remove(clientSocket);
            }
        }

        /// <summary>
        /// Cleint로 부터 받은 데이터
        /// </summary>
        /// <param name="message">메세지</param>
        /// <param name="userName">사용자명</param>
        private void OnReceived(string message, string userName)
        {
            if (message.Equals("LeaveChat"))
            {
                string displayMessage = "Leave user : " + userName;

                DisplayText(displayMessage);
                SendMessageAll("LeaveChat", userName, true);
                SetUserList(userName, "D");
            }
            else
            {
                string displayMessage = "From Client : " + userName + " : " + message;
                DisplayText(displayMessage); // Server단에 출력
                SendMessageAll(message, userName, true); // 모든 Client에게 전송
            }
        }

        /// <summary>
        /// 메세지 전송
        /// </summary>
        /// <param name="message">메세지</param>
        /// <param name="userName">Client</param>
        /// <param name="flag">구분자(True: 전체전송, False: 개별전송)</param>
        public void SendMessageAll(string message, string userName, bool flag)
        {
            foreach (var pair in clientList)
            {
                date = DateTime.Now.ToString("yyyy.MM.dd. HH:mm:ss"); // 현재 날짜 받기

                TcpClient client = pair.Key as TcpClient;
                NetworkStream stream = client.GetStream();
                byte[] buffer = null;

                if (flag)
                {
                    if (message.Equals("LeaveChat"))
                        buffer = Encoding.Unicode.GetBytes(userName + " 님이 대화방을 나갔습니다.");
                    else
                        buffer = Encoding.Unicode.GetBytes("[ " + date + " ] " + userName + " : " + message);
                }
                else
                {
                    buffer = Encoding.Unicode.GetBytes(message);
                }
                stream.Write(buffer, 0, buffer.Length); // 버퍼 쓰기
                stream.Flush();
            }
        }

        /// <summary>
        /// 화면에 Text 출력
        /// </summary>
        /// <param name="text"></param>
        private void DisplayText(string text)
        {
            richTextBox1.Invoke((MethodInvoker)delegate { richTextBox1.AppendText(text + "\r\n"); }); // 데이터를 수신창에 표시, 데이터 충돌을 피하기 위해 Invoke 사용
            richTextBox1.Invoke((MethodInvoker)delegate { richTextBox1.ScrollToCaret(); });  // 스크롤을 제일 아래로 설정
        }

        /// <summary>
        /// 접속 Client 출력
        /// </summary>
        /// <param name="userName">사용자명</param>
        /// <param name="div">구분(I: 입력, D: 삭제)</param>
        private void SetUserList(string userName, string div)
        {
            try
            {
                if (div.Equals("I"))
                    listBox1.Items.Add(userName);
                else if (div.Equals("D"))
                    listBox1.Items.Remove(userName);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnSendMessage_Click(object sender, EventArgs e)
        {
            string userName = "Admin";
            string message = txtMessage.Text.Trim();
            string displayMessage = "[" + userName + "] : " + message;

            DisplayText(displayMessage);
            SendMessageAll(message, userName, true); // 모든 Client에게 전송
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            Thread thread1 = new Thread(InitSocket);
            thread1.IsBackground = true;
            thread1.Start();
        }

        /// <summary>
        /// 전송 버튼 클릭 이벤트
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>

    }
}
