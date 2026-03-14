namespace test_plc_dvp_Hslcommunication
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
            this.btnReadBool = new System.Windows.Forms.Button();
            this.lbResBool = new System.Windows.Forms.Label();
            this.btnConnectPlc = new System.Windows.Forms.Button();
            this.lbStatusPlc = new System.Windows.Forms.Label();
            this.btnSetM1 = new System.Windows.Forms.Button();
            this.btnSetM0 = new System.Windows.Forms.Button();
            this.btnModbusASCII = new System.Windows.Forms.Button();
            this.lbStatusModbusASCII = new System.Windows.Forms.Label();
            this.btnReadY0 = new System.Windows.Forms.Button();
            this.lbStatusY0 = new System.Windows.Forms.Label();
            this.btnModbusASCIISetM0 = new System.Windows.Forms.Button();
            this.btnModbusASCIISetM1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnReadBool
            // 
            this.btnReadBool.Location = new System.Drawing.Point(12, 88);
            this.btnReadBool.Name = "btnReadBool";
            this.btnReadBool.Size = new System.Drawing.Size(127, 40);
            this.btnReadBool.TabIndex = 0;
            this.btnReadBool.Text = "Read Bool";
            this.btnReadBool.UseVisualStyleBackColor = true;
            this.btnReadBool.Click += new System.EventHandler(this.btnReadBool_Click);
            // 
            // lbResBool
            // 
            this.lbResBool.AutoSize = true;
            this.lbResBool.Location = new System.Drawing.Point(11, 149);
            this.lbResBool.Name = "lbResBool";
            this.lbResBool.Size = new System.Drawing.Size(16, 13);
            this.lbResBool.TabIndex = 1;
            this.lbResBool.Text = "...";
            // 
            // btnConnectPlc
            // 
            this.btnConnectPlc.Location = new System.Drawing.Point(12, 13);
            this.btnConnectPlc.Name = "btnConnectPlc";
            this.btnConnectPlc.Size = new System.Drawing.Size(147, 35);
            this.btnConnectPlc.TabIndex = 2;
            this.btnConnectPlc.Text = "Connect Plc";
            this.btnConnectPlc.UseVisualStyleBackColor = true;
            this.btnConnectPlc.Click += new System.EventHandler(this.btnConnectPlc_Click);
            // 
            // lbStatusPlc
            // 
            this.lbStatusPlc.AutoSize = true;
            this.lbStatusPlc.Location = new System.Drawing.Point(182, 35);
            this.lbStatusPlc.Name = "lbStatusPlc";
            this.lbStatusPlc.Size = new System.Drawing.Size(16, 13);
            this.lbStatusPlc.TabIndex = 3;
            this.lbStatusPlc.Text = "...";
            // 
            // btnSetM1
            // 
            this.btnSetM1.BackColor = System.Drawing.Color.LimeGreen;
            this.btnSetM1.Location = new System.Drawing.Point(12, 253);
            this.btnSetM1.Name = "btnSetM1";
            this.btnSetM1.Size = new System.Drawing.Size(127, 40);
            this.btnSetM1.TabIndex = 4;
            this.btnSetM1.Text = "Set M1";
            this.btnSetM1.UseVisualStyleBackColor = false;
            this.btnSetM1.Click += new System.EventHandler(this.btnSetM1_Click);
            // 
            // btnSetM0
            // 
            this.btnSetM0.BackColor = System.Drawing.Color.LimeGreen;
            this.btnSetM0.Cursor = System.Windows.Forms.Cursors.Default;
            this.btnSetM0.Location = new System.Drawing.Point(12, 195);
            this.btnSetM0.Name = "btnSetM0";
            this.btnSetM0.Size = new System.Drawing.Size(127, 36);
            this.btnSetM0.TabIndex = 5;
            this.btnSetM0.Text = "Set M0";
            this.btnSetM0.UseVisualStyleBackColor = false;
            this.btnSetM0.Click += new System.EventHandler(this.btnSetM0_Click);
            // 
            // btnModbusASCII
            // 
            this.btnModbusASCII.Location = new System.Drawing.Point(430, 13);
            this.btnModbusASCII.Name = "btnModbusASCII";
            this.btnModbusASCII.Size = new System.Drawing.Size(149, 35);
            this.btnModbusASCII.TabIndex = 6;
            this.btnModbusASCII.Text = "Modbus ASCII";
            this.btnModbusASCII.UseVisualStyleBackColor = true;
            this.btnModbusASCII.Click += new System.EventHandler(this.btnModbusASCII_Click);
            // 
            // lbStatusModbusASCII
            // 
            this.lbStatusModbusASCII.AutoSize = true;
            this.lbStatusModbusASCII.Location = new System.Drawing.Point(631, 35);
            this.lbStatusModbusASCII.Name = "lbStatusModbusASCII";
            this.lbStatusModbusASCII.Size = new System.Drawing.Size(35, 13);
            this.lbStatusModbusASCII.TabIndex = 7;
            this.lbStatusModbusASCII.Text = "label1";
            // 
            // btnReadY0
            // 
            this.btnReadY0.Location = new System.Drawing.Point(430, 88);
            this.btnReadY0.Name = "btnReadY0";
            this.btnReadY0.Size = new System.Drawing.Size(149, 40);
            this.btnReadY0.TabIndex = 8;
            this.btnReadY0.Text = "Read Y0";
            this.btnReadY0.UseVisualStyleBackColor = true;
            this.btnReadY0.Click += new System.EventHandler(this.btnReadY0_Click);
            // 
            // lbStatusY0
            // 
            this.lbStatusY0.AutoSize = true;
            this.lbStatusY0.Location = new System.Drawing.Point(620, 114);
            this.lbStatusY0.Name = "lbStatusY0";
            this.lbStatusY0.Size = new System.Drawing.Size(35, 13);
            this.lbStatusY0.TabIndex = 9;
            this.lbStatusY0.Text = "label1";
            // 
            // btnModbusASCIISetM0
            // 
            this.btnModbusASCIISetM0.BackColor = System.Drawing.Color.LimeGreen;
            this.btnModbusASCIISetM0.Location = new System.Drawing.Point(430, 195);
            this.btnModbusASCIISetM0.Name = "btnModbusASCIISetM0";
            this.btnModbusASCIISetM0.Size = new System.Drawing.Size(149, 36);
            this.btnModbusASCIISetM0.TabIndex = 10;
            this.btnModbusASCIISetM0.Text = "Set M0";
            this.btnModbusASCIISetM0.UseVisualStyleBackColor = false;
            this.btnModbusASCIISetM0.Click += new System.EventHandler(this.btnModbusASCIISetM0_Click);
            // 
            // btnModbusASCIISetM1
            // 
            this.btnModbusASCIISetM1.BackColor = System.Drawing.Color.LimeGreen;
            this.btnModbusASCIISetM1.Location = new System.Drawing.Point(430, 253);
            this.btnModbusASCIISetM1.Name = "btnModbusASCIISetM1";
            this.btnModbusASCIISetM1.Size = new System.Drawing.Size(149, 40);
            this.btnModbusASCIISetM1.TabIndex = 11;
            this.btnModbusASCIISetM1.Text = "Set M1";
            this.btnModbusASCIISetM1.UseVisualStyleBackColor = false;
            this.btnModbusASCIISetM1.Click += new System.EventHandler(this.btnModbusASCIISetM1_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(916, 373);
            this.Controls.Add(this.btnModbusASCIISetM1);
            this.Controls.Add(this.btnModbusASCIISetM0);
            this.Controls.Add(this.lbStatusY0);
            this.Controls.Add(this.btnReadY0);
            this.Controls.Add(this.lbStatusModbusASCII);
            this.Controls.Add(this.btnModbusASCII);
            this.Controls.Add(this.btnSetM0);
            this.Controls.Add(this.btnSetM1);
            this.Controls.Add(this.lbStatusPlc);
            this.Controls.Add(this.btnConnectPlc);
            this.Controls.Add(this.lbResBool);
            this.Controls.Add(this.btnReadBool);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnReadBool;
        private System.Windows.Forms.Label lbResBool;
        private System.Windows.Forms.Button btnConnectPlc;
        private System.Windows.Forms.Label lbStatusPlc;
        private System.Windows.Forms.Button btnSetM1;
        private System.Windows.Forms.Button btnSetM0;
        private System.Windows.Forms.Button btnModbusASCII;
        private System.Windows.Forms.Label lbStatusModbusASCII;
        private System.Windows.Forms.Button btnReadY0;
        private System.Windows.Forms.Label lbStatusY0;
        private System.Windows.Forms.Button btnModbusASCIISetM0;
        private System.Windows.Forms.Button btnModbusASCIISetM1;
    }
}

