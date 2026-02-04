namespace ScrVisionSystem
{
    partial class MidForm
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.btnMain = new System.Windows.Forms.ToolStripMenuItem();
            this.btnRecipe = new System.Windows.Forms.ToolStripMenuItem();
            this.btnSetting = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.btnLogin = new System.Windows.Forms.ToolStripMenuItem();
            this.btnLogout = new System.Windows.Forms.ToolStripMenuItem();
            this.btnUserManager = new System.Windows.Forms.ToolStripMenuItem();
            this.btnAbout = new System.Windows.Forms.ToolStripMenuItem();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tapMain = new System.Windows.Forms.TabPage();
            this.tapRecipe = new System.Windows.Forms.TabPage();
            this.tapSetting = new System.Windows.Forms.TabPage();
            this.tapAbout = new System.Windows.Forms.TabPage();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblScrewStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel3 = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel4 = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblMesStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel8 = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel6 = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblVisionStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel12 = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel13 = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblMesName = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel10 = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel9 = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblUser = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel2 = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblMachineStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel11 = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel5 = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblLog = new System.Windows.Forms.ToolStripStatusLabel();
            this.tolStripVer = new System.Windows.Forms.ToolStripStatusLabel();
            this.menuStrip1.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Font = new System.Drawing.Font("Microsoft YaHei UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnMain,
            this.btnRecipe,
            this.btnSetting,
            this.toolStripMenuItem1,
            this.btnAbout});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1264, 28);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // btnMain
            // 
            this.btnMain.Name = "btnMain";
            this.btnMain.Size = new System.Drawing.Size(49, 24);
            this.btnMain.Tag = "0";
            this.btnMain.Text = "主页";
            this.btnMain.Click += new System.EventHandler(this.btnMain_Click);
            // 
            // btnRecipe
            // 
            this.btnRecipe.Name = "btnRecipe";
            this.btnRecipe.Size = new System.Drawing.Size(49, 24);
            this.btnRecipe.Tag = "1";
            this.btnRecipe.Text = "产品";
            this.btnRecipe.Click += new System.EventHandler(this.btnMain_Click);
            // 
            // btnSetting
            // 
            this.btnSetting.Name = "btnSetting";
            this.btnSetting.Size = new System.Drawing.Size(49, 24);
            this.btnSetting.Tag = "2";
            this.btnSetting.Text = "设置";
            this.btnSetting.Click += new System.EventHandler(this.btnMain_Click);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnLogin,
            this.btnLogout,
            this.btnUserManager});
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(49, 24);
            this.toolStripMenuItem1.Text = "用户";
            // 
            // btnLogin
            // 
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(180, 24);
            this.btnLogin.Text = "登录";
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(180, 24);
            this.btnLogout.Text = "注销";
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // btnUserManager
            // 
            this.btnUserManager.Name = "btnUserManager";
            this.btnUserManager.Size = new System.Drawing.Size(180, 24);
            this.btnUserManager.Text = "管理";
            this.btnUserManager.Click += new System.EventHandler(this.btnUserManager_Click);
            // 
            // btnAbout
            // 
            this.btnAbout.Name = "btnAbout";
            this.btnAbout.Size = new System.Drawing.Size(49, 24);
            this.btnAbout.Tag = "3";
            this.btnAbout.Text = "关于";
            this.btnAbout.Click += new System.EventHandler(this.btnMain_Click);
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tapMain);
            this.tabControl1.Controls.Add(this.tapRecipe);
            this.tabControl1.Controls.Add(this.tapSetting);
            this.tabControl1.Controls.Add(this.tapAbout);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1264, 761);
            this.tabControl1.TabIndex = 1;
            // 
            // tapMain
            // 
            this.tapMain.Location = new System.Drawing.Point(4, 22);
            this.tapMain.Name = "tapMain";
            this.tapMain.Padding = new System.Windows.Forms.Padding(3);
            this.tapMain.Size = new System.Drawing.Size(1256, 735);
            this.tapMain.TabIndex = 0;
            this.tapMain.Text = "null";
            this.tapMain.UseVisualStyleBackColor = true;
            // 
            // tapRecipe
            // 
            this.tapRecipe.Location = new System.Drawing.Point(4, 22);
            this.tapRecipe.Name = "tapRecipe";
            this.tapRecipe.Padding = new System.Windows.Forms.Padding(3);
            this.tapRecipe.Size = new System.Drawing.Size(1256, 735);
            this.tapRecipe.TabIndex = 1;
            this.tapRecipe.Text = "tabPage2";
            this.tapRecipe.UseVisualStyleBackColor = true;
            // 
            // tapSetting
            // 
            this.tapSetting.Location = new System.Drawing.Point(4, 22);
            this.tapSetting.Name = "tapSetting";
            this.tapSetting.Padding = new System.Windows.Forms.Padding(3);
            this.tapSetting.Size = new System.Drawing.Size(1256, 735);
            this.tapSetting.TabIndex = 2;
            this.tapSetting.Text = "tabPage3";
            this.tapSetting.UseVisualStyleBackColor = true;
            // 
            // tapAbout
            // 
            this.tapAbout.Location = new System.Drawing.Point(4, 22);
            this.tapAbout.Name = "tapAbout";
            this.tapAbout.Padding = new System.Windows.Forms.Padding(3);
            this.tapAbout.Size = new System.Drawing.Size(1256, 735);
            this.tapAbout.TabIndex = 3;
            this.tapAbout.Text = "tabPage4";
            this.tapAbout.UseVisualStyleBackColor = true;
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel1,
            this.lblScrewStatus,
            this.toolStripStatusLabel3,
            this.toolStripStatusLabel4,
            this.lblMesStatus,
            this.toolStripStatusLabel8,
            this.toolStripStatusLabel6,
            this.lblVisionStatus,
            this.toolStripStatusLabel12,
            this.toolStripStatusLabel13,
            this.lblMesName,
            this.toolStripStatusLabel10,
            this.toolStripStatusLabel9,
            this.lblUser,
            this.toolStripStatusLabel2,
            this.lblMachineStatus,
            this.toolStripStatusLabel11,
            this.toolStripStatusLabel5,
            this.lblLog,
            this.tolStripVer});
            this.statusStrip1.Location = new System.Drawing.Point(0, 739);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1264, 22);
            this.statusStrip1.TabIndex = 2;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(44, 17);
            this.toolStripStatusLabel1.Text = "电批：";
            // 
            // lblScrewStatus
            // 
            this.lblScrewStatus.AutoSize = false;
            this.lblScrewStatus.BackColor = System.Drawing.Color.Red;
            this.lblScrewStatus.Name = "lblScrewStatus";
            this.lblScrewStatus.Size = new System.Drawing.Size(31, 17);
            // 
            // toolStripStatusLabel3
            // 
            this.toolStripStatusLabel3.AutoSize = false;
            this.toolStripStatusLabel3.Name = "toolStripStatusLabel3";
            this.toolStripStatusLabel3.Size = new System.Drawing.Size(20, 17);
            // 
            // toolStripStatusLabel4
            // 
            this.toolStripStatusLabel4.Name = "toolStripStatusLabel4";
            this.toolStripStatusLabel4.Size = new System.Drawing.Size(45, 17);
            this.toolStripStatusLabel4.Text = "Mes：";
            // 
            // lblMesStatus
            // 
            this.lblMesStatus.AutoSize = false;
            this.lblMesStatus.BackColor = System.Drawing.Color.Red;
            this.lblMesStatus.Name = "lblMesStatus";
            this.lblMesStatus.Size = new System.Drawing.Size(31, 17);
            // 
            // toolStripStatusLabel8
            // 
            this.toolStripStatusLabel8.AutoSize = false;
            this.toolStripStatusLabel8.Name = "toolStripStatusLabel8";
            this.toolStripStatusLabel8.Size = new System.Drawing.Size(20, 17);
            // 
            // toolStripStatusLabel6
            // 
            this.toolStripStatusLabel6.Name = "toolStripStatusLabel6";
            this.toolStripStatusLabel6.Size = new System.Drawing.Size(44, 17);
            this.toolStripStatusLabel6.Text = "视觉：";
            this.toolStripStatusLabel6.Visible = false;
            // 
            // lblVisionStatus
            // 
            this.lblVisionStatus.AutoSize = false;
            this.lblVisionStatus.BackColor = System.Drawing.Color.Red;
            this.lblVisionStatus.Name = "lblVisionStatus";
            this.lblVisionStatus.Size = new System.Drawing.Size(31, 17);
            this.lblVisionStatus.Visible = false;
            // 
            // toolStripStatusLabel12
            // 
            this.toolStripStatusLabel12.AutoSize = false;
            this.toolStripStatusLabel12.Name = "toolStripStatusLabel12";
            this.toolStripStatusLabel12.Size = new System.Drawing.Size(20, 17);
            // 
            // toolStripStatusLabel13
            // 
            this.toolStripStatusLabel13.Name = "toolStripStatusLabel13";
            this.toolStripStatusLabel13.Size = new System.Drawing.Size(70, 17);
            this.toolStripStatusLabel13.Text = "MES用户：";
            // 
            // lblMesName
            // 
            this.lblMesName.BackColor = System.Drawing.Color.Transparent;
            this.lblMesName.Name = "lblMesName";
            this.lblMesName.Size = new System.Drawing.Size(31, 17);
            this.lblMesName.Text = "Null";
            // 
            // toolStripStatusLabel10
            // 
            this.toolStripStatusLabel10.AutoSize = false;
            this.toolStripStatusLabel10.Name = "toolStripStatusLabel10";
            this.toolStripStatusLabel10.Size = new System.Drawing.Size(20, 17);
            // 
            // toolStripStatusLabel9
            // 
            this.toolStripStatusLabel9.Name = "toolStripStatusLabel9";
            this.toolStripStatusLabel9.Size = new System.Drawing.Size(44, 17);
            this.toolStripStatusLabel9.Text = "用户：";
            // 
            // lblUser
            // 
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(44, 17);
            this.lblUser.Text = "操作员";
            // 
            // toolStripStatusLabel2
            // 
            this.toolStripStatusLabel2.AutoSize = false;
            this.toolStripStatusLabel2.Name = "toolStripStatusLabel2";
            this.toolStripStatusLabel2.Size = new System.Drawing.Size(60, 17);
            // 
            // lblMachineStatus
            // 
            this.lblMachineStatus.Name = "lblMachineStatus";
            this.lblMachineStatus.Size = new System.Drawing.Size(31, 17);
            this.lblMachineStatus.Text = "Null";
            // 
            // toolStripStatusLabel11
            // 
            this.toolStripStatusLabel11.AutoSize = false;
            this.toolStripStatusLabel11.Name = "toolStripStatusLabel11";
            this.toolStripStatusLabel11.Size = new System.Drawing.Size(60, 17);
            // 
            // toolStripStatusLabel5
            // 
            this.toolStripStatusLabel5.Name = "toolStripStatusLabel5";
            this.toolStripStatusLabel5.Size = new System.Drawing.Size(44, 17);
            this.toolStripStatusLabel5.Text = "日志：";
            // 
            // lblLog
            // 
            this.lblLog.AutoSize = false;
            this.lblLog.Name = "lblLog";
            this.lblLog.Size = new System.Drawing.Size(1000, 17);
            this.lblLog.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tolStripVer
            // 
            this.tolStripVer.Name = "tolStripVer";
            this.tolStripVer.Size = new System.Drawing.Size(53, 17);
            this.tolStripVer.Text = "V1.0.1.6";
            // 
            // MidForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ClientSize = new System.Drawing.Size(1264, 761);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.tabControl1);
            this.MaximizeBox = false;
            this.Name = "MidForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "智能电批控制系统";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MidForm_FormClosing);
            this.Load += new System.EventHandler(this.MidForm_Load);
            this.SizeChanged += new System.EventHandler(this.MidForm_SizeChanged);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.tabControl1.ResumeLayout(false);
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem btnMain;
        private System.Windows.Forms.ToolStripMenuItem btnRecipe;
        private System.Windows.Forms.ToolStripMenuItem btnSetting;
        private System.Windows.Forms.ToolStripMenuItem btnAbout;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tapMain;
        private System.Windows.Forms.TabPage tapRecipe;
        private System.Windows.Forms.TabPage tapSetting;
        private System.Windows.Forms.TabPage tapAbout;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.ToolStripStatusLabel lblScrewStatus;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel3;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel4;
        private System.Windows.Forms.ToolStripStatusLabel lblMesStatus;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel8;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel6;
        private System.Windows.Forms.ToolStripStatusLabel lblVisionStatus;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel10;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel9;
        private System.Windows.Forms.ToolStripStatusLabel lblUser;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem btnLogin;
        private System.Windows.Forms.ToolStripMenuItem btnLogout;
        private System.Windows.Forms.ToolStripMenuItem btnUserManager;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel12;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel13;
        private System.Windows.Forms.ToolStripStatusLabel lblMesName;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel2;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel5;
        private System.Windows.Forms.ToolStripStatusLabel lblLog;
        private System.Windows.Forms.ToolStripStatusLabel lblMachineStatus;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel11;
        private System.Windows.Forms.ToolStripStatusLabel tolStripVer;
    }
}

