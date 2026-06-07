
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
            this.panelControlLeft = new System.Windows.Forms.Panel();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.label1 = new System.Windows.Forms.Label();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.btnEStop = new System.Windows.Forms.Button();
            this.grpMode = new System.Windows.Forms.GroupBox();
            this.radAuto = new System.Windows.Forms.RadioButton();
            this.radManual = new System.Windows.Forms.RadioButton();
            this.grpConnection = new System.Windows.Forms.GroupBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cbbComPort = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.cbbBaudRate = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.cbbCamera = new System.Windows.Forms.ComboBox();
            this.btnConnect = new System.Windows.Forms.Button();
            this.pnlStatusLED = new System.Windows.Forms.Panel();
            this.picCameraRaw = new System.Windows.Forms.PictureBox();
            this.picCameraAI = new System.Windows.Forms.PictureBox();
            this.lblStatusBanner = new System.Windows.Forms.Label();
            this.pnlTotalOK = new System.Windows.Forms.Panel();
            this.pnlTotalNG = new System.Windows.Forms.Panel();
            this.pnlTotal = new System.Windows.Forms.Panel();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.lblCountOK = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.lblCountNG = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.panelControlLeft.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.grpMode.SuspendLayout();
            this.grpConnection.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picCameraRaw)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picCameraAI)).BeginInit();
            this.pnlTotalOK.SuspendLayout();
            this.pnlTotalNG.SuspendLayout();
            this.pnlTotal.SuspendLayout();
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
            // tabPage2
            // 
            this.tabPage2.Location = new System.Drawing.Point(4, 59);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1506, 881);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "MANUAL";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // tabPage3
            // 
            this.tabPage3.Location = new System.Drawing.Point(4, 34);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(964, 586);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "DATA";
            this.tabPage3.UseVisualStyleBackColor = true;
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
            // grpConnection
            // 
            this.grpConnection.Controls.Add(this.pnlStatusLED);
            this.grpConnection.Controls.Add(this.btnConnect);
            this.grpConnection.Controls.Add(this.cbbCamera);
            this.grpConnection.Controls.Add(this.label4);
            this.grpConnection.Controls.Add(this.cbbBaudRate);
            this.grpConnection.Controls.Add(this.label3);
            this.grpConnection.Controls.Add(this.cbbComPort);
            this.grpConnection.Controls.Add(this.label2);
            this.grpConnection.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpConnection.Location = new System.Drawing.Point(34, 612);
            this.grpConnection.Name = "grpConnection";
            this.grpConnection.Size = new System.Drawing.Size(309, 317);
            this.grpConnection.TabIndex = 5;
            this.grpConnection.TabStop = false;
            this.grpConnection.Text = "CONNECTION";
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
            // cbbComPort
            // 
            this.cbbComPort.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbComPort.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbbComPort.FormattingEnabled = true;
            this.cbbComPort.Items.AddRange(new object[] {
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
            this.cbbComPort.Location = new System.Drawing.Point(166, 56);
            this.cbbComPort.Name = "cbbComPort";
            this.cbbComPort.Size = new System.Drawing.Size(121, 46);
            this.cbbComPort.TabIndex = 1;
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
            // cbbBaudRate
            // 
            this.cbbBaudRate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbBaudRate.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbbBaudRate.FormattingEnabled = true;
            this.cbbBaudRate.Items.AddRange(new object[] {
            "9600",
            "19200",
            "38400",
            "57600",
            "115200"});
            this.cbbBaudRate.Location = new System.Drawing.Point(166, 121);
            this.cbbBaudRate.Name = "cbbBaudRate";
            this.cbbBaudRate.Size = new System.Drawing.Size(121, 46);
            this.cbbBaudRate.TabIndex = 3;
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
            // cbbCamera
            // 
            this.cbbCamera.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbCamera.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbbCamera.FormattingEnabled = true;
            this.cbbCamera.Location = new System.Drawing.Point(166, 189);
            this.cbbCamera.Name = "cbbCamera";
            this.cbbCamera.Size = new System.Drawing.Size(121, 46);
            this.cbbCamera.TabIndex = 5;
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
            // 
            // pnlStatusLED
            // 
            this.pnlStatusLED.BackColor = System.Drawing.Color.Red;
            this.pnlStatusLED.Location = new System.Drawing.Point(32, 268);
            this.pnlStatusLED.Name = "pnlStatusLED";
            this.pnlStatusLED.Size = new System.Drawing.Size(20, 20);
            this.pnlStatusLED.TabIndex = 7;
            // 
            // picCameraRaw
            // 
            this.picCameraRaw.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picCameraRaw.Location = new System.Drawing.Point(20, 30);
            this.picCameraRaw.Name = "picCameraRaw";
            this.picCameraRaw.Size = new System.Drawing.Size(710, 480);
            this.picCameraRaw.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picCameraRaw.TabIndex = 0;
            this.picCameraRaw.TabStop = false;
            // 
            // picCameraAI
            // 
            this.picCameraAI.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picCameraAI.Location = new System.Drawing.Point(776, 30);
            this.picCameraAI.Name = "picCameraAI";
            this.picCameraAI.Size = new System.Drawing.Size(710, 480);
            this.picCameraAI.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picCameraAI.TabIndex = 1;
            this.picCameraAI.TabStop = false;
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
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(23, 10);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(200, 40);
            this.label5.TabIndex = 3;
            this.label5.Text = "TOTAL OK";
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
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.grpMode.ResumeLayout(false);
            this.grpMode.PerformLayout();
            this.grpConnection.ResumeLayout(false);
            this.grpConnection.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picCameraRaw)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picCameraAI)).EndInit();
            this.pnlTotalOK.ResumeLayout(false);
            this.pnlTotalNG.ResumeLayout(false);
            this.pnlTotalNG.PerformLayout();
            this.pnlTotal.ResumeLayout(false);
            this.pnlTotal.PerformLayout();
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
        private System.Windows.Forms.ComboBox cbbCamera;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cbbBaudRate;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cbbComPort;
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
    }
}

