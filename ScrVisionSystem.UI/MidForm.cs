using HZH_Controls.Controls;
using ScrVisionSystem.HAL;
using ScrVisionSystem.SCL;
using ScrVisionSystem.SCL.ScrewSystem;
using Sunny.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using System.Windows.Forms;

namespace ScrVisionSystem
{
    public partial class MidForm : Form
    {
        private System.Timers.Timer timer;
        private AutoSizeFormClass autoSizeFormClass;

        public MainForm mainForm;
        public RecipeForm recipeForm;

        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll", SetLastError = true)]
        private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint processId);

        public static bool IsCurrentProcessForegroundWindow()
        {
            IntPtr foregroundWindowHandle = GetForegroundWindow();
            uint processId;
            GetWindowThreadProcessId(foregroundWindowHandle, out processId);

            return processId == Process.GetCurrentProcess().Id;
        }


        #region 界面优化
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x02000000;
                if (this.IsXpOr2003 == true)
                {
                    cp.ExStyle |= 0x00080000;
                    this.Opacity = 1;
                }
                return cp;
            }
        }  //防止闪烁


        private Boolean IsXpOr2003
        {
            get
            {
                OperatingSystem os = Environment.OSVersion;
                Version vs = os.Version;

                if (os.Platform == PlatformID.Win32NT)

                    if ((vs.Major == 5) && (vs.Minor != 0))
                        return true;
                    else
                        return false;
                else
                    return false;
            }
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == 0x0014) // 禁掉清除背景消息
                return;
            base.WndProc(ref m);
        }

        #endregion

        public MidForm()
        {
            InitializeComponent();
            //this.Size = new Size(1920, 1040);
            autoSizeFormClass = new AutoSizeFormClass();
            autoSizeFormClass.controllInitializeSize(this);

            App.MachineSystem = new MachineSystem();
            App.MachineSystem.Initialize();

            Thread thread = new Thread(App.MachineSystem.RunRecipe);
            thread.IsBackground = true;
            thread.Start();
        }

        private void MidForm_Load(object sender, EventArgs e)
        {
            SVSystem.User.LogOut();

            this.MaximizedBounds = Screen.PrimaryScreen.WorkingArea;
            this.WindowState = FormWindowState.Maximized;

            mainForm = new MainForm(this);
            mainForm.Dock = DockStyle.Fill;
            tapMain.Controls.Add(mainForm);

            recipeForm = new RecipeForm();
            recipeForm.Dock = DockStyle.Fill;
            recipeForm.Show();

            tapRecipe.Controls.Add(recipeForm);
            SetForm setForm = new SetForm();
            setForm.Dock = DockStyle.Fill;
            tapSetting.Controls.Add(setForm);

            timer = new System.Timers.Timer();
            timer.Interval = 500;
            timer.Enabled = true;
            timer.Elapsed += new System.Timers.ElapsedEventHandler(UpdateMenu);
            timer.Start();
            SVSystem.WriteLoged += new Action<DateTime, string>(ShowLog);

            // 为了获取Recipe的图片控件真实大小
            tabControl1.SelectedIndex = 1;
            tabControl1.SelectedIndex = 0;

            SVSystem.WriteLog("打开软件!");
        }

        private void ShowLog(DateTime time, string arg2)
        {
            lblLog.Text = arg2;
        }

        private void UpdateMenu(object sender, ElapsedEventArgs e)
        {
            try
            {
                this.BeginInvoke(new Action(() =>
                {
                    btnRecipe.Enabled = (SVSystem.User.UserType == SCL.UesrMange.UserType.Admin || SVSystem.User.UserType == SCL.UesrMange.UserType.Enginner);
                    btnSetting.Enabled = SVSystem.User.UserType == SCL.UesrMange.UserType.Admin;
                    btnUserManager.Enabled = SVSystem.User.UserType == SCL.UesrMange.UserType.Admin;

                    lblScrewStatus.BackColor = App.MachineSystem.ScrewSystem.IsOpen ? Color.Green : Color.Red;
                    lblMesStatus.BackColor = App.MachineSystem.MesOnLine ? Color.Green : Color.Red;

                    lblMesName.Text = App.MachineSystem.MesUser;
                    lblUser.Text = SVSystem.User.Name;
                    lblMachineStatus.Text = App.MachineSystem.MachineStatus.ToString();
                }));

                if (!IsCurrentProcessForegroundWindow())
                {
                    SVSystem.NoActiveFlag = true;
                    Console.WriteLine("000");
                }
                else
                {
                    SVSystem.NoActiveFlag = false;
                    Console.WriteLine("111");
                }
            }
            catch { }
        }

        private void btnMain_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = Convert.ToInt16((sender as ToolStripMenuItem).Tag);
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            LoginForm loginForm = new LoginForm();
            loginForm.ShowDialog();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            SVSystem.User.LogOut();
        }

        private void btnUserManager_Click(object sender, EventArgs e)
        {
            UserManager userManager = new UserManager();
            userManager.ShowDialog();
        }

        private void MidForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            SVSystem.UpdateRecipeData();
            SVSystem.UpdateBatchUseTime();

            App.MachineSystem.Colse();
        }

        private void MidForm_SizeChanged(object sender, EventArgs e)
        {
            autoSizeFormClass.controlAutoSize(this);
        }
    }
}
