namespace OperaLauncher
{
    partial class FormSettings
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
      this.buttonOk = new System.Windows.Forms.Button();
      this.buttonCancel = new System.Windows.Forms.Button();
      this.imageFileName_Button = new System.Windows.Forms.Button();
      this.imageFileName_Editbox = new System.Windows.Forms.TextBox();
      this.label4 = new System.Windows.Forms.Label();
      this.test_btn = new System.Windows.Forms.Button();
      this.fullscreen_chk = new System.Windows.Forms.CheckBox();
      this.touchinterface_chk = new System.Windows.Forms.CheckBox();
      this.customargs_txt = new System.Windows.Forms.TextBox();
      this.label1 = new System.Windows.Forms.Label();
      this.widthZoom_txt = new System.Windows.Forms.TextBox();
      this.widthZoom_chk = new System.Windows.Forms.CheckBox();
      this.ApplyOpera_btn = new System.Windows.Forms.Button();
      this.downloadLink = new System.Windows.Forms.LinkLabel();
      this.minFontSize_nud = new System.Windows.Forms.NumericUpDown();
      this.groupBox1 = new System.Windows.Forms.GroupBox();
      this.setToDesktopUA_btn = new System.Windows.Forms.Button();
      this.customUA_txt = new System.Windows.Forms.TextBox();
      this.useCustomUA_chk = new System.Windows.Forms.CheckBox();
      this.label2 = new System.Windows.Forms.Label();
      this.useMinFontsize_chk = new System.Windows.Forms.CheckBox();
      this.label3 = new System.Windows.Forms.Label();
      this.openHelp_btn = new System.Windows.Forms.Button();
      this.useButtonForwarding = new System.Windows.Forms.CheckBox();
      ((System.ComponentModel.ISupportInitialize)(this.minFontSize_nud)).BeginInit();
      this.groupBox1.SuspendLayout();
      this.SuspendLayout();
      // 
      // buttonOk
      // 
      this.buttonOk.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
      this.buttonOk.DialogResult = System.Windows.Forms.DialogResult.OK;
      this.buttonOk.Location = new System.Drawing.Point(362, 436);
      this.buttonOk.Name = "buttonOk";
      this.buttonOk.Size = new System.Drawing.Size(75, 23);
      this.buttonOk.TabIndex = 2;
      this.buttonOk.Text = "Save";
      this.buttonOk.UseVisualStyleBackColor = true;
      this.buttonOk.Click += new System.EventHandler(this.buttonOk_Click);
      // 
      // buttonCancel
      // 
      this.buttonCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
      this.buttonCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
      this.buttonCancel.Location = new System.Drawing.Point(443, 436);
      this.buttonCancel.Name = "buttonCancel";
      this.buttonCancel.Size = new System.Drawing.Size(75, 23);
      this.buttonCancel.TabIndex = 2;
      this.buttonCancel.Text = "Cancel";
      this.buttonCancel.UseVisualStyleBackColor = true;
      // 
      // imageFileName_Button
      // 
      this.imageFileName_Button.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
      this.imageFileName_Button.Location = new System.Drawing.Point(493, 24);
      this.imageFileName_Button.Name = "imageFileName_Button";
      this.imageFileName_Button.Size = new System.Drawing.Size(27, 23);
      this.imageFileName_Button.TabIndex = 19;
      this.imageFileName_Button.Text = "...";
      this.imageFileName_Button.UseVisualStyleBackColor = true;
      this.imageFileName_Button.Click += new System.EventHandler(this.imageFileName_Button_Click);
      // 
      // imageFileName_Editbox
      // 
      this.imageFileName_Editbox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
      this.imageFileName_Editbox.Location = new System.Drawing.Point(15, 26);
      this.imageFileName_Editbox.Name = "imageFileName_Editbox";
      this.imageFileName_Editbox.Size = new System.Drawing.Size(472, 20);
      this.imageFileName_Editbox.TabIndex = 20;
      // 
      // label4
      // 
      this.label4.AutoSize = true;
      this.label4.Location = new System.Drawing.Point(12, 9);
      this.label4.Name = "label4";
      this.label4.Size = new System.Drawing.Size(179, 13);
      this.label4.TabIndex = 21;
      this.label4.Text = "Select the Opera Mobile executable:";
      // 
      // test_btn
      // 
      this.test_btn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
      this.test_btn.Location = new System.Drawing.Point(15, 436);
      this.test_btn.Name = "test_btn";
      this.test_btn.Size = new System.Drawing.Size(52, 23);
      this.test_btn.TabIndex = 22;
      this.test_btn.Text = "Test";
      this.test_btn.UseVisualStyleBackColor = true;
      this.test_btn.Click += new System.EventHandler(this.test_btn_Click);
      // 
      // fullscreen_chk
      // 
      this.fullscreen_chk.AutoSize = true;
      this.fullscreen_chk.Location = new System.Drawing.Point(15, 53);
      this.fullscreen_chk.Name = "fullscreen_chk";
      this.fullscreen_chk.Size = new System.Drawing.Size(293, 17);
      this.fullscreen_chk.TabIndex = 23;
      this.fullscreen_chk.Text = "Do not start in fullscreen (clears the -fullscreen argument)";
      this.fullscreen_chk.UseVisualStyleBackColor = true;
      // 
      // touchinterface_chk
      // 
      this.touchinterface_chk.AutoSize = true;
      this.touchinterface_chk.Location = new System.Drawing.Point(15, 73);
      this.touchinterface_chk.Name = "touchinterface_chk";
      this.touchinterface_chk.Size = new System.Drawing.Size(231, 17);
      this.touchinterface_chk.TabIndex = 24;
      this.touchinterface_chk.Text = "Use the touch interface (not recommended)";
      this.touchinterface_chk.UseVisualStyleBackColor = true;
      // 
      // customargs_txt
      // 
      this.customargs_txt.Location = new System.Drawing.Point(15, 116);
      this.customargs_txt.Name = "customargs_txt";
      this.customargs_txt.Size = new System.Drawing.Size(250, 20);
      this.customargs_txt.TabIndex = 25;
      // 
      // label1
      // 
      this.label1.AutoSize = true;
      this.label1.Location = new System.Drawing.Point(12, 99);
      this.label1.Name = "label1";
      this.label1.Size = new System.Drawing.Size(97, 13);
      this.label1.TabIndex = 26;
      this.label1.Text = "Custom arguments:";
      // 
      // widthZoom_txt
      // 
      this.widthZoom_txt.Enabled = false;
      this.widthZoom_txt.Location = new System.Drawing.Point(9, 44);
      this.widthZoom_txt.Name = "widthZoom_txt";
      this.widthZoom_txt.Size = new System.Drawing.Size(59, 20);
      this.widthZoom_txt.TabIndex = 28;
      // 
      // widthZoom_chk
      // 
      this.widthZoom_chk.AutoSize = true;
      this.widthZoom_chk.Location = new System.Drawing.Point(9, 24);
      this.widthZoom_chk.Name = "widthZoom_chk";
      this.widthZoom_chk.Size = new System.Drawing.Size(279, 17);
      this.widthZoom_chk.TabIndex = 29;
      this.widthZoom_chk.Text = "Zoom to fit and use minimum width of: (recommended)";
      this.widthZoom_chk.UseVisualStyleBackColor = true;
      this.widthZoom_chk.CheckedChanged += new System.EventHandler(this.widthZoom_chk_CheckedChanged);
      // 
      // ApplyOpera_btn
      // 
      this.ApplyOpera_btn.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
      this.ApplyOpera_btn.ForeColor = System.Drawing.Color.DarkBlue;
      this.ApplyOpera_btn.Location = new System.Drawing.Point(165, 172);
      this.ApplyOpera_btn.Name = "ApplyOpera_btn";
      this.ApplyOpera_btn.Size = new System.Drawing.Size(173, 23);
      this.ApplyOpera_btn.TabIndex = 30;
      this.ApplyOpera_btn.Text = "Apply settings to Opera Mobile";
      this.ApplyOpera_btn.UseVisualStyleBackColor = false;
      this.ApplyOpera_btn.Click += new System.EventHandler(this.ApplyOpera_btn_Click);
      // 
      // downloadLink
      // 
      this.downloadLink.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
      this.downloadLink.AutoSize = true;
      this.downloadLink.Location = new System.Drawing.Point(343, 416);
      this.downloadLink.Name = "downloadLink";
      this.downloadLink.Size = new System.Drawing.Size(165, 13);
      this.downloadLink.TabIndex = 31;
      this.downloadLink.TabStop = true;
      this.downloadLink.Text = "Download Opera Mobile Emulator";
      this.downloadLink.TextAlign = System.Drawing.ContentAlignment.TopRight;
      this.downloadLink.Click += new System.EventHandler(this.downloadLink_Click);
      // 
      // minFontSize_nud
      // 
      this.minFontSize_nud.Enabled = false;
      this.minFontSize_nud.Location = new System.Drawing.Point(9, 88);
      this.minFontSize_nud.Name = "minFontSize_nud";
      this.minFontSize_nud.Size = new System.Drawing.Size(51, 20);
      this.minFontSize_nud.TabIndex = 33;
      this.minFontSize_nud.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
      // 
      // groupBox1
      // 
      this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
      this.groupBox1.Controls.Add(this.setToDesktopUA_btn);
      this.groupBox1.Controls.Add(this.customUA_txt);
      this.groupBox1.Controls.Add(this.useCustomUA_chk);
      this.groupBox1.Controls.Add(this.label2);
      this.groupBox1.Controls.Add(this.useMinFontsize_chk);
      this.groupBox1.Controls.Add(this.minFontSize_nud);
      this.groupBox1.Controls.Add(this.ApplyOpera_btn);
      this.groupBox1.Controls.Add(this.widthZoom_txt);
      this.groupBox1.Controls.Add(this.widthZoom_chk);
      this.groupBox1.Location = new System.Drawing.Point(12, 196);
      this.groupBox1.Name = "groupBox1";
      this.groupBox1.Size = new System.Drawing.Size(505, 201);
      this.groupBox1.TabIndex = 34;
      this.groupBox1.TabStop = false;
      this.groupBox1.Text = "These settings need to be applied first";
      // 
      // setToDesktopUA_btn
      // 
      this.setToDesktopUA_btn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
      this.setToDesktopUA_btn.Enabled = false;
      this.setToDesktopUA_btn.Location = new System.Drawing.Point(406, 133);
      this.setToDesktopUA_btn.Name = "setToDesktopUA_btn";
      this.setToDesktopUA_btn.Size = new System.Drawing.Size(88, 23);
      this.setToDesktopUA_btn.TabIndex = 38;
      this.setToDesktopUA_btn.Text = "Set to desktop";
      this.setToDesktopUA_btn.UseVisualStyleBackColor = true;
      this.setToDesktopUA_btn.Click += new System.EventHandler(this.setToDesktopUA_Click);
      // 
      // customUA_txt
      // 
      this.customUA_txt.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
      this.customUA_txt.Enabled = false;
      this.customUA_txt.Location = new System.Drawing.Point(9, 135);
      this.customUA_txt.Name = "customUA_txt";
      this.customUA_txt.Size = new System.Drawing.Size(391, 20);
      this.customUA_txt.TabIndex = 37;
      // 
      // useCustomUA_chk
      // 
      this.useCustomUA_chk.AutoSize = true;
      this.useCustomUA_chk.Location = new System.Drawing.Point(9, 114);
      this.useCustomUA_chk.Name = "useCustomUA_chk";
      this.useCustomUA_chk.Size = new System.Drawing.Size(276, 17);
      this.useCustomUA_chk.TabIndex = 36;
      this.useCustomUA_chk.Text = "Use custom User-Agent: (standard is Android/Mobile)";
      this.useCustomUA_chk.UseVisualStyleBackColor = true;
      this.useCustomUA_chk.CheckedChanged += new System.EventHandler(this.useCustomUA_chk_CheckedChanged);
      // 
      // label2
      // 
      this.label2.AutoSize = true;
      this.label2.Location = new System.Drawing.Point(69, 44);
      this.label2.Name = "label2";
      this.label2.Size = new System.Drawing.Size(33, 13);
      this.label2.TabIndex = 35;
      this.label2.Text = "pixels";
      // 
      // useMinFontsize_chk
      // 
      this.useMinFontsize_chk.AutoSize = true;
      this.useMinFontsize_chk.Location = new System.Drawing.Point(9, 69);
      this.useMinFontsize_chk.Name = "useMinFontsize_chk";
      this.useMinFontsize_chk.Size = new System.Drawing.Size(133, 17);
      this.useMinFontsize_chk.TabIndex = 34;
      this.useMinFontsize_chk.Text = "Use minimum font size:";
      this.useMinFontsize_chk.UseVisualStyleBackColor = true;
      this.useMinFontsize_chk.CheckedChanged += new System.EventHandler(this.useMinFontsize_chk_CheckedChanged);
      // 
      // label3
      // 
      this.label3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
      this.label3.AutoSize = true;
      this.label3.Location = new System.Drawing.Point(14, 416);
      this.label3.Name = "label3";
      this.label3.Size = new System.Drawing.Size(83, 13);
      this.label3.TabIndex = 35;
      this.label3.Text = "0.3 beta - Dragy";
      // 
      // openHelp_btn
      // 
      this.openHelp_btn.Location = new System.Drawing.Point(268, 114);
      this.openHelp_btn.Name = "openHelp_btn";
      this.openHelp_btn.Size = new System.Drawing.Size(75, 23);
      this.openHelp_btn.TabIndex = 36;
      this.openHelp_btn.Text = "Open help";
      this.openHelp_btn.UseVisualStyleBackColor = true;
      this.openHelp_btn.Click += new System.EventHandler(this.openHelp_btn_Click);
      // 
      // useButtonForwarding
      // 
      this.useButtonForwarding.AutoSize = true;
      this.useButtonForwarding.Checked = true;
      this.useButtonForwarding.CheckState = System.Windows.Forms.CheckState.Checked;
      this.useButtonForwarding.Location = new System.Drawing.Point(15, 145);
      this.useButtonForwarding.Name = "useButtonForwarding";
      this.useButtonForwarding.Size = new System.Drawing.Size(502, 30);
      this.useButtonForwarding.TabIndex = 37;
      this.useButtonForwarding.Text = "Use MP to forward remote buttons to Opera Mobile (or use EventGhost to remap your" +
    " remote buttons \r\nDon\'t enable when you have already remapped your buttons for O" +
    "pera Mobile).";
      this.useButtonForwarding.UseVisualStyleBackColor = true;
      // 
      // FormSettings
      // 
      this.AcceptButton = this.buttonOk;
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.CancelButton = this.buttonCancel;
      this.ClientSize = new System.Drawing.Size(529, 471);
      this.Controls.Add(this.useButtonForwarding);
      this.Controls.Add(this.openHelp_btn);
      this.Controls.Add(this.label3);
      this.Controls.Add(this.downloadLink);
      this.Controls.Add(this.label1);
      this.Controls.Add(this.customargs_txt);
      this.Controls.Add(this.touchinterface_chk);
      this.Controls.Add(this.fullscreen_chk);
      this.Controls.Add(this.test_btn);
      this.Controls.Add(this.label4);
      this.Controls.Add(this.imageFileName_Editbox);
      this.Controls.Add(this.imageFileName_Button);
      this.Controls.Add(this.buttonCancel);
      this.Controls.Add(this.buttonOk);
      this.Controls.Add(this.groupBox1);
      this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
      this.MaximizeBox = false;
      this.MinimizeBox = false;
      this.Name = "FormSettings";
      this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
      this.Text = "Opera Mobile Launcher Settings";
      this.Load += new System.EventHandler(this.FormSettings_Load);
      ((System.ComponentModel.ISupportInitialize)(this.minFontSize_nud)).EndInit();
      this.groupBox1.ResumeLayout(false);
      this.groupBox1.PerformLayout();
      this.ResumeLayout(false);
      this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonOk;
        private System.Windows.Forms.Button buttonCancel;
        private System.Windows.Forms.Button imageFileName_Button;
        private System.Windows.Forms.TextBox imageFileName_Editbox;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button test_btn;
        private System.Windows.Forms.CheckBox fullscreen_chk;
        private System.Windows.Forms.CheckBox touchinterface_chk;
        private System.Windows.Forms.TextBox customargs_txt;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox widthZoom_txt;
        private System.Windows.Forms.CheckBox widthZoom_chk;
        private System.Windows.Forms.Button ApplyOpera_btn;
        private System.Windows.Forms.LinkLabel downloadLink;
        private System.Windows.Forms.NumericUpDown minFontSize_nud;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.CheckBox useMinFontsize_chk;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button openHelp_btn;
        private System.Windows.Forms.TextBox customUA_txt;
        private System.Windows.Forms.CheckBox useCustomUA_chk;
        private System.Windows.Forms.Button setToDesktopUA_btn;
        private System.Windows.Forms.CheckBox useButtonForwarding;

    }
}