using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScrVisionSystem.SCL.UesrMange
{
    /// <summary>
    ///  用户类型
    /// </summary>
    public enum UserType
    {
        Admin = 0,
        Enginner = 1,
        Operator = 2,
    }

    /// <summary>
    ///  用户接口
    /// </summary>
    public interface IUser
    {
        /// <summary>
        /// 获取用户名称
        /// </summary>
        string Name { get; }

        /// <summary>
        /// 获取用户密码
        /// </summary>
        string Password { get; }

        /// <summary>
        /// 用户已登录
        /// </summary>
        bool Logined { get; }

        /// <summary>
        /// 用户类型
        /// </summary>
        UserType UserType { get; }

        /// <summary>
        /// 修改自己的密码
        /// </summary>
        /// <param name="password"></param>
        /// <returns></returns>
        bool ChangePassword(string password);

        /// <summary>
        /// 修改其他用户的密码
        /// </summary>
        /// <param name="username">用户名</param>
        /// <param name="password">密码</param>
        /// <returns></returns>
        bool ChangePassword(string username, string password);

        /// <summary>
        /// 修改用户
        /// </summary>
        /// <param name="username">用户名</param>
        /// <param name="password">密码</param>
        /// <returns></returns>
        bool ChangeUser(string username, string password, UserType userType);

        /// <summary>
        /// 添加用户
        /// </summary>
        /// <param name="username">用户名</param>
        /// <param name="password">密码</param>
        /// <param name="userType">用户类型</param>
        /// <returns>执行结果</returns>
        bool AddUser(string username, string password, UserType userType);

        /// <summary>
        /// 删除用户
        /// </summary>
        /// <param name="username"></param>
        /// <returns></returns>
        bool DeleteUser(string username);

        /// <summary>
        /// 登录
        /// </summary>
        /// <param name="userName">用户名</param>
        /// <param name="paasword">密码</param>
        /// <returns>执行结果</returns>
        bool LogIn(string userName, string paasword);

        /// <summary>
        /// 登录
        /// </summary>
        /// <param name="userName">用户名</param>
        /// <param name="paasword">密码</param>
        /// <returns>执行结果</returns>
        bool LogOut();

        /// <summary>
        /// 获取全部用户列表
        /// </summary>
        /// <returns></returns>
        List<string> GetAllUserName();

        /// <summary>
        /// 跟据用户名获取用户
        /// </summary>
        /// <param name="username"></param>
        /// <returns></returns>
        bool GetUser(string username, out string password, out UserType userType);
    }
}
