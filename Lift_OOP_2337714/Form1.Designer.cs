namespace Lift_OOP_2337714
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            btnLift = new Button();
            btnUp = new Button();
            btnDown = new Button();
            btnExit = new Button();
            liftTimer = new System.Windows.Forms.Timer(components);
            leftDoor = new Button();
            rightDoor = new Button();
            btnOpen = new Button();
            btnClose = new Button();
            doorTimer = new System.Windows.Forms.Timer(components);
            dataGridViewLogs = new DataGridView();
            liftTimerDown = new System.Windows.Forms.Timer(components);
            topleftdoor = new Button();
            toprightdoor = new Button();
            Close_Up = new Button();
            Open_Up = new Button();
            doorTimerUp = new System.Windows.Forms.Timer(components);
            top_lift_call = new Button();
            bottom_lift_call = new Button();
            button3 = new Button();
            label1 = new Label();
            button4 = new Button();
            button5 = new Button();
            label2 = new Label();
            lblStatus = new Label();
            button1 = new Button();
            button2 = new Button();
            button6 = new Button();
            button7 = new Button();
            btnDelete = new Button();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridViewLogs).BeginInit();
            SuspendLayout();
            // 
            // btnLift
            // 
            btnLift.BackgroundImage = (Image)resources.GetObject("btnLift.BackgroundImage");
            btnLift.BackgroundImageLayout = ImageLayout.Stretch;
            btnLift.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLift.Location = new Point(117, 371);
            btnLift.Name = "btnLift";
            btnLift.Size = new Size(223, 220);
            btnLift.TabIndex = 0;
            btnLift.UseVisualStyleBackColor = true;
            // 
            // btnUp
            // 
            btnUp.BackgroundImage = Properties.Resources.firstfloorbutton;
            btnUp.BackgroundImageLayout = ImageLayout.Stretch;
            btnUp.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUp.Location = new Point(638, 232);
            btnUp.Name = "btnUp";
            btnUp.Size = new Size(69, 62);
            btnUp.TabIndex = 1;
            btnUp.UseVisualStyleBackColor = true;
            btnUp.Click += btnUp_Click;
            // 
            // btnDown
            // 
            btnDown.BackgroundImage = Properties.Resources.Groundfloorbutton;
            btnDown.BackgroundImageLayout = ImageLayout.Stretch;
            btnDown.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDown.Location = new Point(722, 232);
            btnDown.Name = "btnDown";
            btnDown.Size = new Size(69, 62);
            btnDown.TabIndex = 2;
            btnDown.UseVisualStyleBackColor = true;
            btnDown.Click += btnDown_Click;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.Gray;
            btnExit.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExit.Location = new Point(601, 491);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(100, 46);
            btnExit.TabIndex = 3;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // liftTimer
            // 
            liftTimer.Tick += liftTimer_Tick;
            // 
            // leftDoor
            // 
            leftDoor.BackgroundImage = (Image)resources.GetObject("leftDoor.BackgroundImage");
            leftDoor.BackgroundImageLayout = ImageLayout.Stretch;
            leftDoor.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            leftDoor.Location = new Point(117, 371);
            leftDoor.Name = "leftDoor";
            leftDoor.Size = new Size(112, 218);
            leftDoor.TabIndex = 4;
            leftDoor.UseVisualStyleBackColor = true;
            // 
            // rightDoor
            // 
            rightDoor.BackgroundImage = (Image)resources.GetObject("rightDoor.BackgroundImage");
            rightDoor.BackgroundImageLayout = ImageLayout.Stretch;
            rightDoor.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rightDoor.Location = new Point(229, 371);
            rightDoor.Name = "rightDoor";
            rightDoor.Size = new Size(112, 220);
            rightDoor.TabIndex = 5;
            rightDoor.UseVisualStyleBackColor = true;
            // 
            // btnOpen
            // 
            btnOpen.BackgroundImage = Properties.Resources.opendoorbutton;
            btnOpen.BackgroundImageLayout = ImageLayout.Stretch;
            btnOpen.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnOpen.Location = new Point(638, 313);
            btnOpen.Name = "btnOpen";
            btnOpen.Size = new Size(69, 58);
            btnOpen.TabIndex = 6;
            btnOpen.UseVisualStyleBackColor = true;
            btnOpen.Click += btnOpen_Click;
            // 
            // btnClose
            // 
            btnClose.BackgroundImage = Properties.Resources.closedoorsbutton;
            btnClose.BackgroundImageLayout = ImageLayout.Stretch;
            btnClose.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClose.Location = new Point(722, 313);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(69, 58);
            btnClose.TabIndex = 7;
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // doorTimer
            // 
            doorTimer.Tick += doorTimer_Tick;
            // 
            // dataGridViewLogs
            // 
            dataGridViewLogs.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewLogs.GridColor = SystemColors.HighlightText;
            dataGridViewLogs.Location = new Point(866, 90);
            dataGridViewLogs.Name = "dataGridViewLogs";
            dataGridViewLogs.RowHeadersWidth = 51;
            dataGridViewLogs.Size = new Size(355, 501);
            dataGridViewLogs.TabIndex = 8;
            // 
            // liftTimerDown
            // 
            liftTimerDown.Tick += liftTimerDown_Tick;
            // 
            // topleftdoor
            // 
            topleftdoor.BackgroundImage = Properties.Resources.lift_door_left;
            topleftdoor.BackgroundImageLayout = ImageLayout.Stretch;
            topleftdoor.Location = new Point(117, -1);
            topleftdoor.Name = "topleftdoor";
            topleftdoor.Size = new Size(112, 222);
            topleftdoor.TabIndex = 9;
            topleftdoor.UseVisualStyleBackColor = true;
            topleftdoor.Click += topleftdoor_Click;
            // 
            // toprightdoor
            // 
            toprightdoor.BackgroundImage = Properties.Resources.lift_door_right;
            toprightdoor.BackgroundImageLayout = ImageLayout.Stretch;
            toprightdoor.Location = new Point(229, -1);
            toprightdoor.Name = "toprightdoor";
            toprightdoor.Size = new Size(110, 222);
            toprightdoor.TabIndex = 10;
            toprightdoor.UseVisualStyleBackColor = true;
            // 
            // Close_Up
            // 
            Close_Up.BackgroundImage = Properties.Resources.closedoorsbutton;
            Close_Up.BackgroundImageLayout = ImageLayout.Stretch;
            Close_Up.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Close_Up.Location = new Point(504, 518);
            Close_Up.Name = "Close_Up";
            Close_Up.Size = new Size(69, 58);
            Close_Up.TabIndex = 12;
            Close_Up.UseVisualStyleBackColor = true;
            Close_Up.Click += Close_Up_Click;
            // 
            // Open_Up
            // 
            Open_Up.BackgroundImage = Properties.Resources.opendoorbutton;
            Open_Up.BackgroundImageLayout = ImageLayout.Stretch;
            Open_Up.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Open_Up.Location = new Point(429, 518);
            Open_Up.Name = "Open_Up";
            Open_Up.Size = new Size(69, 58);
            Open_Up.TabIndex = 11;
            Open_Up.UseVisualStyleBackColor = true;
            Open_Up.Click += Open_Up_Click;
            // 
            // doorTimerUp
            // 
            doorTimerUp.Tick += doorTimerUp_Tick;
            // 
            // top_lift_call
            // 
            top_lift_call.BackgroundImage = Properties.Resources.icon;
            top_lift_call.BackgroundImageLayout = ImageLayout.Stretch;
            top_lift_call.Location = new Point(345, 100);
            top_lift_call.Name = "top_lift_call";
            top_lift_call.Size = new Size(34, 44);
            top_lift_call.TabIndex = 13;
            top_lift_call.Text = "\r\n";
            top_lift_call.UseVisualStyleBackColor = true;
            top_lift_call.Click += top_lift_call_Click;
            // 
            // bottom_lift_call
            // 
            bottom_lift_call.BackgroundImage = Properties.Resources.icon;
            bottom_lift_call.BackgroundImageLayout = ImageLayout.Stretch;
            bottom_lift_call.Location = new Point(350, 518);
            bottom_lift_call.Name = "bottom_lift_call";
            bottom_lift_call.Size = new Size(34, 42);
            bottom_lift_call.TabIndex = 14;
            bottom_lift_call.UseVisualStyleBackColor = true;
            bottom_lift_call.Click += bottom_lift_call_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.Black;
            button3.Location = new Point(597, 159);
            button3.Name = "button3";
            button3.Size = new Size(239, 262);
            button3.TabIndex = 17;
            button3.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.ButtonHighlight;
            label1.Font = new Font("MS UI Gothic", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(618, 125);
            label1.Name = "label1";
            label1.Size = new Size(198, 18);
            label1.TabIndex = 18;
            label1.Text = "Welcome to Lift Demo ";
            label1.Click += label1_Click;
            // 
            // button4
            // 
            button4.BackgroundImage = Properties.Resources.outside_lift;
            button4.BackgroundImageLayout = ImageLayout.Stretch;
            button4.Location = new Point(-122, 302);
            button4.Name = "button4";
            button4.Size = new Size(713, 389);
            button4.TabIndex = 19;
            button4.Text = "button4";
            button4.UseVisualStyleBackColor = true;
            // 
            // button5
            // 
            button5.BackgroundImage = Properties.Resources.outside_lift;
            button5.BackgroundImageLayout = ImageLayout.Stretch;
            button5.ForeColor = SystemColors.ButtonHighlight;
            button5.Location = new Point(-121, -207);
            button5.Name = "button5";
            button5.Size = new Size(712, 491);
            button5.TabIndex = 20;
            button5.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(810, 80);
            label2.Name = "label2";
            label2.Size = new Size(0, 20);
            label2.TabIndex = 21;
            label2.Click += label2_Click;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.BackColor = Color.Black;
            lblStatus.Font = new Font("Yu Gothic", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStatus.ForeColor = Color.White;
            lblStatus.Location = new Point(613, 189);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(63, 22);
            lblStatus.TabIndex = 28;
            lblStatus.Text = "Status";
            // 
            // button1
            // 
            button1.BackgroundImage = Properties.Resources.side_right;
            button1.BackgroundImageLayout = ImageLayout.Stretch;
            button1.Location = new Point(336, -1);
            button1.Name = "button1";
            button1.Size = new Size(110, 231);
            button1.TabIndex = 22;
            button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.BackgroundImage = Properties.Resources.side_left;
            button2.Location = new Point(-3, -1);
            button2.Name = "button2";
            button2.Size = new Size(120, 231);
            button2.TabIndex = 23;
            button2.UseVisualStyleBackColor = true;
            // 
            // button6
            // 
            button6.BackgroundImage = Properties.Resources.side_left;
            button6.Location = new Point(-3, 361);
            button6.Name = "button6";
            button6.Size = new Size(120, 235);
            button6.TabIndex = 25;
            button6.UseVisualStyleBackColor = true;
            // 
            // button7
            // 
            button7.BackgroundImage = Properties.Resources.side_right;
            button7.BackgroundImageLayout = ImageLayout.Stretch;
            button7.Location = new Point(337, 362);
            button7.Name = "button7";
            button7.Size = new Size(110, 235);
            button7.TabIndex = 24;
            button7.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Red;
            btnDelete.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDelete.ForeColor = SystemColors.ButtonHighlight;
            btnDelete.Location = new Point(722, 491);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(114, 46);
            btnDelete.TabIndex = 29;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(929, 47);
            label3.Name = "label3";
            label3.Size = new Size(219, 31);
            label3.TabIndex = 30;
            label3.Text = "LIFT LOGS DISPLAY";
            label3.TextAlign = ContentAlignment.TopCenter;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.AppWorkspace;
            ClientSize = new Size(1233, 591);
            Controls.Add(label3);
            Controls.Add(btnDelete);
            Controls.Add(lblStatus);
            Controls.Add(bottom_lift_call);
            Controls.Add(button6);
            Controls.Add(button7);
            Controls.Add(button2);
            Controls.Add(top_lift_call);
            Controls.Add(button1);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(toprightdoor);
            Controls.Add(topleftdoor);
            Controls.Add(dataGridViewLogs);
            Controls.Add(btnClose);
            Controls.Add(btnOpen);
            Controls.Add(rightDoor);
            Controls.Add(leftDoor);
            Controls.Add(btnExit);
            Controls.Add(btnDown);
            Controls.Add(btnUp);
            Controls.Add(btnLift);
            Controls.Add(button3);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(Close_Up);
            Controls.Add(Open_Up);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewLogs).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnLift;
		private Button btnUp;
		private Button btnDown;
		private Button btnExit;
		private System.Windows.Forms.Timer liftTimer;
		private Button leftDoor;
		private Button rightDoor;
		private Button btnOpen;
		private Button btnClose;
		private System.Windows.Forms.Timer doorTimer;
		private DataGridView dataGridViewLogs;
		private System.Windows.Forms.Timer liftTimerDown;
        private Button topleftdoor;
        private Button toprightdoor;
        private Button Close_Up;
        private Button Open_Up;
        private System.Windows.Forms.Timer doorTimerUp;
        private Button top_lift_call;
        private Button bottom_lift_call;
        private Button button3;
        private Label label1;
        private Button button4;
        private Button button5;
        private Label label2;
        private Label lblStatus;
        private Button button1;
        private Button button2;
        private Button button6;
        private Button button7;
        private Button btnDelete;
        private Label label3;
    }
}
