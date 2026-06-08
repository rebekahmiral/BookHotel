namespace BookHotel
{
    partial class Admin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Admin));
            this.HeaderPanel = new System.Windows.Forms.Panel();
            this.AdminLabel = new System.Windows.Forms.Label();
            this.SidebarPanel = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.RoomsButton = new System.Windows.Forms.Label();
            this.RoomPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.flowLayoutPanel3 = new System.Windows.Forms.FlowLayoutPanel();
            this.AddButton = new System.Windows.Forms.Button();
            this.SogoLogoBox = new System.Windows.Forms.PictureBox();
            this.HeaderPanel.SuspendLayout();
            this.SidebarPanel.SuspendLayout();
            this.RoomPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.SogoLogoBox)).BeginInit();
            this.SuspendLayout();
            // 
            // HeaderPanel
            // 
            this.HeaderPanel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.HeaderPanel.BackColor = System.Drawing.Color.Firebrick;
            this.HeaderPanel.Controls.Add(this.SogoLogoBox);
            this.HeaderPanel.Controls.Add(this.AdminLabel);
            this.HeaderPanel.Location = new System.Drawing.Point(-3, -7);
            this.HeaderPanel.Name = "HeaderPanel";
            this.HeaderPanel.Size = new System.Drawing.Size(1071, 60);
            this.HeaderPanel.TabIndex = 0;
            // 
            // AdminLabel
            // 
            this.AdminLabel.AutoSize = true;
            this.AdminLabel.BackColor = System.Drawing.Color.Transparent;
            this.AdminLabel.Font = new System.Drawing.Font("SeoulNamsan vert", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AdminLabel.ForeColor = System.Drawing.SystemColors.Menu;
            this.AdminLabel.Location = new System.Drawing.Point(113, 27);
            this.AdminLabel.Name = "AdminLabel";
            this.AdminLabel.Size = new System.Drawing.Size(80, 21);
            this.AdminLabel.TabIndex = 2;
            this.AdminLabel.Text = "ADMIN";
            // 
            // SidebarPanel
            // 
            this.SidebarPanel.BackColor = System.Drawing.Color.Maroon;
            this.SidebarPanel.Controls.Add(this.panel1);
            this.SidebarPanel.Controls.Add(this.label2);
            this.SidebarPanel.Controls.Add(this.label1);
            this.SidebarPanel.Controls.Add(this.RoomsButton);
            this.SidebarPanel.Location = new System.Drawing.Point(-10, 44);
            this.SidebarPanel.Name = "SidebarPanel";
            this.SidebarPanel.Size = new System.Drawing.Size(209, 617);
            this.SidebarPanel.TabIndex = 1;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.IndianRed;
            this.panel1.Location = new System.Drawing.Point(195, 22);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(13, 48);
            this.panel1.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Maroon;
            this.label2.Font = new System.Drawing.Font("Tahoma", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label2.Location = new System.Drawing.Point(35, 170);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(129, 33);
            this.label2.TabIndex = 3;
            this.label2.Text = "Reviews";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Maroon;
            this.label1.Font = new System.Drawing.Font("Tahoma", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label1.Location = new System.Drawing.Point(35, 101);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(117, 33);
            this.label1.TabIndex = 2;
            this.label1.Text = "Booked";
            // 
            // RoomsButton
            // 
            this.RoomsButton.AutoSize = true;
            this.RoomsButton.BackColor = System.Drawing.Color.Maroon;
            this.RoomsButton.Font = new System.Drawing.Font("Tahoma", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RoomsButton.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.RoomsButton.Location = new System.Drawing.Point(35, 30);
            this.RoomsButton.Name = "RoomsButton";
            this.RoomsButton.Size = new System.Drawing.Size(109, 33);
            this.RoomsButton.TabIndex = 0;
            this.RoomsButton.Text = "Rooms";
            // 
            // RoomPanel
            // 
            this.RoomPanel.Controls.Add(this.flowLayoutPanel3);
            this.RoomPanel.Controls.Add(this.AddButton);
            this.RoomPanel.Location = new System.Drawing.Point(205, 66);
            this.RoomPanel.Name = "RoomPanel";
            this.RoomPanel.Size = new System.Drawing.Size(848, 583);
            this.RoomPanel.TabIndex = 2;
            // 
            // flowLayoutPanel3
            // 
            this.flowLayoutPanel3.Location = new System.Drawing.Point(3, 3);
            this.flowLayoutPanel3.Name = "flowLayoutPanel3";
            this.flowLayoutPanel3.Size = new System.Drawing.Size(8, 8);
            this.flowLayoutPanel3.TabIndex = 0;
            // 
            // AddButton
            // 
            this.AddButton.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.AddButton.Location = new System.Drawing.Point(17, 3);
            this.AddButton.Name = "AddButton";
            this.AddButton.Size = new System.Drawing.Size(162, 116);
            this.AddButton.TabIndex = 1;
            this.AddButton.Text = "+";
            this.AddButton.UseVisualStyleBackColor = false;
            this.AddButton.Click += new System.EventHandler(this.AddButton_Click);
            // 
            // SogoLogoBox
            // 
            this.SogoLogoBox.Image = global::BookHotel.Properties.Resources.sogo_letter;
            this.SogoLogoBox.Location = new System.Drawing.Point(34, 19);
            this.SogoLogoBox.Name = "SogoLogoBox";
            this.SogoLogoBox.Size = new System.Drawing.Size(77, 28);
            this.SogoLogoBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.SogoLogoBox.TabIndex = 3;
            this.SogoLogoBox.TabStop = false;
            this.SogoLogoBox.Resize += new System.EventHandler(this.panel1_Resize);
            // 
            // Admin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ClientSize = new System.Drawing.Size(1065, 661);
            this.Controls.Add(this.RoomPanel);
            this.Controls.Add(this.HeaderPanel);
            this.Controls.Add(this.SidebarPanel);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Admin";
            this.Text = "Sogo Hotel Admin";
            this.Load += new System.EventHandler(this.Admin_Load);
            this.HeaderPanel.ResumeLayout(false);
            this.HeaderPanel.PerformLayout();
            this.SidebarPanel.ResumeLayout(false);
            this.SidebarPanel.PerformLayout();
            this.RoomPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.SogoLogoBox)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel HeaderPanel;
        private System.Windows.Forms.Label AdminLabel;
        private System.Windows.Forms.PictureBox SogoLogoBox;
        private System.Windows.Forms.Panel SidebarPanel;
        private System.Windows.Forms.Label RoomsButton;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.FlowLayoutPanel RoomPanel;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel3;
        private System.Windows.Forms.Button AddButton;
    }
}