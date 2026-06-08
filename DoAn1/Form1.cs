using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics; // Thu vien dieu khien tien trinh he thong ngoài
using Newtonsoft.Json;
using System.Data.SqlClient; // Thư viện lõi điều khiển kết nối SQL Server

namespace DoAn1
{
    public partial class Form1 : Form
    {
        private TcpListener server;
        private Thread serverThread;
        private bool isServerRunning = false;

        //  chuỗi kết nối sql
        private string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=DoAn1_DB;Integrated Security=True;Connect Timeout=30;Encrypt=False;TrustServerCertificate=False;ApplicationIntent=ReadWrite;MultiSubnetFailover=False;";
        // --- DOAN NANG CAP AN TOAN LUONG: Luu thong so co dinh tranh xung dot thread ---
        private string selectedComPort = "COM8";
        private int selectedBaudRate = 9600;
        private int selectedCameraIndex = 1;

        public Form1()
        {
            InitializeComponent();
            // Khoi dong cong cho Socket ngay khi bat app SCADA
            this.Load += (s, e) => { StartSocketServer(); };

            // Dam bao dong giai phong cong an toan tuyet doi khi tat ung dung
            this.FormClosing += (s, e) => {
                isServerRunning = false;
                if (server != null) server.Stop();
            };
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Dua Form ve goc man hinh gon gang
            this.Location = new Point(0, 0);
        }

