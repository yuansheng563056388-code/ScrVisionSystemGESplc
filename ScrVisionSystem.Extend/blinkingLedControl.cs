using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ScrVisionSystem.Extend
{
    public class BlinkingLedControl : UserControl
    {
        private bool isLit = false;
        private Timer timer;
        private System.Windows.Forms.Label label1;
        private Color m_LightColor;
        private Color m_DarkColor;
        private bool m_Select;

        private System.Windows.Forms.Label lab;



        public bool EnableFlicker
        {
            get
            {
                return timer.Enabled;
            }
            set
            {
                timer.Enabled = value;
            }
        }

        public Color LightColor
        {
            get
            {
                return m_LightColor;
            }
            set
            {
                m_LightColor = value;
                isLit = false;
                this.Invalidate();
            }
        }

        public Color DarkColor
        {
            get
            {
                return m_DarkColor;
            }
            set
            {
                m_DarkColor = value;
                isLit = false;
                this.Invalidate();
            }
        }

        public string LabText
        {
            get
            {
                return lab.Text;
            }
            set
            {
                lab.Text = value;
            }
        }

        public bool Selected
        {
            get
            {
                return m_Select;
            }
            set
            {
                if (m_Select != value)
                {
                    m_Select = value;
                }

                if (m_Select)
                {
                    EnableFlicker = false;
                    this.LightColor = Color.DarkGray;
                }
                else
                {
                    EnableFlicker = true;
                    this.LightColor = Color.Lime;
                }
            }
        }


        public BlinkingLedControl()
        {
            // 设置控件的大小
            this.BackColor = Color.Transparent; // 默认状态为熄灭

            lab = new System.Windows.Forms.Label();
            lab.AutoSize = true;
            lab.Font = new Font(lab.Font.Name, 25, lab.Font.Style);
            lab.Click += new EventHandler(labClick);
            this.Controls.Add(lab);

            // 初始化Timer
            timer = new Timer();
            timer.Interval = 400; // 设定时间间隔为500毫秒
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private void labClick(object sender, EventArgs e)
        {
            OnClick(e);
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            isLit = !isLit;
            //this.BackColor = isLit ? Color.Transparent : Color.Transparent;
            this.Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            lab.Location = new Point(this.Width / 2 - lab.Width / 2, this.Height / 2 - lab.Height / 2);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            if (isLit)
            {
                g.FillEllipse(new SolidBrush(Color.GreenYellow), 0, 0, this.Width, this.Height);
            }
            else
            {
                g.FillEllipse(new SolidBrush(LightColor), 0, 0, this.Width, this.Height);
            }
        }

    }
}
