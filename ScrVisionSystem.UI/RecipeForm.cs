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
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ScrVisionSystem
{
    public partial class RecipeForm : Form
    {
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

        #endregion

        private AutoSizeFormClass AutoSizeFormClass;

        public int PicControlWidth
        {
            get
            {
                return pnlRecipePic.Width;
            }
        }

        public int PicControlHeight
        {
            get
            {
                return pnlRecipePic.Height;
            }
        }
        public RecipeForm()
        {
            InitializeComponent();
            AutoSizeFormClass = new AutoSizeFormClass();
            AutoSizeFormClass.controllInitializeSize(this);
            FormBorderStyle = FormBorderStyle.None;
            TopLevel = false;
            Visible = true;
            //Size = new Size(1896, 945);

            SetStyle(ControlStyles.UserPaint, true);
            SetStyle(ControlStyles.AllPaintingInWmPaint, true); // 禁止擦除背景.
            SetStyle(ControlStyles.DoubleBuffer, true); //双缓冲
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            //Size size = pnlRecipePic.BackgroundImage.Size;
            //Size size1 = pnlRecipePic.Size;

            //return;

            App.Recipe = new Recipe();
            RefreshRecipeShow();
        }

        /// <summary>
        /// 刷新配方显示
        /// </summary>
        private void RefreshRecipeShow()
        {
            try
            {
                txtRecipeName.Text = App.Recipe.Name;

                pnlRecipePic.BackgroundImage = App.Recipe.Image;

                pnlRecipePic.Controls.Clear();
                dgvScrew.Rows.Clear();


                pnlRecipePic.ControlAdded -= pnlRecipePicControlChanged;
                pnlRecipePic.ControlRemoved -= pnlRecipePicControlChanged;

                foreach (var item in App.Recipe.Screws)
                {
                    // 图像显示
                    BlinkingLedControl bLink = new BlinkingLedControl();
                    bLink.Size = new Size(App.MachineSystem.GeSize, App.MachineSystem.GeSize);
                    bLink.LightColor = Color.Orange;
                    bLink.Tag = item.ProgramIndex;
                    bLink.Location = item.Point;
                    bLink.EnableFlicker = false;
                    bLink.LabText = (pnlRecipePic.Controls.Count + 1).ToString();
                    bLink.Click += new EventHandler(bLink_Click);
                    pnlRecipePic.Controls.Add(bLink);

                    // 列表显示
                    dgvScrew.Rows.Add(bLink.LabText, item.ProgramIndex);
                }

                pnlRecipePic.ControlAdded += pnlRecipePicControlChanged;
                pnlRecipePic.ControlRemoved += pnlRecipePicControlChanged;
                pnlRecipePicControlChanged(this, new ControlEventArgs(pnlRecipePic));

                this.Refresh();
            }
            catch { }
        }

        private void pnlRecipePicControlChanged(object sender, ControlEventArgs e)
        {
            dgvScrew.Rows.Clear();
            for (int i = 0; i < pnlRecipePic.Controls.Count; i++)
            {
                BlinkingLedControl bLink = pnlRecipePic.Controls[i] as BlinkingLedControl;
                dgvScrew.Rows.Add(bLink.LabText, bLink.Tag == null ? "1" : bLink.Tag.ToString());
            }
        }

        private void bLink_Click(object sender, EventArgs e)
        {
            BlinkingLedControl control = sender as BlinkingLedControl;
            control.Selected = !control.Selected;
        }

        private void btnImage_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.InitialDirectory = @"\Picture";
            ofd.RestoreDirectory = true;
            ofd.Filter = "imge file(*.jpg)|*.jpg|(*.png)|*.png";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                Image img = Image.FromFile(ofd.FileName);
                pnlRecipePic.BackgroundImage = img;
            }
        }

        private void btnDeleteAll_Click(object sender, EventArgs e)
        {
            this.pnlRecipePic.Controls.Clear();
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            //Size size = pnlRecipePic.BackgroundImage.Size;

            if (App.MachineSystem.OpenRecipe())
            {
                RefreshRecipeShow();
            }
        }

        private void btnDeleteSelect_Click(object sender, EventArgs e)
        {
            List<BlinkingLedControl> index = new List<BlinkingLedControl>();

            for (int i = 0; i < pnlRecipePic.Controls.Count; i++)
            {
                BlinkingLedControl bLink = (BlinkingLedControl)pnlRecipePic.Controls[i];

                if (bLink.Selected)
                {
                    index.Add(bLink);
                }
            }

            pnlRecipePic.ControlAdded -= pnlRecipePicControlChanged;
            pnlRecipePic.ControlRemoved -= pnlRecipePicControlChanged;

            for (int i = 0; i < index.Count; i++)
            {
                this.pnlRecipePic.Controls.Remove(index[i]);
            }

            for (int i = 0; i < pnlRecipePic.Controls.Count; i++)
            {
                BlinkingLedControl bLink = (BlinkingLedControl)pnlRecipePic.Controls[i];
                bLink.LabText = (i + 1).ToString();
            }


            pnlRecipePic.ControlAdded += pnlRecipePicControlChanged;
            pnlRecipePic.ControlRemoved += pnlRecipePicControlChanged;
            pnlRecipePicControlChanged(this, new ControlEventArgs(pnlRecipePic));
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            UpdateRecipe();

            if (App.MachineSystem.SaveRecipe())
            {
                MessageBox.Show("配方保存成功!");
            }
            else
            {
                MessageBox.Show("配方保存失败!");
            }
        }

        /// <summary>
        /// 更新配方
        /// </summary>
        private void UpdateRecipe()
        {
            App.Recipe.Name = txtRecipeName.Text;
            App.Recipe.Image = pnlRecipePic.BackgroundImage;
            App.Recipe.Screws.Clear();


            for (int i = 0; i < pnlRecipePic.Controls.Count; i++)
            {
                BlinkingLedControl bLink = (BlinkingLedControl)pnlRecipePic.Controls[i];
                Screw screw = new Screw();
                screw.Index = Convert.ToInt16(bLink.LabText);
                screw.Point = bLink.Location;
                if (dgvScrew.Rows.Count > i)
                {
                    screw.ProgramIndex = Convert.ToInt16(dgvScrew.Rows[i].Cells[1].Value);
                }
                else
                {
                    screw.ProgramIndex = 1;
                }

                App.Recipe.Screws.Add(screw);
            }
        }

        private void pnlRecipePic_MouseClick(object sender, MouseEventArgs e)
        {
            BlinkingLedControl control = new BlinkingLedControl();
            control.Size = new Size(App.MachineSystem.GeSize, App.MachineSystem.GeSize);
            control.LightColor = Color.Orange;
            control.Location = new Point(e.X - App.MachineSystem.GeSize / 2, e.Y - App.MachineSystem.GeSize / 2);
            control.LabText = (pnlRecipePic.Controls.Count + 1).ToString();
            control.Click += new EventHandler(bLink_Click);
            control.EnableFlicker = false;
            this.pnlRecipePic.Controls.Add(control);
            Thread.Sleep(10);
            this.Refresh();
        }

        private void RecipeForm_SizeChanged(object sender, EventArgs e)
        {
            AutoSizeFormClass.controlAutoSize(this);
        }
    }
}
