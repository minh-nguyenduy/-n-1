
namespace DoAn1
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panelControlLeft = new System.Windows.Forms.Panel();
            this.grpConnection = new System.Windows.Forms.GroupBox();
            this.pnlStatusLED = new System.Windows.Forms.Panel();
            this.btnConnect = new System.Windows.Forms.Button();
            this.cboCamera = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.cboBaudrate = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.cboComPort = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.grpMode = new System.Windows.Forms.GroupBox();
            this.radManual = new System.Windows.Forms.RadioButton();
            this.radAuto = new System.Windows.Forms.RadioButton();
            this.btnEStop = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.btnStart = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.pnlTotal = new System.Windows.Forms.Panel();
            this.lblTotal = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.pnlTotalNG = new System.Windows.Forms.Panel();
            this.lblCountNG = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.pnlTotalOK = new System.Windows.Forms.Panel();
            this.lblCountOK = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lblStatusBanner = new System.Windows.Forms.Label();
            this.picCameraAI = new System.Windows.Forms.PictureBox();
            this.picCameraRaw = new System.Windows.Forms.PictureBox();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.pnlFilterHeader = new System.Windows.Forms.Panel();
            this.label8 = new System.Windows.Forms.Label();
            this.dtpFilterDate = new System.Windows.Forms.DateTimePicker();
            this.label9 = new System.Windows.Forms.Label();
            this.cboStatusFilter = new System.Windows.Forms.ComboBox();
            this.btnFilter = new System.Windows.Forms.Button();
            this.btnClearLog = new System.Windows.Forms.Button();
            this.btnExportCSV = new System.Windows.Forms.Button();
            this.dgvHistory = new System.Windows.Forms.DataGridView();
            this.grpMnyBelt = new System.Windows.Forms.GroupBox();
            this.grpMnyRobot = new System.Windows.Forms.GroupBox();
            this.grpMnyLights = new System.Windows.Forms.GroupBox();
            this.btnMnyBeltStart = new System.Windows.Forms.Button();
            this.btnMnyBeltStop = new System.Windows.Forms.Button();
            this.label10 = new System.Windows.Forms.Label();
            this.trackBar1 = new System.Windows.Forms.TrackBar();
            this.lblMnyBeltSpeedVal = new System.Windows.Forms.Label();
            this.pnlLightRun = new System.Windows.Forms.Panel();
            this.label11 = new System.Windows.Forms.Label();
            this.pnlLightStop = new System.Windows.Forms.Panel();
            this.label12 = new System.Windows.Forms.Label();
            this.pnlLightEStop = new System.Windows.Forms.Panel();
            this.label13 = new System.Windows.Forms.Label();
            this.panelControlLeft.SuspendLayout();
            this.grpConnection.SuspendLayout();
            this.grpMode.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.pnlTotal.SuspendLayout();
            this.pnlTotalNG.SuspendLayout();
            this.pnlTotalOK.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picCameraAI)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picCameraRaw)).BeginInit();
            this.tabPage2.SuspendLayout();
            this.tabPage3.SuspendLayout();
            this.pnlFilterHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistory)).BeginInit();
            this.grpMnyBelt.SuspendLayout();
            this.grpMnyLights.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar1)).BeginInit();
            this.SuspendLayout();
            // 
            // panelControlLeft
            // 
            this.panelControlLeft.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelControlLeft.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelControlLeft.Controls.Add(this.grpConnection);
            this.panelControlLeft.Controls.Add(this.grpMode);
            this.panelControlLeft.Controls.Add(this.btnEStop);
            this.panelControlLeft.Controls.Add(this.btnStop);
            this.panelControlLeft.Controls.Add(this.btnStart);
            this.panelControlLeft.Controls.Add(this.label1);
            this.panelControlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelControlLeft.Location = new System.Drawing.Point(0, 0);
            this.panelControlLeft.Name = "panelControlLeft";
            this.panelControlLeft.Size = new System.Drawing.Size(384, 944);
            this.panelControlLeft.TabIndex = 0;
            // 
            // grpConnection
            // 
            this.grpConnection.Controls.Add(this.pnlStatusLED);
            this.grpConnection.Controls.Add(this.btnConnect);
            this.grpConnection.Controls.Add(this.cboCamera);
            this.grpConnection.Controls.Add(this.label4);
            this.grpConnection.Controls.Add(this.cboBaudrate);
            this.grpConnection.Controls.Add(this.label3);
            this.grpConnection.Controls.Add(this.cboComPort);
            this.grpConnection.Controls.Add(this.label2);
            this.grpConnection.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpConnection.Location = new System.Drawing.Point(34, 612);
            this.grpConnection.Name = "grpConnection";
            this.grpConnection.Size = new System.Drawing.Size(309, 317);
            this.grpConnection.TabIndex = 5;
            this.grpConnection.TabStop = false;
            this.grpConnection.Text = "CONNECTION";
            // 
            // pnlStatusLED
            // 
            this.pnlStatusLED.BackColor = System.Drawing.Color.Red;
            this.pnlStatusLED.Location = new System.Drawing.Point(32, 268);
            this.pnlStatusLED.Name = "pnlStatusLED";
            this.pnlStatusLED.Size = new System.Drawing.Size(20, 20);
            this.pnlStatusLED.TabIndex = 7;
            // 
            // btnConnect
            // 
            this.btnConnect.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnConnect.FlatAppearance.BorderSize = 0;
            this.btnConnect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConnect.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConnect.ForeColor = System.Drawing.Color.White;
            this.btnConnect.Location = new System.Drawing.Point(85, 252);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Size = new System.Drawing.Size(200, 50);
            this.btnConnect.TabIndex = 6;
            this.btnConnect.Text = "CONNECT";
            this.btnConnect.UseVisualStyleBackColor = false;
            this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);
            // 
            // cboCamera
            // 
            this.cboCamera.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCamera.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboCamera.FormattingEnabled = true;
            this.cboCamera.Items.AddRange(new object[] {
            "Camera 1",
            "Camera 2"});
            this.cboCamera.Location = new System.Drawing.Point(166, 189);
            this.cboCamera.Name = "cboCamera";
            this.cboCamera.Size = new System.Drawing.Size(121, 46);
            this.cboCamera.TabIndex = 5;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(8, 192);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(117, 38);
            this.label4.TabIndex = 4;
            this.label4.Text = "Camera:";
            // 
            // cboBaudrate
            // 
            this.cboBaudrate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBaudrate.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboBaudrate.FormattingEnabled = true;
            this.cboBaudrate.Items.AddRange(new object[] {
            "9600",
            "19200",
            "38400",
            "57600",
            "115200"});
            this.cboBaudrate.Location = new System.Drawing.Point(166, 121);
            this.cboBaudrate.Name = "cboBaudrate";
            this.cboBaudrate.Size = new System.Drawing.Size(121, 46);
            this.cboBaudrate.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(8, 124);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(133, 38);
            this.label3.TabIndex = 2;
            this.label3.Text = "Baudrate:";
            // 
            // cboComPort
            // 
            this.cboComPort.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboComPort.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboComPort.FormattingEnabled = true;
            this.cboComPort.Items.AddRange(new object[] {
            "COM0",
            "COM1",
            "COM2",
            "COM3",
            "COM4",
            "COM5",
            "COM6",
            "COM7",
            "COM8",
            "COM9",
            "COM10"});
            this.cboComPort.Location = new System.Drawing.Point(166, 56);
            this.cboComPort.Name = "cboComPort";
            this.cboComPort.Size = new System.Drawing.Size(121, 46);
            this.cboComPort.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(8, 59);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(143, 38);
            this.label2.TabIndex = 0;
            this.label2.Text = "COM Port:";
            // 
            // grpMode
            // 
            this.grpMode.Controls.Add(this.radManual);
            this.grpMode.Controls.Add(this.radAuto);
            this.grpMode.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpMode.Location = new System.Drawing.Point(34, 428);
            this.grpMode.Name = "grpMode";
            this.grpMode.Size = new System.Drawing.Size(309, 122);
            this.grpMode.TabIndex = 4;
            this.grpMode.TabStop = false;
            this.grpMode.Text = "OPERATION MODE";
            // 
            // radManual
            // 
            this.radManual.AutoSize = true;
            this.radManual.Location = new System.Drawing.Point(143, 54);
            this.radManual.Name = "radManual";
            this.radManual.Size = new System.Drawing.Size(160, 42);
            this.radManual.TabIndex = 1;
            this.radManual.TabStop = true;
            this.radManual.Text = "MANUAL";
            this.radManual.UseVisualStyleBackColor = true;
            // 
            // radAuto
            // 
            this.radAuto.AutoSize = true;
            this.radAuto.Location = new System.Drawing.Point(9, 54);
            this.radAuto.Name = "radAuto";
            this.radAuto.Size = new System.Drawing.Size(116, 42);
            this.radAuto.TabIndex = 0;
            this.radAuto.TabStop = true;
            this.radAuto.Text = "AUTO";
            this.radAuto.UseVisualStyleBackColor = true;
            // 
            // btnEStop
            // 
            this.btnEStop.BackColor = System.Drawing.Color.Crimson;
            this.btnEStop.FlatAppearance.BorderSize = 0;
            this.btnEStop.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEStop.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEStop.ForeColor = System.Drawing.Color.White;
            this.btnEStop.Location = new System.Drawing.Point(34, 228);
            this.btnEStop.Name = "btnEStop";
            this.btnEStop.Size = new System.Drawing.Size(309, 100);
            this.btnEStop.TabIndex = 3;
            this.btnEStop.Text = "E - STOP";
            this.btnEStop.UseVisualStyleBackColor = false;
            // 
            // btnStop
            // 
            this.btnStop.BackColor = System.Drawing.Color.DarkOrange;
            this.btnStop.FlatAppearance.BorderSize = 0;
            this.btnStop.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStop.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStop.ForeColor = System.Drawing.Color.White;
            this.btnStop.Location = new System.Drawing.Point(193, 129);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(150, 75);
            this.btnStop.TabIndex = 2;
            this.btnStop.Text = "STOP";
            this.btnStop.UseVisualStyleBackColor = false;
            // 
            // btnStart
            // 
            this.btnStart.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.btnStart.FlatAppearance.BorderSize = 0;
            this.btnStart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStart.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStart.ForeColor = System.Drawing.Color.White;
            this.btnStart.Location = new System.Drawing.Point(34, 129);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(150, 75);
            this.btnStart.TabIndex = 1;
            this.btnStart.Text = "START";
            this.btnStart.UseVisualStyleBackColor = false;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(108, 8);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(146, 38);
            this.label1.TabIndex = 0;
            this.label1.Text = "CONTROL";
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabControl1.ItemSize = new System.Drawing.Size(200, 55);
            this.tabControl1.Location = new System.Drawing.Point(384, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1514, 944);
            this.tabControl1.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.tabControl1.TabIndex = 1;
            this.tabControl1.Tag = "";
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.pnlTotal);
            this.tabPage1.Controls.Add(this.pnlTotalNG);
            this.tabPage1.Controls.Add(this.pnlTotalOK);
            this.tabPage1.Controls.Add(this.lblStatusBanner);
            this.tabPage1.Controls.Add(this.picCameraAI);
            this.tabPage1.Controls.Add(this.picCameraRaw);
            this.tabPage1.Location = new System.Drawing.Point(4, 59);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1506, 881);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "HOME";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // pnlTotal
            // 
            this.pnlTotal.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTotal.Controls.Add(this.lblTotal);
            this.pnlTotal.Controls.Add(this.label7);
            this.pnlTotal.Location = new System.Drawing.Point(1026, 680);
            this.pnlTotal.Name = "pnlTotal";
            this.pnlTotal.Size = new System.Drawing.Size(460, 191);
            this.pnlTotal.TabIndex = 8;
            // 
            // lblTotal
            // 
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 48F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotal.Location = new System.Drawing.Point(32, 65);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(400, 110);
            this.lblTotal.TabIndex = 6;
            this.lblTotal.Text = "0";
            this.lblTotal.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(26, 10);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(288, 45);
            this.label7.TabIndex = 5;
            this.label7.Text = "TOTAL PROCESSED";
            // 
            // pnlTotalNG
            // 
            this.pnlTotalNG.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlTotalNG.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTotalNG.Controls.Add(this.lblCountNG);
            this.pnlTotalNG.Controls.Add(this.label6);
            this.pnlTotalNG.Location = new System.Drawing.Point(523, 680);
            this.pnlTotalNG.Name = "pnlTotalNG";
            this.pnlTotalNG.Size = new System.Drawing.Size(460, 191);
            this.pnlTotalNG.TabIndex = 8;
            // 
            // lblCountNG
            // 
            this.lblCountNG.Font = new System.Drawing.Font("Segoe UI", 48F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCountNG.ForeColor = System.Drawing.Color.Crimson;
            this.lblCountNG.Location = new System.Drawing.Point(27, 65);
            this.lblCountNG.Name = "lblCountNG";
            this.lblCountNG.Size = new System.Drawing.Size(400, 110);
            this.lblCountNG.TabIndex = 5;
            this.lblCountNG.Text = "0";
            this.lblCountNG.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(27, 10);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(165, 45);
            this.label6.TabIndex = 4;
            this.label6.Text = "TOTAL NG";
            // 
            // pnlTotalOK
            // 
            this.pnlTotalOK.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlTotalOK.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTotalOK.Controls.Add(this.lblCountOK);
            this.pnlTotalOK.Controls.Add(this.label5);
            this.pnlTotalOK.Location = new System.Drawing.Point(20, 680);
            this.pnlTotalOK.Name = "pnlTotalOK";
            this.pnlTotalOK.Size = new System.Drawing.Size(460, 191);
            this.pnlTotalOK.TabIndex = 7;
            // 
            // lblCountOK
            // 
            this.lblCountOK.Font = new System.Drawing.Font("Segoe UI", 48F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCountOK.ForeColor = System.Drawing.Color.Green;
            this.lblCountOK.Location = new System.Drawing.Point(27, 59);
            this.lblCountOK.Name = "lblCountOK";
            this.lblCountOK.Size = new System.Drawing.Size(400, 110);
            this.lblCountOK.TabIndex = 4;
            this.lblCountOK.Text = "0";
            this.lblCountOK.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(23, 10);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(200, 40);
            this.label5.TabIndex = 3;
            this.label5.Text = "TOTAL OK";
            // 
            // lblStatusBanner
            // 
            this.lblStatusBanner.Font = new System.Drawing.Font("Segoe UI Semibold", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatusBanner.Location = new System.Drawing.Point(20, 540);
            this.lblStatusBanner.Name = "lblStatusBanner";
            this.lblStatusBanner.Size = new System.Drawing.Size(1466, 90);
            this.lblStatusBanner.TabIndex = 6;
            this.lblStatusBanner.Text = "WAITING FOR INSPECTION...";
            this.lblStatusBanner.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // picCameraAI
            // 
            this.picCameraAI.Location = new System.Drawing.Point(776, 30);
            this.picCameraAI.Name = "picCameraAI";
            this.picCameraAI.Size = new System.Drawing.Size(710, 480);
            this.picCameraAI.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picCameraAI.TabIndex = 1;
            this.picCameraAI.TabStop = false;
            // 
            // picCameraRaw
            // 
            this.picCameraRaw.Location = new System.Drawing.Point(20, 30);
            this.picCameraRaw.Name = "picCameraRaw";
            this.picCameraRaw.Size = new System.Drawing.Size(710, 480);
            this.picCameraRaw.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picCameraRaw.TabIndex = 0;
            this.picCameraRaw.TabStop = false;
            // 
            // tabPage2
            // 
            this.tabPage2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(246)))), ((int)(((byte)(248)))));
            this.tabPage2.Controls.Add(this.grpMnyLights);
            this.tabPage2.Controls.Add(this.grpMnyRobot);
            this.tabPage2.Controls.Add(this.grpMnyBelt);
            this.tabPage2.Location = new System.Drawing.Point(4, 59);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1506, 881);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "MANUAL";
            // 
            // tabPage3
            // 
            this.tabPage3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(246)))), ((int)(((byte)(248)))));
            this.tabPage3.Controls.Add(this.dgvHistory);
            this.tabPage3.Controls.Add(this.pnlFilterHeader);
            this.tabPage3.Location = new System.Drawing.Point(4, 59);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(1506, 881);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "DATA";
            // 
            // pnlFilterHeader
            // 
            this.pnlFilterHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(235)))), ((int)(((byte)(240)))));
            this.pnlFilterHeader.Controls.Add(this.btnExportCSV);
            this.pnlFilterHeader.Controls.Add(this.btnClearLog);
            this.pnlFilterHeader.Controls.Add(this.btnFilter);
            this.pnlFilterHeader.Controls.Add(this.cboStatusFilter);
            this.pnlFilterHeader.Controls.Add(this.label9);
            this.pnlFilterHeader.Controls.Add(this.dtpFilterDate);
            this.pnlFilterHeader.Controls.Add(this.label8);
            this.pnlFilterHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilterHeader.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlFilterHeader.Location = new System.Drawing.Point(3, 3);
            this.pnlFilterHeader.Name = "pnlFilterHeader";
            this.pnlFilterHeader.Size = new System.Drawing.Size(1500, 80);
            this.pnlFilterHeader.TabIndex = 0;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.label8.Location = new System.Drawing.Point(20, 25);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(128, 30);
            this.label8.TabIndex = 0;
            this.label8.Text = "Select date:";
            // 
            // dtpFilterDate
            // 
            this.dtpFilterDate.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpFilterDate.Location = new System.Drawing.Point(154, 20);
            this.dtpFilterDate.Name = "dtpFilterDate";
            this.dtpFilterDate.Size = new System.Drawing.Size(180, 37);
            this.dtpFilterDate.TabIndex = 1;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(377, 25);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(78, 30);
            this.label9.TabIndex = 2;
            this.label9.Text = "Status:";
            // 
            // cboStatusFilter
            // 
            this.cboStatusFilter.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboStatusFilter.FormattingEnabled = true;
            this.cboStatusFilter.Location = new System.Drawing.Point(461, 20);
            this.cboStatusFilter.Name = "cboStatusFilter";
            this.cboStatusFilter.Size = new System.Drawing.Size(121, 38);
            this.cboStatusFilter.TabIndex = 3;
            // 
            // btnFilter
            // 
            this.btnFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.btnFilter.FlatAppearance.BorderSize = 0;
            this.btnFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFilter.ForeColor = System.Drawing.Color.White;
            this.btnFilter.Location = new System.Drawing.Point(610, 20);
            this.btnFilter.Name = "btnFilter";
            this.btnFilter.Size = new System.Drawing.Size(140, 40);
            this.btnFilter.TabIndex = 4;
            this.btnFilter.Text = "FILTER";
            this.btnFilter.UseVisualStyleBackColor = false;
            this.btnFilter.Click += new System.EventHandler(this.btnFilter_Click);
            // 
            // btnClearLog
            // 
            this.btnClearLog.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(140)))), ((int)(((byte)(141)))));
            this.btnClearLog.FlatAppearance.BorderSize = 0;
            this.btnClearLog.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearLog.ForeColor = System.Drawing.Color.White;
            this.btnClearLog.Location = new System.Drawing.Point(765, 20);
            this.btnClearLog.Name = "btnClearLog";
            this.btnClearLog.Size = new System.Drawing.Size(140, 40);
            this.btnClearLog.TabIndex = 5;
            this.btnClearLog.Text = "UNDO";
            this.btnClearLog.UseVisualStyleBackColor = false;
            this.btnClearLog.Click += new System.EventHandler(this.btnClearLog_Click);
            // 
            // btnExportCSV
            // 
            this.btnExportCSV.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExportCSV.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.btnExportCSV.FlatAppearance.BorderSize = 0;
            this.btnExportCSV.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportCSV.ForeColor = System.Drawing.Color.White;
            this.btnExportCSV.Location = new System.Drawing.Point(1260, 20);
            this.btnExportCSV.Name = "btnExportCSV";
            this.btnExportCSV.Size = new System.Drawing.Size(220, 40);
            this.btnExportCSV.TabIndex = 6;
            this.btnExportCSV.Text = "EXPORT CSV";
            this.btnExportCSV.UseVisualStyleBackColor = false;
            this.btnExportCSV.Click += new System.EventHandler(this.btnExportCSV_Click);
            // 
            // dgvHistory
            // 
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(244)))), ((int)(((byte)(248)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.DarkOrange;
            this.dgvHistory.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvHistory.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvHistory.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(57)))), ((int)(((byte)(85)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.DarkOrange;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvHistory.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvHistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHistory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvHistory.Location = new System.Drawing.Point(3, 83);
            this.dgvHistory.Name = "dgvHistory";
            this.dgvHistory.RowHeadersWidth = 62;
            this.dgvHistory.RowTemplate.Height = 35;
            this.dgvHistory.Size = new System.Drawing.Size(1500, 795);
            this.dgvHistory.TabIndex = 1;
            // 
            // grpMnyBelt
            // 
            this.grpMnyBelt.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.grpMnyBelt.BackColor = System.Drawing.Color.White;
            this.grpMnyBelt.Controls.Add(this.lblMnyBeltSpeedVal);
            this.grpMnyBelt.Controls.Add(this.trackBar1);
            this.grpMnyBelt.Controls.Add(this.label10);
            this.grpMnyBelt.Controls.Add(this.btnMnyBeltStop);
            this.grpMnyBelt.Controls.Add(this.btnMnyBeltStart);
            this.grpMnyBelt.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpMnyBelt.Location = new System.Drawing.Point(20, 20);
            this.grpMnyBelt.Name = "grpMnyBelt";
            this.grpMnyBelt.Size = new System.Drawing.Size(420, 820);
            this.grpMnyBelt.TabIndex = 0;
            this.grpMnyBelt.TabStop = false;
            this.grpMnyBelt.Text = "CONVEYOR CONTROL";
            // 
            // grpMnyRobot
            // 
            this.grpMnyRobot.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpMnyRobot.BackColor = System.Drawing.Color.White;
            this.grpMnyRobot.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpMnyRobot.Location = new System.Drawing.Point(460, 20);
            this.grpMnyRobot.Name = "grpMnyRobot";
            this.grpMnyRobot.Size = new System.Drawing.Size(580, 820);
            this.grpMnyRobot.TabIndex = 1;
            this.grpMnyRobot.TabStop = false;
            this.grpMnyRobot.Text = "5-DOF ROBOTIC ARM";
            // 
            // grpMnyLights
            // 
            this.grpMnyLights.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpMnyLights.BackColor = System.Drawing.Color.White;
            this.grpMnyLights.Controls.Add(this.label13);
            this.grpMnyLights.Controls.Add(this.pnlLightEStop);
            this.grpMnyLights.Controls.Add(this.label12);
            this.grpMnyLights.Controls.Add(this.pnlLightStop);
            this.grpMnyLights.Controls.Add(this.label11);
            this.grpMnyLights.Controls.Add(this.pnlLightRun);
            this.grpMnyLights.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpMnyLights.Location = new System.Drawing.Point(1060, 20);
            this.grpMnyLights.Name = "grpMnyLights";
            this.grpMnyLights.Size = new System.Drawing.Size(420, 820);
            this.grpMnyLights.TabIndex = 2;
            this.grpMnyLights.TabStop = false;
            this.grpMnyLights.Text = "LIGHTS SYSTEM";
            // 
            // btnMnyBeltStart
            // 
            this.btnMnyBeltStart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnMnyBeltStart.FlatAppearance.BorderSize = 0;
            this.btnMnyBeltStart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMnyBeltStart.ForeColor = System.Drawing.Color.White;
            this.btnMnyBeltStart.Location = new System.Drawing.Point(40, 60);
            this.btnMnyBeltStart.Name = "btnMnyBeltStart";
            this.btnMnyBeltStart.Size = new System.Drawing.Size(150, 60);
            this.btnMnyBeltStart.TabIndex = 5;
            this.btnMnyBeltStart.Text = "RUN";
            this.btnMnyBeltStart.UseVisualStyleBackColor = false;
            // 
            // btnMnyBeltStop
            // 
            this.btnMnyBeltStop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(126)))), ((int)(((byte)(34)))));
            this.btnMnyBeltStop.FlatAppearance.BorderSize = 0;
            this.btnMnyBeltStop.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMnyBeltStop.ForeColor = System.Drawing.Color.White;
            this.btnMnyBeltStop.Location = new System.Drawing.Point(220, 60);
            this.btnMnyBeltStop.Name = "btnMnyBeltStop";
            this.btnMnyBeltStop.Size = new System.Drawing.Size(150, 60);
            this.btnMnyBeltStop.TabIndex = 6;
            this.btnMnyBeltStop.Text = "STOP";
            this.btnMnyBeltStop.UseVisualStyleBackColor = false;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.label10.Location = new System.Drawing.Point(40, 160);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(210, 32);
            this.label10.TabIndex = 7;
            this.label10.Text = "Set speed (PWM): ";
            // 
            // trackBar1
            // 
            this.trackBar1.Location = new System.Drawing.Point(40, 200);
            this.trackBar1.Maximum = 255;
            this.trackBar1.Name = "trackBar1";
            this.trackBar1.Size = new System.Drawing.Size(330, 69);
            this.trackBar1.TabIndex = 8;
            this.trackBar1.TickFrequency = 25;
            // 
            // lblMnyBeltSpeedVal
            // 
            this.lblMnyBeltSpeedVal.AutoSize = true;
            this.lblMnyBeltSpeedVal.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMnyBeltSpeedVal.ForeColor = System.Drawing.Color.MediumBlue;
            this.lblMnyBeltSpeedVal.Location = new System.Drawing.Point(40, 268);
            this.lblMnyBeltSpeedVal.Name = "lblMnyBeltSpeedVal";
            this.lblMnyBeltSpeedVal.Size = new System.Drawing.Size(246, 30);
            this.lblMnyBeltSpeedVal.TabIndex = 9;
            this.lblMnyBeltSpeedVal.Text = "Current speed: 0 / 255";
            // 
            // pnlLightRun
            // 
            this.pnlLightRun.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(60)))), ((int)(((byte)(30)))));
            this.pnlLightRun.Location = new System.Drawing.Point(50, 70);
            this.pnlLightRun.Name = "pnlLightRun";
            this.pnlLightRun.Size = new System.Drawing.Size(50, 50);
            this.pnlLightRun.TabIndex = 0;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.label11.Location = new System.Drawing.Point(120, 82);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(214, 32);
            this.label11.TabIndex = 8;
            this.label11.Text = "SYSTEM RUNNING";
            // 
            // pnlLightStop
            // 
            this.pnlLightStop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(20)))));
            this.pnlLightStop.Location = new System.Drawing.Point(50, 150);
            this.pnlLightStop.Name = "pnlLightStop";
            this.pnlLightStop.Size = new System.Drawing.Size(50, 50);
            this.pnlLightStop.TabIndex = 9;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.label12.Location = new System.Drawing.Point(120, 162);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(206, 32);
            this.label12.TabIndex = 10;
            this.label12.Text = "SYSTEM STOPPED";
            // 
            // pnlLightEStop
            // 
            this.pnlLightEStop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.pnlLightEStop.Location = new System.Drawing.Point(50, 230);
            this.pnlLightEStop.Name = "pnlLightEStop";
            this.pnlLightEStop.Size = new System.Drawing.Size(50, 50);
            this.pnlLightEStop.TabIndex = 11;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.Color.Crimson;
            this.label13.Location = new System.Drawing.Point(120, 242);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(212, 32);
            this.label13.TabIndex = 12;
            this.label13.Text = "EMERGENCY STOP";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1898, 944);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.panelControlLeft);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.panelControlLeft.ResumeLayout(false);
            this.panelControlLeft.PerformLayout();
            this.grpConnection.ResumeLayout(false);
            this.grpConnection.PerformLayout();
            this.grpMode.ResumeLayout(false);
            this.grpMode.PerformLayout();
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.pnlTotal.ResumeLayout(false);
            this.pnlTotal.PerformLayout();
            this.pnlTotalNG.ResumeLayout(false);
            this.pnlTotalNG.PerformLayout();
            this.pnlTotalOK.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picCameraAI)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picCameraRaw)).EndInit();
            this.tabPage2.ResumeLayout(false);
            this.tabPage3.ResumeLayout(false);
            this.pnlFilterHeader.ResumeLayout(false);
            this.pnlFilterHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistory)).EndInit();
            this.grpMnyBelt.ResumeLayout(false);
            this.grpMnyBelt.PerformLayout();
            this.grpMnyLights.ResumeLayout(false);
            this.grpMnyLights.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelControlLeft;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.GroupBox grpConnection;
        private System.Windows.Forms.ComboBox cboCamera;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cboBaudrate;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cboComPort;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox grpMode;
        private System.Windows.Forms.RadioButton radManual;
        private System.Windows.Forms.RadioButton radAuto;
        private System.Windows.Forms.Button btnEStop;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Panel pnlStatusLED;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.Panel pnlTotal;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Panel pnlTotalNG;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Panel pnlTotalOK;
        private System.Windows.Forms.Label lblCountOK;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblStatusBanner;
        private System.Windows.Forms.PictureBox picCameraAI;
        private System.Windows.Forms.PictureBox picCameraRaw;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblCountNG;
        private System.Windows.Forms.DataGridView dgvHistory;
        private System.Windows.Forms.Panel pnlFilterHeader;
        private System.Windows.Forms.Button btnExportCSV;
        private System.Windows.Forms.Button btnClearLog;
        private System.Windows.Forms.Button btnFilter;
        private System.Windows.Forms.ComboBox cboStatusFilter;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.DateTimePicker dtpFilterDate;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.GroupBox grpMnyLights;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Panel pnlLightEStop;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Panel pnlLightStop;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Panel pnlLightRun;
        private System.Windows.Forms.GroupBox grpMnyRobot;
        private System.Windows.Forms.GroupBox grpMnyBelt;
        private System.Windows.Forms.Label lblMnyBeltSpeedVal;
        private System.Windows.Forms.TrackBar trackBar1;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Button btnMnyBeltStop;
        private System.Windows.Forms.Button btnMnyBeltStart;
    }
}

