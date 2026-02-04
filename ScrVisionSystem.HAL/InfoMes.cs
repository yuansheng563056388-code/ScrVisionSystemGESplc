using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace ScrVisionSystem.HAL
{
    public class InfoMes
    {
        [XmlRoot("Message")]
        [Serializable]
        public class AreYouThere
        {
            public Header Header { get; set; }

            public Return Return { get; set; }

            public Body Body { get; set; }
        }

        [Serializable]
        public class Header
        {
            /// <summary>
            /// 消息名称
            /// </summary>
            public string MESSAGENAME { get; set; }

            /// <summary>
            /// TFT/TP
            /// </summary>
            public string FACTORYNAME { get; set; }

            /// <summary>
            /// 设备ID
            /// </summary>
            public string EQPID { get; set; }

            /// <summary>
            /// 时间戳，yyyyMMddHHmmssffff
            /// </summary>
            public string TRANSACTIONID { get; set; }

            /// <summary>
            /// 对于消息的回复的目的地
            /// </summary>
            public string REPLYDESTINATIONNAME { get; set; }
        }

        [Serializable]
        public class Return
        {
            public int RETURNCODE { get; set; }

            public string RETURNMESSAGE { get; set; }
        }

        [Serializable]
        public class Body
        {
            public string EQPID { set; get; }
        }


        #region ProductProcessStart

        [Serializable]
        public class ProductProcessStartBody : Body
        {
            /// <summary>
            /// 设备名称
            /// </summary>
            public string UNITID { get; set; }

            /// <summary>
            /// 作业员
            /// </summary>
            public string OPERATORID { get; set; }

            /// <summary>
            /// 工单号
            /// </summary>
            public string WORKORDER { get; set; }

            /// <summary>
            /// 产品来料批次(预留)
            /// </summary>
            public string PRODUCTLOT { get; set; }

            /// <summary>
            /// 产品ID
            /// </summary>
            public string PRODUCTID { get; set; }


        }

        [XmlRoot("Message")]

        [Serializable]
        public class ProductProcessStart
        {
            public Header Header { get; set; }

            public Return Return { get; set; }

            public ProductProcessStartBody Body { get; set; }
        }
        #endregion

        #region ProductProcessEnd

        [XmlRoot("Message")]

        [Serializable]
        public class ProductProcessEnd
        {
            public Header Header { get; set; }

            public Return Return { get; set; }

            public ProductProcessEndBody Body { get; set; }
        }

        [Serializable]
        public class ProductProcessEndBody : Body
        {
            /// <summary>
            /// 设备名称
            /// </summary>
            public string UNITID { get; set; }

            /// <summary>
            /// 设备单元名称
            /// </summary>
            public string OPERATORID { get; set; }

            /// <summary>
            /// 产品ID
            /// </summary>
            public string PRODUCTID { get; set; }

            /// <summary>
            /// 产品类型
            /// </summary>
            public string PRODUCTCODE { get; set; }

            /// <summary>
            /// 产品工单号
            /// </summary>
            public string WORKORDER { get; set; }

            /// <summary>
            /// 产品批次号
            /// </summary>
            public string PRODUCTLOT { get; set; }

            /// <summary>
            /// 产品等级
            /// </summary>
            public string PRODUCTJUDGE { get; set; }

            /// <summary>
            /// 图片路径
            /// </summary>
            public string IMAGEURL { get; set; }


            /// <summary>
            /// 过站备注
            /// </summary>
            public string REMARK { get; set; }

            /// <summary>
            /// 不良列表
            /// </summary>
            public List<DEFECT> DEFECTLIST { get; set; }

            public List<MATERIAL> MATERIALLIST { get; set; }
        }

        [Serializable]
        public class DEFECT
        {
            /// <summary>
            /// 不良代码
            /// </summary>
            public string DEFECTCODE { get; set; }
        }

        [Serializable]
        public class MATERIAL
        {
            /// <summary>
            /// ACF/POL/IC/BL…
            /// </summary>
            public string MATERIALTYPE { get; set; }

            /// <summary>
            /// 物料批次
            /// </summary>
            public string MATERIALLOT { get; set; }


            /// <summary>
            /// 物料唯一编号：BL，PCB，FPA三种物料有此种号码
            /// </summary>
            public string MATERIALID { get; set; }

            /// <summary>
            /// 数量（预留）
            /// </summary>
            public string MATERIALQTY { get; set; }
        }

        #endregion

        #region ProductProcessData

        [XmlRoot("Message")]
        [Serializable]
        public class ProductProcessData
        {
            public Header Header { get; set; }

            public Return Return { get; set; }

            public ProductProcessDataBody Body { get; set; }
        }

        [Serializable]
        public class ProductProcessDataBody : Body
        {
            /// <summary>
            /// 设备单元名称
            /// </summary>
            public string UNITID { get; set; }

            /// <summary>
            /// 作业员
            /// </summary>
            public string OPERATORID { get; set; }

            /// <summary>
            /// 产品ID
            /// </summary>
            public string PRODUCTID { get; set; }

            /// <summary>
            /// 产品类型
            /// </summary>
            public string PRODUCTCODE { get; set; }

            /// <summary>
            /// 工单号
            /// </summary>
            public string WORKORDER { get; set; }

            /// <summary>
            /// 来料批次号
            /// </summary>
            public string PRODUCTLOT { get; set; }

            /// <summary>
            /// 产品等级
            /// </summary>
            public string PRODUCTJUDGE { get; set; }


            public List<ITEM> ITEMLIST { get; set; }
        }

        [Serializable]
        public class ITEM
        {
            public string ITEMNAME { get; set; }

            public List<SITE> SITELIST { get; set; }
        }

        [Serializable]
        public class SITE
        {
            public string SITENAME { get; set; }

            public string SITEVALUE { get; set; }
        }
        #endregion
        #region UserLoginRequest

        [XmlRoot("Message")]
        [Serializable]
        public class UserLoginRequest
        {
            public Header Header { get; set; }

            public Return Return { get; set; }

            public UserLoginRequestBody Body { get; set; }
        }

        [Serializable]
        public class UserLoginRequestBody : Body
        {
            /// <summary>
            /// 设备单元名称
            /// </summary>
            public string UNITID { get; set; }

            /// <summary>
            /// 作业员
            /// </summary>
            public string USERNAME { get; set; }

            /// <summary>
            /// 产品ID
            /// </summary>
            public string PASSWORD { get; set; }
        }
        #endregion

        #region UserLogOutRequest

        [XmlRoot("Message")]
        [Serializable]
        public class UserLogOutRequest
        {
            public Header Header { get; set; }

            public Return Return { get; set; }

            public UserLogOutRequestBody Body { get; set; }
        }

        [Serializable]
        public class UserLogOutRequestBody : Body
        {
            /// <summary>
            /// 作业员
            /// </summary>
            public string USERNAME { get; set; }
        }
        #endregion


        #region UserLoginRequestReply

        [XmlRoot("Message")]

        [Serializable]
        public class UserLoginRequestReply
        {
            public Header Header { get; set; }

            public Return Return { get; set; }

            public UserLoginRequestReplyBody Body { get; set; }
        }

        [Serializable]
        public class UserLoginRequestReplyBody : Body
        {
            /// <summary>
            /// 设备单元名称
            /// </summary>
            public string UNITID { get; set; }

            /// <summary>
            /// 产品ID
            /// </summary>
            public string PASSWORD { get; set; }
        }
        #endregion
    }
}
