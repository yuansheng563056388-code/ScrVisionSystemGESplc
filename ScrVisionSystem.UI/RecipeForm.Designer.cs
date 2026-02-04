namespace ScrVisionSystem
{
    partial class RecipeForm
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            this.textBox10 = new System.Windows.Forms.TextBox();
            this.label49 = new System.Windows.Forms.Label();
            this.txtRecipeName = new System.Windows.Forms.TextBox();
            this.label47 = new System.Windows.Forms.Label();
            this.pnlRecipePic = new System.Windows.Forms.Panel();
            this.dgvScrew = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPRogram = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnNew = new Sunny.UI.UIButton();
            this.btnOpen = new Sunny.UI.UIButton();
            this.btnImage = new Sunny.UI.UIButton();
            this.btnDeleteAll = new Sunny.UI.UIButton();
            this.btnDeleteSelect = new Sunny.UI.UIButton();
            this.btnSave = new Sunny.UI.UIButton();
            ((System.ComponentModel.ISupportInitialize)(this.dgvScrew)).BeginInit();
            this.SuspendLayout();
            // 
            // textBox10
            // 
            this.textBox10.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox10.Location = new System.Drawing.Point(213, 73);
            this.textBox10.Name = "textBox10";
            this.textBox10.Size = new System.Drawing.Size(226, 21);
            this.textBox10.TabIndex = 83;
            // 
            // label49
            // 
            this.label49.AutoSize = true;
            this.label49.Font = new System.Drawing.Font("宋体", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label49.Location = new System.Drawing.Point(22, 73);
            this.label49.Name = "label49";
            this.label49.Size = new System.Drawing.Size(159, 20);
            this.label49.TabIndex = 82;
            this.label49.Text = "控制器程序编号:";
            // 
            // txtRecipeName
            // 
            this.txtRecipeName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRecipeName.Location = new System.Drawing.Point(213, 26);
            this.txtRecipeName.Name = "txtRecipeName";
            this.txtRecipeName.Size = new System.Drawing.Size(226, 21);
            this.txtRecipeName.TabIndex = 79;
            // 
            // label47
            // 
            this.label47.AutoSize = true;
            this.label47.Font = new System.Drawing.Font("宋体", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label47.Location = new System.Drawing.Point(22, 26);
            this.label47.Name = "label47";
            this.label47.Size = new System.Drawing.Size(99, 20);
            this.label47.TabIndex = 78;
            this.label47.Text = "产品型号:";
            // 
            // pnlRecipePic
            // 
            this.pnlRecipePic.BackColor = System.Drawing.Color.Gray;
            this.pnlRecipePic.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pnlRecipePic.Location = new System.Drawing.Point(561, 0);
            this.pnlRecipePic.Name = "pnlRecipePic";
            this.pnlRecipePic.Size = new System.Drawing.Size(712, 801);
            this.pnlRecipePic.TabIndex = 84;
            this.pnlRecipePic.MouseClick += new System.Windows.Forms.MouseEventHandler(this.pnlRecipePic_MouseClick);
            // 
            // dgvScrew
            // 
            this.dgvScrew.AllowUserToAddRows = false;
            this.dgvScrew.AllowUserToDeleteRows = false;
            this.dgvScrew.AllowUserToResizeColumns = false;
            this.dgvScrew.AllowUserToResizeRows = false;
            this.dgvScrew.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("宋体", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvScrew.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this.dgvScrew.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvScrew.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.colPRogram});
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle8.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvScrew.DefaultCellStyle = dataGridViewCellStyle8;
            this.dgvScrew.Location = new System.Drawing.Point(12, 108);
            this.dgvScrew.Name = "dgvScrew";
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle9.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvScrew.RowHeadersDefaultCellStyle = dataGridViewCellStyle9;
            this.dgvScrew.RowHeadersVisible = false;
            this.dgvScrew.RowHeadersWidth = 60;
            dataGridViewCellStyle10.Font = new System.Drawing.Font("宋体", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.dgvScrew.RowsDefaultCellStyle = dataGridViewCellStyle10;
            this.dgvScrew.RowTemplate.Height = 23;
            this.dgvScrew.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvScrew.Size = new System.Drawing.Size(540, 645);
            this.dgvScrew.TabIndex = 85;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewCellStyle7.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.dataGridViewTextBoxColumn1.DefaultCellStyle = dataGridViewCellStyle7;
            this.dataGridViewTextBoxColumn1.HeaderText = "螺丝序号";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.Width = 120;
            // 
            // colPRogram
            // 
            this.colPRogram.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colPRogram.HeaderText = "程序编号";
            this.colPRogram.Name = "colPRogram";
            // 
            // btnNew
            // 
            this.btnNew.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNew.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnNew.Location = new System.Drawing.Point(455, 19);
            this.btnNew.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new System.Drawing.Size(97, 35);
            this.btnNew.TabIndex = 0;
            this.btnNew.Text = "新建";
            this.btnNew.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            // 
            // btnOpen
            // 
            this.btnOpen.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOpen.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnOpen.Location = new System.Drawing.Point(352, 766);
            this.btnOpen.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnOpen.Name = "btnOpen";
            this.btnOpen.Size = new System.Drawing.Size(97, 35);
            this.btnOpen.TabIndex = 1;
            this.btnOpen.Text = "打开产品";
            this.btnOpen.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnOpen.Click += new System.EventHandler(this.btnOpen_Click);
            // 
            // btnImage
            // 
            this.btnImage.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnImage.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnImage.Location = new System.Drawing.Point(8, 766);
            this.btnImage.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnImage.Name = "btnImage";
            this.btnImage.Size = new System.Drawing.Size(84, 35);
            this.btnImage.TabIndex = 2;
            this.btnImage.Text = "产品图片";
            this.btnImage.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnImage.Click += new System.EventHandler(this.btnImage_Click);
            // 
            // btnDeleteAll
            // 
            this.btnDeleteAll.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeleteAll.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnDeleteAll.Location = new System.Drawing.Point(102, 766);
            this.btnDeleteAll.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnDeleteAll.Name = "btnDeleteAll";
            this.btnDeleteAll.Size = new System.Drawing.Size(84, 35);
            this.btnDeleteAll.TabIndex = 3;
            this.btnDeleteAll.Text = "删除全部";
            this.btnDeleteAll.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnDeleteAll.Click += new System.EventHandler(this.btnDeleteAll_Click);
            // 
            // btnDeleteSelect
            // 
            this.btnDeleteSelect.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeleteSelect.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnDeleteSelect.Location = new System.Drawing.Point(196, 766);
            this.btnDeleteSelect.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnDeleteSelect.Name = "btnDeleteSelect";
            this.btnDeleteSelect.Size = new System.Drawing.Size(84, 35);
            this.btnDeleteSelect.TabIndex = 4;
            this.btnDeleteSelect.Text = "删除选中";
            this.btnDeleteSelect.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnDeleteSelect.Click += new System.EventHandler(this.btnDeleteSelect_Click);
            // 
            // btnSave
            // 
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnSave.Location = new System.Drawing.Point(455, 766);
            this.btnSave.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(97, 35);
            this.btnSave.TabIndex = 5;
            this.btnSave.Text = "保存产品";
            this.btnSave.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // RecipeForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1280, 820);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnOpen);
            this.Controls.Add(this.btnDeleteSelect);
            this.Controls.Add(this.btnDeleteAll);
            this.Controls.Add(this.btnNew);
            this.Controls.Add(this.btnImage);
            this.Controls.Add(this.dgvScrew);
            this.Controls.Add(this.pnlRecipePic);
            this.Controls.Add(this.textBox10);
            this.Controls.Add(this.label49);
            this.Controls.Add(this.txtRecipeName);
            this.Controls.Add(this.label47);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "RecipeForm";
            this.Text = "RecipeForm";
            this.SizeChanged += new System.EventHandler(this.RecipeForm_SizeChanged);
            ((System.ComponentModel.ISupportInitialize)(this.dgvScrew)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBox10;
        private System.Windows.Forms.Label label49;
        private System.Windows.Forms.TextBox txtRecipeName;
        private System.Windows.Forms.Label label47;
        private System.Windows.Forms.Panel pnlRecipePic;
        private System.Windows.Forms.DataGridView dgvScrew;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPRogram;
        private Sunny.UI.UIButton btnNew;
        private Sunny.UI.UIButton btnOpen;
        private Sunny.UI.UIButton btnImage;
        private Sunny.UI.UIButton btnDeleteAll;
        private Sunny.UI.UIButton btnDeleteSelect;
        private Sunny.UI.UIButton btnSave;
    }
}