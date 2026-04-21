namespace stopwatch_app
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            lblTime = new Label();
            btnStartStop = new Button();
            btnReset = new Button();
            btnLap = new Button();
            btnSave = new Button();
            lstLaps = new ListBox();
            timer1 = new System.Windows.Forms.Timer(components);
            SuspendLayout();
            // 
            // lblTime
            // 
            lblTime.AutoSize = true;
            lblTime.Font = new Font("Microsoft Sans Serif", 8.25F);
            lblTime.Location = new Point(355, 61);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(73, 20);
            lblTime.TabIndex = 0;
            lblTime.Text = "00:00:00";
            lblTime.Click += lblTime_Click;
            // 
            // btnStartStop
            // 
            btnStartStop.Location = new Point(41, 153);
            btnStartStop.Name = "btnStartStop";
            btnStartStop.Size = new Size(112, 34);
            btnStartStop.TabIndex = 1;
            btnStartStop.Text = "Start";
            btnStartStop.UseVisualStyleBackColor = true;
            btnStartStop.Click += btnStartStop_Click;
            // 
            // btnReset
            // 
            btnReset.Location = new Point(239, 153);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(112, 34);
            btnReset.TabIndex = 2;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // btnLap
            // 
            btnLap.Location = new Point(451, 153);
            btnLap.Name = "btnLap";
            btnLap.Size = new Size(112, 34);
            btnLap.TabIndex = 3;
            btnLap.Text = "Lap";
            btnLap.UseVisualStyleBackColor = true;
            btnLap.Click += btnLap_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(656, 153);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(112, 34);
            btnSave.TabIndex = 4;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // lstLaps
            // 
            lstLaps.FormattingEnabled = true;
            lstLaps.Location = new Point(301, 251);
            lstLaps.Name = "lstLaps";
            lstLaps.Size = new Size(180, 129);
            lstLaps.TabIndex = 5;
            // 
            // timer1
            // 
            timer1.Interval = 10;
            timer1.Tick += timer1_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lstLaps);
            Controls.Add(btnSave);
            Controls.Add(btnLap);
            Controls.Add(btnReset);
            Controls.Add(btnStartStop);
            Controls.Add(lblTime);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTime;
        private Button btnStartStop;
        private Button btnReset;
        private Button btnLap;
        private Button btnSave;
        private ListBox lstLaps;
        private System.Windows.Forms.Timer timer1;
    }
}