        // 1. Hàm khoi dong cong cho Server Socket
        private void StartSocketServer()
        {
            try
            {
                server = new TcpListener(IPAddress.Parse("127.0.0.1"), 5000);
                server.Start();
                isServerRunning = true;

                // Tao luong ngam de lang nghe ket noi, tranh treo UI chinh
                serverThread = new Thread(new ThreadStart(ListenForClients));
                serverThread.IsBackground = true; // Luong tu huy khi tat App
                serverThread.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Khong the mo cong Socket: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 2. Vong lap ngam lien tuc cho Python ket noi vao
        private void ListenForClients()
        {
            while (isServerRunning)
            {
                try
                {
                    TcpClient client = server.AcceptTcpClient();
                    NetworkStream stream = client.GetStream();

                    // =========================================================================
                    // DA FIX: lay du lieu tu bien an toan luong selectedComPort, selectedBaudRate...
                    // Tuyet doi khong truy cap truc tiep vao cboComPort.Text tai day!
                    // =========================================================================
                    var configPayload = new
                    {
                        ComPort = selectedComPort,
                        BaudRate = selectedBaudRate,
                        CameraIndex = selectedCameraIndex
                    };

                    // Chuyen thanh chuoi van ban JSON va ket thuc bang ky tu xuong dong '\n'
                    string configJson = JsonConvert.SerializeObject(configPayload) + "\n";
                    byte[] configBytes = Encoding.UTF8.GetBytes(configJson);

                    // Day du lieu qua duong ong sang cho Python
                    stream.Write(configBytes, 0, configBytes.Length);
                    stream.Flush(); // Ep day du lieu di ngay lap tuc
                    // =========================================================================

                    // Sau khi gui cau hinh xong, tao luong ngam de hung luong anh nguoc lai tu Python
                    Thread clientThread = new Thread(new ParameterizedThreadStart(HandleClientCommunication));
                    clientThread.IsBackground = true;
                    clientThread.Start(client);
                }
                catch { break; }
            }
        }

        // 3. Hàm xu ly boc tach goi tin JSON tu Python gui sang theo thoi gian thuc
        private void HandleClientCommunication(object clientObj)
        {
            TcpClient tcpClient = (TcpClient)clientObj;
            NetworkStream stream = tcpClient.GetStream();
            StreamReader reader = new StreamReader(stream, Encoding.UTF8);

            while (isServerRunning && tcpClient.Connected)
            {
                try
                {
                    string jsonLine = reader.ReadLine();
                    if (string.IsNullOrEmpty(jsonLine)) break;

                    // Giai ma chuoi van ban JSON thanh Object C#
                    SocketPayload payload = JsonConvert.DeserializeObject<SocketPayload>(jsonLine);

                    if (payload != null)
                    {
                        // Ep du lieu chay bang luong UI de cap nhat PictureBox/Label mot cach an toan
                        this.BeginInvoke(new Action(() =>
                        {
                            UpdateSCADAInterface(payload);
                        }));
                    }
                }
                catch { break; }
            }
            tcpClient.Close();
        }

        // 4. Hàm dieu phoi hinh anh va so lieu len cac linh kien giao dien
        private void UpdateSCADAInterface(SocketPayload payload)
        {
            try
            {
                byte[] imageBytes = Convert.FromBase64String(payload.ImageBase64);
                using (MemoryStream ms = new MemoryStream(imageBytes))
                {
                    using (Image tempImg = Image.FromStream(ms))
                    {
                        // KICH BAN 1: Luong video truc tiep lien tuc (Live Stream)
                        if (payload.DataType == "LIVE")
                        {
                            if (picCameraRaw.Image != null) picCameraRaw.Image.Dispose();
                            picCameraRaw.Image = new Bitmap(tempImg); // Tranh loi bo nho dem GDI+
                        }
                        // KICH BAN 2: Luong ket qua sau khi AI YOLO quet xong
                        else if (payload.DataType == "RESULT")
                        {
                            if (picCameraAI.Image != null) picCameraAI.Image.Dispose();
                            picCameraAI.Image = new Bitmap(tempImg);

                            // Boc du lieu ket qua phan tich chat luong bo mach
                            if (payload.AIData != null)
                            {
                                string status = payload.AIData.ContainsKey("status") ? payload.AIData["status"].ToString() : "NG";

                                if (status == "PASS")
                                {
                                    lblStatusBanner.Text = "INSPECTION PASS (OK)";
                                    lblStatusBanner.BackColor = Color.MediumSeaGreen;
                                    lblStatusBanner.ForeColor = Color.White;

                                    int currentOK = int.Parse(lblCountOK.Text) + 1;
                                    lblCountOK.Text = currentOK.ToString();
                                }
                                else
                                {
                                    lblStatusBanner.Text = "DEFECT DETECTED (NG)";
                                    lblStatusBanner.BackColor = Color.Crimson;
                                    lblStatusBanner.ForeColor = Color.White;

                                    int currentNG = int.Parse(lblCountNG.Text) + 1;
                                    lblCountNG.Text = currentNG.ToString();
                                }

                                int total = int.Parse(lblCountOK.Text) + int.Parse(lblCountNG.Text);
                                lblTotal.Text = total.ToString();

                                // TỰ ĐỘNG GHI KẾT QUẢ AI VÀO DATABASE SQL SERVER KHI CHỤP QUÉT
                                // =========================================================================
                                string errorDetails = (status == "PASS") ? "Mạch đạt tiêu chuẩn chuẩn hóa." : "Phát hiện lỗi linh kiện!";
                                string savedImgPath = Path.Combine(Application.StartupPath, $"Captured_{DateTime.Now:yyyyMMdd_HHmmss}.jpg");

                                using (SqlConnection conn = new SqlConnection(connectionString))
                                {
                                    string query = "INSERT INTO InspectionHistory (Status, Details, ImagePath) VALUES (@Status, @Details, @ImagePath)";
                                    using (SqlCommand cmd = new SqlCommand(query, conn))
                                    {
                                        cmd.Parameters.AddWithValue("@Status", status);
                                        cmd.Parameters.AddWithValue("@Details", errorDetails);
                                        cmd.Parameters.AddWithValue("@ImagePath", savedImgPath);
                                        try
                                        {
                                            conn.Open();
                                            cmd.ExecuteNonQuery(); // Kích nổ lệnh ghi xuống SQL Server
                                        }
                                        catch (Exception ex) { System.Diagnostics.Debug.WriteLine("Lỗi ghi SQL ngầm: " + ex.Message); }
                                    }
                                }

                                // Gọi hàm cập nhật hiển thị lên Frontend để bảng nảy số dòng mới ngay lập tức
                                LoadDataFromSQL();
                                // =========================================================================
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Loi cap nhat UI: " + ex.Message);
            }
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            // Chuc nang nut start manual neu co
        }

        // Su kien bam nut CONNECT tren giao dien chinh
        private void btnConnect_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(cboComPort.Text) || string.IsNullOrEmpty(cboBaudrate.Text) || string.IsNullOrEmpty(cboCamera.Text))
            {
                MessageBox.Show("Vui long chon day du Cong COM, Baudrate va Camera truoc khi ket noi!", "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!isServerRunning)
            {
                // =========================================================================
                // BUOC CHOT: Chop thong so tu UI luu vao cac bien an toan ngay tai Luong Chinh!
                // =========================================================================
                selectedComPort = cboComPort.Text;
                if (!int.TryParse(cboBaudrate.Text, out selectedBaudRate)) selectedBaudRate = 9600;

                int camIndex = 1;
                string camText = cboCamera.Text.ToLower();
                if (camText.Contains("0")) camIndex = 0;
                else if (camText.Contains("2")) camIndex = 2;
                selectedCameraIndex = camIndex;
                // =========================================================================

                // Khoi dong cong cho Socket Server mang
                StartSocketServer();

                btnConnect.Text = "DISCONNECT";
                btnConnect.BackColor = Color.Crimson;

                // Tu dong ra lenh kich hoat file Python chay song song
                AutoStartPythonBackend();
            }
            else
            {
                isServerRunning = false;
                if (server != null) server.Stop();
                btnConnect.Text = "CONNECT";
                btnConnect.BackColor = Color.DodgerBlue;
            }
        }

        // Hàm tu dong goi tien trinh Windows kich hoat file Python chay ngam
        private void AutoStartPythonBackend()
        {
            try
            {
                ProcessStartInfo startInfo = new ProcessStartInfo();
                startInfo.FileName = "py";
                startInfo.Arguments = "main.py";

                string pythonFolder = Path.Combine(Application.StartupPath, @"..\..\..\aI\-n-1");
                startInfo.WorkingDirectory = Path.GetFullPath(pythonFolder);

                startInfo.CreateNoWindow = false; // De bang den hien len giup ban de nhin LOG ket noi
                startInfo.UseShellExecute = true;

                Process.Start(startInfo);
                System.Diagnostics.Debug.WriteLine("[SCADA] Da tu dong kich hoat Python Backend thanh cong.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Khong the tu dong kich hoat loi AI Python! Chi tiet: " + ex.Message,
                                "Canh bao cau hinh", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void LoadDataFromSQL(string filterCondition = "")
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                // Truy vấn lấy dữ liệu (Sắp xếp dòng mới nhất lộn ngược lên đầu bảng)
                string query = "SELECT STT, Timestamp, Status, Details, ImagePath FROM InspectionHistory " + filterCondition + " ORDER BY STT DESC";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                try
                {
                    conn.Open();
                    da.Fill(dt);

                    // Ép bảng dgvHistory trên giao diện hiển thị dữ liệu
                    dgvHistory.DataSource = dt;

                    // Định cấu hình tỷ lệ các cột cho vừa mắt
                    if (dgvHistory.Columns["STT"] != null) dgvHistory.Columns["STT"].Width = 60;
                    if (dgvHistory.Columns["Timestamp"] != null) dgvHistory.Columns["Timestamp"].Width = 160;
                    if (dgvHistory.Columns["Status"] != null) dgvHistory.Columns["Status"].Width = 100;
                    if (dgvHistory.Columns["ImagePath"] != null) dgvHistory.Columns["ImagePath"].Visible = false; // Ẩn đường dẫn ảnh vật lý
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Lỗi đồng bộ bảng: " + ex.Message);
                }
            }
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            string dateStr = dtpFilterDate.Value.ToString("yyyy-MM-dd"); // Ép về chuẩn ngày của SQL Server
            string statusFilter = cboStatusFilter.Text;

            // Thiết lập mệnh đề WHERE tìm kiếm theo đúng ngày được chọn
            string condition = $"WHERE CONVERT(date, Timestamp) = '{dateStr}'";

            // Phân loại trạng thái nếu người dùng không chọn 'ALL'
            if (statusFilter == "PASS (OK)") condition += " AND Status = 'PASS'";
            else if (statusFilter == "FAIL (NG)") condition += " AND Status = 'NG'";

            // Thực hiện múc dữ liệu đã lọc đổ lên Frontend
            LoadDataFromSQL(condition);
        }

        private void btnClearLog_Click(object sender, EventArgs e)
        {
            cboStatusFilter.SelectedIndex = 0;   // Đưa ô chọn trạng thái về 'ALL'
            dtpFilterDate.Value = DateTime.Now;  // Đưa ô chọn ngày về hôm nay
            LoadDataFromSQL();                   // Hiển thị lại toàn bộ lịch sử tổng
        }

        private void btnExportCSV_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "CSV File (*.csv)|*.csv|Excel Workbook (*.xls)|*.xls";
            sfd.FileName = $"BaoCao_VanHanh_QC_{DateTime.Now:yyyyMMdd_HHmmss}";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    StringBuilder sb = new StringBuilder();
                    // Ghi tiêu đề cột viết bằng tiếng Việt không dấu để Excel đọc không bị lỗi font
                    sb.AppendLine("STT,Thoi Gian Quet,Trang Thai,Chi Tiet QC,Duong Dan Anh");

                    if (dgvHistory.DataSource is DataTable dt)
                    {
                        foreach (DataRow row in dt.Rows)
                        {
                            // Clean dấu phẩy trong chuỗi chi tiết để tránh làm lệch ô cột của cấu trúc CSV
                            string cleanDetails = row["Details"].ToString().Replace(",", ";").Replace("\n", " ");
                            string line = $"{row["STT"]},{row["Timestamp"]},{row["Status"]},{cleanDetails},{row["ImagePath"]}";
                            sb.AppendLine(line);
                        }
                    }

                    File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                    MessageBox.Show("Đã xuất file báo cáo vận hành Historian thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi xuất file: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}