using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZY.Common.Data;

namespace ScrVisionSystem.SCL.UesrMange
{
    public class User : IUser
    {
        private IOleDB oleDB;
        private string m_Name;
        private string m_Password;
        private UserType m_UserType;
        private bool m_Logined;
        public string Name
        {
            get
            {
                return m_Name;
            }
        }

        public string Password
        {
            get
            {
                return m_Password;
            }
        }

        public UserType UserType
        {
            get
            {
                return m_UserType;
            }
        }

        public bool Logined
        {
            get
            {
                return m_Logined;
            }
        }

        public User(IOleDB db)
        {
            this.oleDB = db;

            //LogIn("Admin", "051577");
        }

        public bool ChangePassword(string password)
        {
            string sql;
            int result;

            sql = "UPDATE User SET c='" + password + "' WHERE UserName='" + Name + "'";
            result = oleDB.OperateRecords(sql);

            return result > 0;
        }

        public bool ChangePassword(string username, string password)
        {
            string sql;
            int result;

            username = username.ToUpper();

            if (this.UserType != UserType.Admin)
            {
                return false;
            }

            sql = "UPDATE User SET Password='" + password + "' WHERE Name='" + username + "'";
            result = oleDB.OperateRecords(sql);

            return result > 0;
        }

        public bool AddUser(string userName, string password, UserType userType)
        {
            if (userName == null || userName.Length <= 0)
                throw new ArgumentNullException("username");
            if (password == null || password.Length <= 0)
                throw new ArgumentNullException("password");

            userName = userName.ToUpper();
            string sql;
            int result;

            sql = "INSERT INTO User (Name,Password,Type) VALUES('" + userName + "','" + password + "'" + "," + (int)userType + ")";
            result = oleDB.OperateRecords(sql);

            return result > 0;
        }

        public bool DeleteUser(string username)
        {
            string sql;
            int result;

            username = username.ToUpper();

            sql = "DELETE FROM User WHERE Name='" + username + "'";
            result = oleDB.OperateRecords(sql);

            return result > 0;
        }

        public bool LogIn(string userName, string password)
        {
            string sql;

            userName = userName.ToUpper();

            sql = "SELECT Name,Type FROM User WHERE Name='" + userName + "' AND Password='" + password + "'";
            using (DataTable dtUser = oleDB.SelectDataTable(sql))
            {
                if (dtUser == null)
                {
                    LogOut();
                    return false;
                }

                if (dtUser.Rows.Count > 0)
                {
                    m_Name = dtUser.Rows[0][0].ToString();
                    m_Password = password;
                    m_UserType = (UserType)(Convert.ToInt16(dtUser.Rows[0][1].ToString()));
                    m_Logined = true;

                    return true;
                }
                else
                {
                    LogOut();
                    return false;
                }
            }
        }

        public bool LogOut()
        {
            m_Name = "";
            m_Password = "";
            m_Logined = false;
            m_UserType = UserType.Operator;

            return true;
        }

        public List<string> GetAllUserName()
        {
            string sql;
            List<string> lstName = new List<string>();

            sql = "SELECT Name FROM User";
            using (DataTable dtUser = oleDB.SelectDataTable(sql))
            {
                if (dtUser == null)
                {
                    LogOut();
                    return lstName;
                }

                for (int i = 0; i < dtUser.Rows.Count; i++)
                {
                    lstName.Add(dtUser.Rows[i][0].ToString());
                }

                return lstName;
            }
        }

        public bool ChangeUser(string username, string password, UserType userType)
        {
            string sql;
            int result;

            username = username.ToUpper();

            if (this.UserType != UserType.Admin)
            {
                return false;
            }

            sql = "UPDATE User SET Password='" + password + "'" + ",Type = '" + (int)userType + "' WHERE Name='" + username + "'";
            result = oleDB.OperateRecords(sql);

            return result > 0;
        }

        public bool GetUser(string username, out string password, out UserType userType)
        {
            string sql;

            sql = "SELECT * FROM User where Name =" + "'" + username + "'";
            password = string.Empty;
            userType = UserType.Operator;

            using (DataTable dtUser = oleDB.SelectDataTable(sql))
            {
                if (dtUser == null)
                {
                    password = string.Empty;
                    userType = UserType.Operator;
                    return false;
                }

                if (dtUser.Rows.Count > 0)
                {
                    password = dtUser.Rows[0][1].ToString();
                    userType = (UserType)(Convert.ToInt16(dtUser.Rows[0][2]));
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }
    }
}
