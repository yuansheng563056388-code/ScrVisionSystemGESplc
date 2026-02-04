using ScrVisionSystem.HAL;
using ScrVisionSystem.SCL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ScrVisionSystem
{
    public partial class SetForm : Form
    {
        private AutoSizeFormClass AutoSizeFormClass;
        public SetForm()
        {
            InitializeComponent();
            AutoSizeFormClass = new AutoSizeFormClass();
            AutoSizeFormClass.controllInitializeSize(this);

            FormBorderStyle = FormBorderStyle.None;
            TopLevel = false;
            Visible = true;
            Size = new Size(1896, 945);
        }

        private void SetForm_Load(object sender, EventArgs e)
        {
            RefreshSetiingShow();
        }

        private void RefreshSetiingShow()
        {
            try
            {
                // 电批
                txtScrewIP.Text = App.MachineSystem.Setting.ScrewIP;
                txtScrewPort.Text = App.MachineSystem.Setting.Port.ToString();
                txtScrewID.Text = App.MachineSystem.Setting.ScrewID;
                txtScrewReadTimeout.Text = App.MachineSystem.Setting.ReadTimeOut.ToString();

                // Mes
                txtMesUri.Text = App.MachineSystem.Setting.MesUrl;
                cmbMesEnable.SelectedIndex = App.MachineSystem.Setting.EnableMes ? 0 : 1;

                // 系统设置
                txtFactoryName.Text = App.MachineSystem.Setting.FACTORYNAME;
                txtMachineName.Text = App.MachineSystem.Setting.EQPID;
                txtUnionID.Text = App.MachineSystem.Setting.UNITID;
                txtLockDelay.Text = App.MachineSystem.Setting.LockDelay.ToString();
                txtTryTime.Text = App.MachineSystem.Setting.TryMaxTime.ToString();
                cmbEnableMode.SelectedIndex = App.MachineSystem.Setting.PowerAfterScanCode ? 0 : 1;
            }
            catch (Exception ex)
            {
                SVSystem.WriteExLog(ex);
            }
        }

        private void uiButton1_Click(object sender, EventArgs e)
        {
            try
            {
                // 电批
                App.MachineSystem.Setting.ScrewIP = txtScrewIP.Text;
                App.MachineSystem.Setting.Port = Convert.ToInt16(txtScrewPort.Text);
                App.MachineSystem.Setting.ScrewID = txtScrewID.Text;
                App.MachineSystem.Setting.ReadTimeOut = Convert.ToInt16(txtScrewReadTimeout.Text);

                if (App.MachineSystem.SaveSetting())
                {
                    MessageBox.Show("保存设置成功");
                }
                else
                {
                    MessageBox.Show("保存设置失败!");
                }

                RefreshSetiingShow();
            }
            catch (Exception ex)
            {
                SVSystem.WriteExLog(ex);
            }
        }

        private void uiButton2_Click(object sender, EventArgs e)
        {
            try
            {
                // Mes
                App.MachineSystem.Setting.MesUrl = txtMesUri.Text;
                App.MachineSystem.Setting.EnableMes = cmbMesEnable.SelectedIndex == 0;

                if (App.MachineSystem.SaveSetting())
                {
                    MessageBox.Show("保存设置成功");
                }
                else
                {
                    MessageBox.Show("保存设置失败!");
                }

                RefreshSetiingShow();
            }
            catch (Exception ex)
            {
                SVSystem.WriteExLog(ex);
            }
        }

        private void uiButton3_Click(object sender, EventArgs e)
        {
            try
            {
                // 系统设置
                App.MachineSystem.Setting.FACTORYNAME = txtFactoryName.Text;
                App.MachineSystem.Setting.EQPID = txtMachineName.Text;
                App.MachineSystem.Setting.UNITID = txtUnionID.Text;
                App.MachineSystem.Setting.TryMaxTime = Convert.ToInt16(txtTryTime.Text);
                App.MachineSystem.Setting.PowerAfterScanCode = cmbEnableMode.SelectedIndex == 0;
                App.MachineSystem.Setting.LockDelay = Convert.ToInt16(txtLockDelay.Text);

                if (App.MachineSystem.SaveSetting())
                {
                    MessageBox.Show("保存设置成功");
                }
                else
                {
                    MessageBox.Show("保存设置失败!");
                }

                RefreshSetiingShow();
            }
            catch (Exception ex)
            {
                SVSystem.WriteExLog(ex);
            }
        }

        private void SetForm_SizeChanged(object sender, EventArgs e)
        {
            AutoSizeFormClass.controlAutoSize(this);
        }
    }
}
