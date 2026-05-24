namespace Laba
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private System.Windows.Forms.Panel panelCanvas;
        private System.Windows.Forms.Panel panelControls;
        private System.Windows.Forms.Button btnRun;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnGenerate;
        private System.Windows.Forms.NumericUpDown numN;
        private System.Windows.Forms.Label lblN;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.CheckBox chkShowPoints;
        private System.Windows.Forms.Button btnZoomIn;
        private System.Windows.Forms.Button btnZoomOut;
        private System.Windows.Forms.Button btnFit;
        private System.Windows.Forms.Button btnWorst;
        private System.Windows.Forms.Button btnBenchmark;

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panelCanvas = new System.Windows.Forms.Panel();
            this.panelControls = new System.Windows.Forms.Panel();
            this.btnRun = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnGenerate = new System.Windows.Forms.Button();
            this.numN = new System.Windows.Forms.NumericUpDown();
            this.lblN = new System.Windows.Forms.Label();
            this.lblInfo = new System.Windows.Forms.Label();
            this.lblHint = new System.Windows.Forms.Label();
            this.chkShowPoints = new System.Windows.Forms.CheckBox();
            this.btnZoomIn = new System.Windows.Forms.Button();
            this.btnZoomOut = new System.Windows.Forms.Button();
            this.btnFit = new System.Windows.Forms.Button();
            this.btnWorst = new System.Windows.Forms.Button();
            this.btnBenchmark = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numN)).BeginInit();
            this.panelControls.SuspendLayout();
            this.SuspendLayout();

            // panelCanvas
            this.panelCanvas.BackColor = System.Drawing.Color.White;
            this.panelCanvas.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelCanvas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCanvas.Location = new System.Drawing.Point(220, 0);
            this.panelCanvas.Name = "panelCanvas";
            this.panelCanvas.Size = new System.Drawing.Size(780, 720);
            this.panelCanvas.TabIndex = 0;
            this.panelCanvas.Paint += new System.Windows.Forms.PaintEventHandler(this.panelCanvas_Paint);
            this.panelCanvas.MouseClick += new System.Windows.Forms.MouseEventHandler(this.panelCanvas_MouseClick);

            // panelControls
            this.panelControls.Controls.Add(this.lblHint);
            this.panelControls.Controls.Add(this.btnZoomIn);
            this.panelControls.Controls.Add(this.btnZoomOut);
            this.panelControls.Controls.Add(this.btnFit);
            this.panelControls.Controls.Add(this.btnWorst);
            this.panelControls.Controls.Add(this.btnBenchmark);
            this.panelControls.Controls.Add(this.chkShowPoints);
            this.panelControls.Controls.Add(this.lblInfo);
            this.panelControls.Controls.Add(this.btnRun);
            this.panelControls.Controls.Add(this.btnClear);
            this.panelControls.Controls.Add(this.btnGenerate);
            this.panelControls.Controls.Add(this.numN);
            this.panelControls.Controls.Add(this.lblN);
            this.panelControls.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelControls.Location = new System.Drawing.Point(0, 0);
            this.panelControls.Name = "panelControls";
            this.panelControls.Size = new System.Drawing.Size(220, 720);
            this.panelControls.BackColor = System.Drawing.Color.FromArgb(240, 240, 245);
            this.panelControls.TabIndex = 1;

            // lblN
            this.lblN.AutoSize = true;
            this.lblN.Location = new System.Drawing.Point(15, 20);
            this.lblN.Name = "lblN";
            this.lblN.Size = new System.Drawing.Size(150, 13);
            this.lblN.Text = "Кількість точок (N):";

            // numN
            this.numN.Location = new System.Drawing.Point(15, 40);
            this.numN.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.numN.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numN.Value = new decimal(new int[] { 100, 0, 0, 0 });
            this.numN.Size = new System.Drawing.Size(180, 22);
            this.numN.Name = "numN";

            // btnGenerate
            this.btnGenerate.Location = new System.Drawing.Point(15, 75);
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Size = new System.Drawing.Size(180, 35);
            this.btnGenerate.Text = "Згенерувати точки";
            this.btnGenerate.UseVisualStyleBackColor = true;
            this.btnGenerate.Click += new System.EventHandler(this.btnGenerate_Click);

            // btnWorst
            this.btnWorst.Location = new System.Drawing.Point(15, 112);
            this.btnWorst.Name = "btnWorst";
            this.btnWorst.Size = new System.Drawing.Size(180, 26);
            this.btnWorst.Text = "Найгірший ввід (на колі)";
            this.btnWorst.UseVisualStyleBackColor = true;
            this.btnWorst.Click += new System.EventHandler(this.btnWorst_Click);

            // btnBenchmark
            this.btnBenchmark.Location = new System.Drawing.Point(15, 145);
            this.btnBenchmark.Name = "btnBenchmark";
            this.btnBenchmark.Size = new System.Drawing.Size(180, 26);
            this.btnBenchmark.Text = "Експеримент: складність";
            this.btnBenchmark.BackColor = System.Drawing.Color.LightYellow;
            this.btnBenchmark.UseVisualStyleBackColor = false;
            this.btnBenchmark.Click += new System.EventHandler(this.btnBenchmark_Click);

            // btnRun
            this.btnRun.Location = new System.Drawing.Point(15, 180);
            this.btnRun.Name = "btnRun";
            this.btnRun.Size = new System.Drawing.Size(180, 40);
            this.btnRun.Text = "Знайти найменше коло";
            this.btnRun.BackColor = System.Drawing.Color.LightSteelBlue;
            this.btnRun.UseVisualStyleBackColor = false;
            this.btnRun.Click += new System.EventHandler(this.btnRun_Click);

            // btnClear
            this.btnClear.Location = new System.Drawing.Point(15, 225);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(180, 26);
            this.btnClear.Text = "Очистити";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);

            // chkShowPoints
            this.chkShowPoints.AutoSize = true;
            this.chkShowPoints.Checked = true;
            this.chkShowPoints.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkShowPoints.Location = new System.Drawing.Point(15, 257);
            this.chkShowPoints.Name = "chkShowPoints";
            this.chkShowPoints.Size = new System.Drawing.Size(110, 17);
            this.chkShowPoints.Text = "Показувати точки";
            this.chkShowPoints.UseVisualStyleBackColor = true;
            this.chkShowPoints.CheckedChanged += new System.EventHandler(this.chkShowPoints_CheckedChanged);

            // btnZoomIn
            this.btnZoomIn.Location = new System.Drawing.Point(15, 282);
            this.btnZoomIn.Name = "btnZoomIn";
            this.btnZoomIn.Size = new System.Drawing.Size(55, 28);
            this.btnZoomIn.Text = "+";
            this.btnZoomIn.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnZoomIn.UseVisualStyleBackColor = true;
            this.btnZoomIn.Click += new System.EventHandler(this.btnZoomIn_Click);

            // btnZoomOut
            this.btnZoomOut.Location = new System.Drawing.Point(75, 282);
            this.btnZoomOut.Name = "btnZoomOut";
            this.btnZoomOut.Size = new System.Drawing.Size(55, 28);
            this.btnZoomOut.Text = "−";
            this.btnZoomOut.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnZoomOut.UseVisualStyleBackColor = true;
            this.btnZoomOut.Click += new System.EventHandler(this.btnZoomOut_Click);

            // btnFit
            this.btnFit.Location = new System.Drawing.Point(135, 282);
            this.btnFit.Name = "btnFit";
            this.btnFit.Size = new System.Drawing.Size(60, 28);
            this.btnFit.Text = "Вмістити";
            this.btnFit.UseVisualStyleBackColor = true;
            this.btnFit.Click += new System.EventHandler(this.btnFit_Click);

            // lblInfo
            this.lblInfo.Location = new System.Drawing.Point(12, 320);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(200, 320);
            this.lblInfo.Text = "Точок: 0";
            this.lblInfo.Font = new System.Drawing.Font("Segoe UI", 9F);

            // lblHint
            this.lblHint.Location = new System.Drawing.Point(12, 610);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(200, 80);
            this.lblHint.Text = "Лівий клік — додати точку. Колесо миші — масштаб. Права кнопка + рух — панорамування.";
            this.lblHint.ForeColor = System.Drawing.Color.DimGray;

            // Form1
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 720);
            this.Controls.Add(this.panelCanvas);
            this.Controls.Add(this.panelControls);
            this.Name = "Form1";
            this.Text = "Найменше коло — лаб. робота АО2 (Частухіна Ю.В.)";
            this.MinimumSize = new System.Drawing.Size(700, 450);
            ((System.ComponentModel.ISupportInitialize)(this.numN)).EndInit();
            this.panelControls.ResumeLayout(false);
            this.panelControls.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion
    }
}
