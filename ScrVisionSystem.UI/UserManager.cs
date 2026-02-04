using ScrVisionSystem.HAL;
using ScrVisionSystem.SCL;
using ScrVisionSystem.SCL.UesrMange;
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
    public partial class UserManager : Form
    {
        private AutoSizeFormClass AutoSizeFormClass;
        public UserManager()
        {
            InitializeComponent();
            AutoSizeFormClass = new AutoSizeFormClass();
            AutoSizeFormClass.controllInitializeSize(this);
        }

        private void UserManager_Load(object sender, EventArgs e)
        {
            RefreshUserShow();
        }

        private void RefreshUserShow()
        {
            List<string> lstName = SVSystem.User.GetAllUserName();

            tvwUser.Nodes.Clear();
            for (int i = 0; i < lstName.Count; i++)
            {
                if (lstName[i] != "ADMIN")
                {
                    tvwUser.Nodes.Add(lstName[i]);
                }
            }
        }

        private void tvwUser_AfterSelect(object sender, TreeViewEventArgs e)
        {
            string password = string.Empty;
            UserType type = UserType.Operator;

            string name = tvwUser.SelectedNode.Text;
            txtUserName.Text = name;

            if (SVSystem.User.GetUser(name, out password, out type))
            {
                txtPassword.Text = password;
                cmbUserType.SelectedIndex = (int)type;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string name = txtUserName.Text;
            string password = txtPassword.Text;
            UserType type = (UserType)cmbUserType.SelectedIndex;

            if (SVSystem.User.AddUser(name, password, type))
            {
                MessageBox.Show("用户添加成功!");
            }
            else
            {
                MessageBox.Show("用户添加失败!");
            }

            RefreshUserShow();
        }

        private void btnModify_Click(object sender, EventArgs e)
        {
            string name = txtUserName.Text;
            string password = txtPassword.Text;
            UserType type = (UserType)cmbUserType.SelectedIndex;

            if (SVSystem.User.ChangeUser(name, password, type))
            {
                MessageBox.Show("用户修改成功!");
            }
            else
            {
                MessageBox.Show("用户修改失败!");
            }

            RefreshUserShow();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            string name = txtUserName.Text;

            if (SVSystem.User.DeleteUser(name))
            {
                MessageBox.Show("删除成功!");
            }
            else
            {
                MessageBox.Show("删除失败!");
            }

            RefreshUserShow();
        }

        private void UserManager_SizeChanged(object sender, EventArgs e)
        {
            AutoSizeFormClass.controlAutoSize(this);
        }
    }
}
