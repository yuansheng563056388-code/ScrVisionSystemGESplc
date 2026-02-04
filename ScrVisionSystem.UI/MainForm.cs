using ScrVisionSystem.Extend;
using ScrVisionSystem.HAL;
using ScrVisionSystem.SCL;
using ScrVisionSystem.SCL.ScrewSystem;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ScrVisionSystem
{
    public partial class MainForm : Form
    {
        private Timer barcodeUpdateTime;
        private Timer updateTime;
        private static IntPtr hhook;
        private HocyHook scannerListener;
        private Dictionary<int, string> programScrewDic;
        private AutoSizeFormClass AutoSizeFormClass;
        private MidForm midForm;

        public MainForm(MidForm form)
        {
            InitializeComponent();
            AutoSizeFormClass = new AutoSizeFormClass();
            AutoSizeFormClass.controllInitializeSize(this);
            //helper = new AutoSizeHelper();
            //helper.SetContainer(this);
            FormBorderStyle = FormBorderStyle.None;
            TopLevel = false;
            Visible = true;
            //Size = new Size(1896, 945);
            dgvRecipe.EnableHeadersVisualStyles = false; // 关闭头部视觉效果，减少闪烁
            this.midForm = form;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            App.MachineSystem.SetPicBox(pnlMainRecipePic);

            txtMesUserName.Text = App.MachineSystem.LastMesMame;
            txtUserPassword.Text = App.MachineSystem.LastPassword;

            barcodeUpdateTime = new Timer();
            barcodeUpdateTime.Interval = 200;
            barcodeUpdateTime.Tick += new EventHandler(barcodeWriteend);

            updateTime = new Timer();
            updateTime.Interval = 1200;
            updateTime.Enabled = true;
            updateTime.Tick += new EventHandler(UpdateShow);

            //创建钩子类
            scannerListener = new HocyHook();
            scannerListener.ScanerEvent += ScannerListener_ScanerEvent;
            scannerListener.Start();//开始监听
                                    //监听过程
                                    //scannerListener.Stop();//停止监听

            App.MachineSystem.ScrewSystem.RecivedLockResultEven += new EventHandler<EventArgs>(RecivedLockResultEven);
        }

        private void RecivedLockResultEven(object sender, EventArgs e)
        {
            if (App.MachineSystem.MachineStatus != MachineStatus.Locking) return;

            if (App.Recipe == null) return;

            this.BeginInvoke(new Action(() =>
            {
                // 扭力显示
                double minTorque = (App.MachineSystem.ScrewSystem.Result203.torquemin / SVSystem.UnitCovRatio);
                double maxTorque = (App.MachineSystem.ScrewSystem.Result203.torquemax / SVSystem.UnitCovRatio);
                double actTorque = (App.MachineSystem.ScrewSystem.Result203.peaktorque / SVSystem.UnitCovRatio);
                double setTorque = (App.MachineSystem.ScrewSystem.Result203.torquetarget / SVSystem.UnitCovRatio);

                bool torqueRes = ((App.MachineSystem.ScrewSystem.Result203.result & (1 << 25)) == 0 && (App.MachineSystem.ScrewSystem.Result203.result & (1 << 26)) == 0);
                if (actTorque > maxTorque || actTorque < minTorque)
                {
                    torqueRes = false;
                }

                lblSetTorque.Text = setTorque.ToString("F3");
                lblActTorque.Text = actTorque.ToString("F3"); ;
                lblResTortise.Text = torqueRes ? "PASS" : "NG";
                lblResTortise.ForeColor = torqueRes ? Color.Green : Color.Red;
                lblTorqueRange.Text = minTorque.ToString("F3") + "-" + maxTorque.ToString("F3");

                // 角度
                double minAngle = App.MachineSystem.ScrewSystem.Result203.anglemin;
                double maxAngle = App.MachineSystem.ScrewSystem.Result203.anglemax;
                double actAngle = App.MachineSystem.ScrewSystem.Result203.totalangle;

                bool AngleRes = ((App.MachineSystem.ScrewSystem.Result203.result & (1 << 23)) == 0 && (App.MachineSystem.ScrewSystem.Result203.result & (1 << 24)) == 0);
                if (actAngle > maxAngle || actAngle < minAngle)
                {
                    AngleRes = false;
                }

                lblActAngle.Text = actAngle.ToString("F1");
                lblResAngle.Text = AngleRes ? "PASS" : "NG";
                lblResAngle.ForeColor = AngleRes ? Color.Green : Color.Red;
                lblAngleRange.Text = minAngle.ToString("F1") + "-" + maxAngle.ToString("F1");

                // 最终结果
                lblResult.Text = App.MachineSystem.ScrewSystem.Result203.result == 0 ? "PASS" : "NG";
                lblResult.ForeColor = App.MachineSystem.ScrewSystem.Result203.result == 0 ? Color.Green : Color.Red;
            }));
        }

        private void ScannerListener_ScanerEvent(string codes)
        {
            if (SVSystem.NoActiveFlag) return;

            // 没有输入工单不让生产
            if (txtRecipeOrder.Text.Trim().Length <= 0)
            {
                MessageBox.Show("请输入工单后再扫码生产!", "警告", MessageBoxButtons.OK);

                return;
            }


            lblActAngle.Focus();
            if (App.MachineSystem.MachineStatus == MachineStatus.WaitScan)
            {
                if (codes.Contains(' '))
                {
                    MessageBox.Show("条码异常!请切换输入法后重新扫码!", "警告", MessageBoxButtons.OK);
                    return;
                }

                txtBarcode.Text = string.Empty;
                txtBarcode.Text = codes.Trim();
                txtBarcode.ForeColor = Color.Red;
            }
        }


        private void UpdateShow(object sender, EventArgs e)
        {
            this.BeginInvoke(new Action(() =>
            {
                try
                {
                    //lblSetTorque.Focus();// 去除其他点击事件
                    //txtBarcode.Enabled = App.MachineSystem.MachineStatus == MachineStatus.WaitScan;

                    lblTotalProducts.Text = SVSystem.ProductCount.ToString();
                    lplTotalScrews.Text = SVSystem.ScrewCount.ToString();
                    lblUseTime.Text = SVSystem.ScrewUseTime.ToString();
                    lblMesUser.Text = App.MachineSystem.MesUser.Length > 0 ? "已登录" : "未登录";
                    lblMesUser.ForeColor = App.MachineSystem.MesUser.Length > 0 ? Color.Green : Color.Red;

                    if (SVSystem.ScrewCount > 0)
                    {
                        lblYield.Text = (((double)SVSystem.ScrewOkCount / (double)SVSystem.ScrewCount) * 100.0F).ToString("F2") + "%";
                    }
                    else
                    {
                        lblYield.Text = "100%";
                    }

                    if (App.Recipe != null)
                    {
                        UpdateScrewParamShow();
                    }
                }
                catch (Exception ex)
                {
                    SVSystem.WriteExLog(ex);
                }
            }));
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            if (App.MachineSystem.OpenRecipe())
            {
                RefreshRecipeShow();
            }
        }

        private void RefreshRecipeShow()
        {
            try
            {
                this.Invoke(new Action(() =>
                {
                    txtRecipeName.Text = App.Recipe.Name;
                    pnlMainRecipePic.BackgroundImage = App.Recipe.Image;

                    pnlMainRecipePic.Controls.Clear();

                    foreach (var item in App.Recipe.Screws)
                    {
                        double xScale = (double)pnlMainRecipePic.Width / (double)midForm.recipeForm.PicControlWidth;
                        double yScale = (double)pnlMainRecipePic.Height / (double)midForm.recipeForm.PicControlHeight;

                        // 图像显示
                        BlinkingLedControl bLink = new BlinkingLedControl();
                        bLink.Size = new Size((int)(App.MachineSystem.GeSize * xScale), (int)(App.MachineSystem.GeSize * yScale));
                        bLink.Tag = item.ProgramIndex;
                        double y = (item.Point.Y * yScale);
                        bLink.Location = new Point((int)(item.Point.X * xScale), (int)(item.Point.Y * yScale));
                        bLink.LabText = (pnlMainRecipePic.Controls.Count + 1).ToString();
                        bLink.LightColor = Color.Orange;
                        bLink.EnableFlicker = false;

                        pnlMainRecipePic.Controls.Add(bLink);
                    }

                    dgvRecipe.Rows.Clear();
                    List<DataGridViewRow> lstRows = new List<DataGridViewRow>();
                    dgvRecipe.Rows.AddRange(lstRows.ToArray());
                    dgvRecipe.ClearSelection();
                    this.pnlMainRecipePic.Refresh();
                }));
            }
            catch { }
        }

        private void UpdateScrewParamShow()
        {
            try
            {
                this.BeginInvoke(new Action(() =>
                {
                    if (App.MachineSystem.ProgramScrewDic == null) return;

                    //dgvRecipe.Rows.Clear();
                    List<DataGridViewRow> lstRows = new List<DataGridViewRow>();

                    int rowIndex = 0;
                    foreach (var item in App.MachineSystem.ProgramScrewDic)
                    {
                        if (item.Value.Length > 0)
                        {
                            if (App.MachineSystem.ScrewSystem.GetLockParameters(1, item.Key))
                            {
                                if (dgvRecipe.Rows.Count - 1 >= rowIndex)
                                {
                                    DataGridViewRow row = dgvRecipe.Rows[rowIndex];
                                    row.Cells[0].Value = item.Key;
                                    row.Cells[1].Value = string.Format("{0} [{1} - {2}]", Math.Round(App.MachineSystem.ScrewSystem.Result213.torquetarget / SVSystem.UnitCovRatio, 2).ToString("F2"),
                                       Math.Round(App.MachineSystem.ScrewSystem.Result213.torquemin / SVSystem.UnitCovRatio, 2).ToString("F2"), Math.Round(App.MachineSystem.ScrewSystem.Result213.torquemax / SVSystem.UnitCovRatio, 2).ToString("F2"));
                                    row.Cells[2].Value = string.Format("{0} [{1} - {2}]", (App.MachineSystem.ScrewSystem.Result213.angletarget).ToString(),
                                        (App.MachineSystem.ScrewSystem.Result213.anglemin).ToString(), (App.MachineSystem.ScrewSystem.Result213.anglemax).ToString());
                                    row.Cells[3].Value = item.Value.Trim(',');
                                }
                                else
                                {
                                    DataGridViewRow row = new DataGridViewRow();
                                    row.CreateCells(dgvRecipe);
                                    row.Cells[0].Value = item.Key;

                                    if (App.MachineSystem.ScrewSystem.Result213 != null)
                                    {

                                        row.Cells[1].Value = string.Format("{0} [{1} - {2}]", Math.Round(App.MachineSystem.ScrewSystem.Result213.torquetarget / SVSystem.UnitCovRatio, 2).ToString("F2"),
                                           Math.Round(App.MachineSystem.ScrewSystem.Result213.torquemin / SVSystem.UnitCovRatio, 2).ToString("F2"), Math.Round(App.MachineSystem.ScrewSystem.Result213.torquemax / SVSystem.UnitCovRatio, 2).ToString("F2"));
                                        row.Cells[2].Value = string.Format("{0} [{1} - {2}]", (App.MachineSystem.ScrewSystem.Result213.angletarget).ToString(),
                                            (App.MachineSystem.ScrewSystem.Result213.anglemin).ToString(), (App.MachineSystem.ScrewSystem.Result213.anglemax).ToString());
                                    }

                                    row.Cells[3].Value = item.Value.Trim(',');
                                    dgvRecipe.Rows.Add(row);
                                }

                                rowIndex++;
                            }
                        }
                    }

                    // 移除多余行
                    for (int i = rowIndex; i <= dgvRecipe.Rows.Count - 1; i++)
                    {
                        dgvRecipe.Rows.RemoveAt(rowIndex);
                    }

                    dgvRecipe.ClearSelection();
                }));
            }
            catch { }
        }

        private void txtBarcode_TextChanged(object sender, EventArgs e)
        {
            if (App.MachineSystem.MachineStatus == MachineStatus.WaitScan)
            {
                barcodeUpdateTime.Stop();
                barcodeUpdateTime.Start();
            }
        }

        /// <summary>
        ///  条码输入完成
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        /// <exception cref="NotImplementedException"></exception>
        private void barcodeWriteend(object sender, EventArgs e)
        {
            if (txtBarcode.Text.Length <= 0) return;

            if (App.MachineSystem.MachineStatus == MachineStatus.WaitScan)
            {
                barcodeUpdateTime.Stop();
                App.MachineSystem.Barcode = txtBarcode.Text;
                App.MachineSystem.PRODUCTLOT = txtPRODUCTLOT.Text;
                App.MachineSystem.OrderName = txtRecipeOrder.Text;
                App.MachineSystem.PRODUCTCODE = txtPRODUCTCODE.Text;
                App.MachineSystem.PRODUCTJUDGE = txtPRODUCTJUDGE.Text;
                App.MachineSystem.Scaned = true;

                SVSystem.WriteLog("触发扫码完成!" + App.MachineSystem.Barcode, true);
            }
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            scannerListener.Stop();
        }

        private void btnLoginMes_Click(object sender, EventArgs e)
        {
            if (!App.MachineSystem.UserLoginRequest(txtMesUserName.Text.Trim(), txtUserPassword.Text.Trim()))
            {
                MessageBox.Show("登录失败:" + App.MachineSystem.AcqLoginReply.Message);
            }
            else
            {
                App.MachineSystem.MesUser = txtMesUserName.Text.Trim();
                App.MachineSystem.LastMesMame = txtMesUserName.Text.Trim();
                App.MachineSystem.LastPassword = txtUserPassword.Text.Trim();
                SVSystem.WriteLog("MES登录成功!", true);
            }
        }

        private void btnClearAllProducts_Click(object sender, EventArgs e)
        {
            SVSystem.ProductCount = 0;
            SVSystem.ScrewCount = 0; ;
            SVSystem.ScrewOkCount = 0;
            SVSystem.UpdateRecipeData();
        }

        private void btnClearHeadLife_Click(object sender, EventArgs e)
        {
            SVSystem.ScrewUseTime = 0;
            SVSystem.UpdateBatchUseTime();
        }

        private void uiButton1_Click(object sender, EventArgs e)
        {
            App.MachineSystem.MachineStatus = MachineStatus.WaitScan;
            App.MachineSystem.ResetBlinkStatus();
        }

        private void btnLogoutMes_Click(object sender, EventArgs e)
        {
            App.MachineSystem.UserLogOut(txtMesUserName.Text.Trim());
            App.MachineSystem.MesUser = "";
        }

        private void MainForm_SizeChanged(object sender, EventArgs e)
        {
            AutoSizeFormClass.controlAutoSize(this);
        }
    }
}
