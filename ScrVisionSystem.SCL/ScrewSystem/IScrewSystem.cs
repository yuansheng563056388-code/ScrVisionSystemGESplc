using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScrVisionSystem.SCL.ScrewSystem
{
    /// <summary>
    /// 电批系统接口
    /// </summary>
    public interface IScrewSystem:ISVSystem
    {
        event EventHandler<EventArgs> RecivedLockResultEven;

        Result203 Result203 { get; }

        Result213 Result213 { get; set; }


        bool IsOpen { get; }
        bool IsLastScrw { get; }

        bool Open();

        /// <summary>
        /// 订阅数据
        /// </summary>
        /// <param name="sequence">订阅序号，由客户端指定，电批回复数据会包含此序号</param>
        /// <param name="slaveId">响应电批编号，0：不指定；1～255：目标电批</param>
        /// <param name="torqueDataEnable">是否扭力曲线数据</param>
        /// <param name="angleDataEnable">是否角度曲线数据</param>
        /// <param name="velocityDataEnable">是否速度曲线数据</param>
        /// <param name="sampleTime">曲线采样时间间隔(ms)，1～10</param>
        /// <param name="keepAlive">传输保持，0：手动请求锁付数据，一次请求回复一次，需要多次请求才能传输完一颗螺丝锁付数据；1：自动回复锁付数据；2：手动请求锁付数据，一次请求回复多次，直到传输完一颗螺丝锁付数据；</param>
        /// <param name="clear">锁付数据缓存控制，0：保留最新一颗；1：全部清空；</param>
        /// <returns>执行结果</returns>
        bool SubscriptionData(int sequence, int slaveId, bool torqueDataEnable, bool angleDataEnable, bool velocityDataEnable, int sampleTime, int keepAlive, bool clear);

        /// <summary>
        /// 传送锁附数据
        /// </summary>
        /// <param name="request">命令码，102或103或104</param>
        /// <param name="sequence">必须和订阅序号相同，否则无意义</param>
        /// <param name="slaveId">响应电批编号，0：不指定；1～255：目标电批</param>
        /// <param name="slaveId">选择锁付数据，
        //0：(模式0) 顺序读取当前螺丝锁付数据，读取完毕后，如果存在下一颗螺丝，则自动切换到下一颗螺丝；如果不存在下一颗螺丝，则返回空锁付数据；
        //1：(模式1) 从头开始读取当前螺丝锁付数据；
        //2：(模式2) 如果存在下一颗螺丝，则立即切换到下一颗螺丝，并从头开始读取螺丝锁付数据；如果不存在下一颗螺丝，则等同（模式0）；
        //3：(模式3) 如果当前螺丝不是最后一颗螺丝，则立即切换到最后一颗螺丝，并从头开始读取螺丝锁付数据；如果当前螺丝已经是最后一颗螺丝，则等同（模式0）；
        //4：(模式4) 立即切换到最后一颗螺丝，并从头开始读取螺丝锁付数据；
        //</param>
        /// <returns></returns>
        bool TransferLockData(int request, int sequence, int slaveId, int screw);

        /// <summary>
        /// 设置锁附参数
        /// </summary>
        /// <param name="slaveId">响应电批编号，0：不指定；1～255：目标电批</param>
        /// <param name="velocity">运行速度(rpm)，小于0：反转；大于0：正转</param>
        /// <param name="time">运行时间(ms)，0：时间不限；大于0：时间到达后自动停止</param>
        /// <param name="angle">运行角度(°) ，0：角度不限；大于0：角度到达后自动停止</param>
        /// <returns></returns>
        bool SetLockParameters(int slaveId, int velocity, int time, int angle);

        /// <summary>
        /// 根据规格索引获取螺丝参数
        /// </summary>
        /// <param name="slaveId">响应电批编号，0：不指定；1～255：目标电批<</param>
        /// <param name="screwid">螺丝规格编号</param>
        /// <returns>执行结果</returns>
        bool GetLockParameters(int slaveId, int screwid);

        /// <summary>
        /// 拆螺丝参数[112]
        /// </summary>
        /// <param name="torque">运行扭力(N.m)，0：最大扭力；大于0：指定扭力</param>
        /// <param name="velocity">运行速度(rpm)，小于0：反转；大于0：正转</param>
        /// <param name="time">运行时间(ms)，0：时间不限；大于0：时间到达后自动停止</param>
        /// <param name="angle">运行角度(°) ，0：角度不限；大于0：角度到达后自动停止</param>
        /// <returns></returns>
        bool SetRemovalParameter(int slaveId, float torque, int velocity, int time, int angle);

        /// <summary>
        /// 设置产品参数[130]
        /// </summary>
        /// <param name="slaveId">响应电批编号，0：不指定；1～255：目标电批</param>
        /// <param name="productId">产品编号，1～8</param>
        /// <param name="productName">产品名称</param>
        /// <param name="screw">产品使用的螺丝型号数组，1～8</param>
        /// <returns></returns>
        bool SetProductParameter(int slaveId, int productId, string productName, int screw);

        /// <summary>
        /// 空转运行[114]
        /// </summary>
        /// <param name="slaveId">响应电批编号，0：不指定；1～255：目标电批</param>
        /// <param name="velocity">运行速度(rpm)，小于0：反转；大于0：正转</param>
        /// <param name="time">运行时间(ms)，0：时间不限；大于0：时间到达后自动停止</param>
        /// <param name="angle">运行角度(°) ，0：角度不限；大于0：角度到达后自动停止</param>
        /// <returns></returns>
        bool IdleRunning(int slaveId, int velocity, int time, int angle);

        /// <summary>
        /// 拆螺丝[115]
        /// </summary>
        /// <param name="slaveId">响应电批编号，0：不指定；1～255：目标电批</param>
        /// <param name="torque">运行扭力(N.m)，0：最大扭力；大于0：指定扭力</param>
        /// <param name="velocity">运行速度(rpm)，小于0：反转；大于0：正转</param>
        /// <param name="time">运行时间(ms)，0：时间不限；大于0：时间到达后自动停止</param>
        /// <param name="angle">运行角度(°) ，0：角度不限；大于0：角度到达后自动停止</param>
        /// <returns></returns>
        bool Unscrew(int slaveId, float torque, int velocity, int time, int angle);

        /// <summary>
        /// 锁螺丝
        /// </summary>
        /// <param name="slaveId">响应电批编号，0：不指定；1～255：目标电批</param>
        /// <param name="screwId">螺丝型号，0：默认；1～8：指定型号，并自动切换为螺丝模式</param>
        /// <returns></returns>
        bool Screw(int slaveId, int screwId);

        /// <summary>
        /// 扭力测试[117]
        /// </summary>
        /// <param name="slaveId">响应电批编号，0：不指定；1～255：目标电批</param>
        /// <param name="currentPercent">电流百分比(%)，1～100</param>
        /// <param name="torqueValidTime">扭力保持时间(ms) </param>
        /// <param name="velocity">运行速度(rpm) </param>
        /// <returns></returns>
        bool TorsionTest(int slaveId, int currentPercent, int torqueValidTime, int velocity);

        /// <summary>
        /// 停止
        /// </summary>
        /// <param name="slaveId">响应电批编号，0：不指定；1～255：目标电批</param>
        /// <returns></returns>
        bool Stop(int slaveId);

        /// <summary>
        /// 状态查询[119]
        /// </summary>
        /// <param name="slaveId">响应电批编号，0：不指定；1～255：目标电批</param>
        /// <returns></returns>
        bool CheckStatus(int slaveId);

        /// <summary>
        /// 产品信息查询
        /// </summary>
        /// <param name="slaveId">响应电批编号，0：不指定；1～255：目标电批</param>
        /// <returns></returns>
        bool GetProductInfo(int slaveId);

        /// <summary>
        /// 扭力标定
        /// </summary>
        /// <param name="slaveId">响应电批编号，0：不指定；1～255：目标电批</param>
        /// <param name="index">第index个标定数据，1～12</param>
        /// <param name="count">共count个标定数据，1～12</param>
        /// <param name="currentPercent">电流百分比，1～100%</param>
        /// <param name="torque">扭力值(N.m)</param>
        /// <returns></returns>
        bool TorqueCalibration(int slaveId, int index, int count, int currentPercent, int torque);


        /// <summary>
        ///  电机自检[122]
        /// </summary>
        /// <param name="slaveId">响应电批编号，0：不指定；1～255：目标电批</param>
        /// <param name="ctrl">电机自检控制，0：查询自检结果；1：启动自检</param>
        /// <returns></returns>
        bool MotorSelfTtest(int slaveId, int ctrl);

        /// <summary>
        /// 锁付模式[123]
        /// </summary>
        /// <param name="slaveId">响应电批编号，0：不指定；1～255：目标电批</param>
        /// <param name="screwId">螺丝型号：1～8：并切换为螺丝模式</param>
        /// <returns></returns>
        bool SetLockoutModeScrewId(int slaveId, int screwId);

        /// <summary>
        /// 锁付模式[123]
        /// </summary>
        /// <param name="slaveId">响应电批编号，0：不指定；1～255：目标电批</param>
        /// <param name="screwId">产品编号：1～8：并切换为螺丝模式</param>
        /// <returns></returns>
        bool SetLockoutModeProductId(int slaveId, int productid);

        /// <summary>
        /// 电批通电控制[124]
        /// </summary>
        /// <param name="slaveId">响应电批编号，0：不指定；1～255：目标电批</param>
        /// <param name="enable">电批通电允许控制：0：断电；1：通电</param>
        /// <returns></returns>
        bool PowerCotrol(int slaveId, int enable);

        /// <summary>
        /// 锁付信息控制[125]
        /// </summary>
        /// <param name="slaveId">响应电批编号，0：不指定；1～255：目标电批</param>
        /// <param name="tightenClear">锁付信息控制：0：无效；1：清零当前产品；2：清零所有产品</param>
        /// <returns></returns>
        bool LockInfoCtr(int slaveId, int tightenClear);

        /// <summary>
        /// 写入条码
        /// </summary>
        /// <param name="slaveId">响应电批编号，0：不指定；1～255：目标电批</param>
        /// <param name="barcode">条码字符串</param>
        /// <returns></returns>
        bool WriteBarCode(int slaveId, string barcode);
    }
}
