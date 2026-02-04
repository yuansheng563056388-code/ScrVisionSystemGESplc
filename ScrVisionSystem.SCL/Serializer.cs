using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.Serialization.Formatters.Binary;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using System.Xml;

namespace ScrVisionSystem.SCL
{
    public static class Serializer
    {
        /// <summary>
        /// 复制对象。
        /// </summary>
        /// <typeparam name="T">对象类型。</typeparam>
        /// <param name="t">要复制的对象。</param>
        /// <returns></returns>
        public static T Clone<T>(T t)
        {
            if (!typeof(T).IsSerializable)
            {
                throw new ArgumentException("The type must be serializable.", "obj");
            }

            if (Object.ReferenceEquals(t, null))
            {
                return default(T);
            }

            return BinaryClone(t);
        }

        /// <summary>
        /// 把一个对象复制成另外一个类型的对象。
        /// </summary>
        /// <typeparam name="T">新对象类型。</typeparam>
        /// <param name="obj">要复制的对象。</param>
        /// <returns></returns>
        public static T Clone<T>(object obj) where T : new()
        {
            T newObj = new T();

            try
            {
                var type1 = obj.GetType();
                var type2 = newObj.GetType();

                foreach (var proper in type2.GetProperties())
                {
                    if (proper.CanWrite)
                    {
                        var name = proper.Name;
                        var properInfo = type1.GetProperty(name);
                        var value = properInfo.GetValue(obj, null);
                        proper.SetValue(newObj, value, null);
                    }
                }
            }
            catch { }

            return newObj;
        }

        /// <summary>
        /// 二进制序列化的方式进行深拷贝。
        /// 确保需要拷贝的类里的所有成员已经标记为 [Serializable] 如果没有加该特性特报错。
        /// </summary>
        /// <returns></returns>
        public static T BinaryClone<T>(T t)
        {
            // 创建二进制序列化对象。
            BinaryFormatter bf = new BinaryFormatter();
            using (MemoryStream ms = new MemoryStream())
            {
                // 将对象序列化到内存中。
                bf.Serialize(ms, t);
                //将内存流的位置设为0。
                ms.Position = 0;
                // 反序列化。
                return (T)bf.Deserialize(ms);
            }
        }

        /// <summary>
        /// Xml序列化的方式实现深拷贝。
        /// </summary>
        /// <returns></returns>
        public static T XmlClone<T>(T t)
        {
            //创建Xml序列化对象
            XmlSerializer xml = new XmlSerializer(typeof(T));
            using (MemoryStream ms = new MemoryStream())
            {
                // 将对象序列化到内存中。
                xml.Serialize(ms, t);
                // 将内存流的位置设为0。
                ms.Position = 0;
                // 反序列化。
                return (T)xml.Deserialize(ms);
            }
        }

        /// <summary>
        /// 从二进制文件反序列化生成对象。
        /// </summary>
        /// <typeparam name="T">对象类型，可以是父类型。</typeparam>
        /// <param name="file">文件路径。</param>
        /// <returns></returns>
        public static T FromBinaryFile<T>(string file)
        {
            try
            {
                using (FileStream fs = new FileStream(file, FileMode.Open))
                {
                    BinaryFormatter bf = new BinaryFormatter();
                    Object obj = bf.Deserialize(fs);
                    fs.Close();

                    return (T)obj;
                }
            }
            catch
            {
                return default(T);
            }
        }

        /// <summary>
        /// 从字节数组反序列化生成对象。
        /// </summary>
        /// <typeparam name="T">对象类型，可以是父类型。</typeparam>
        /// <param name="bytes">字节数组。</param>
        /// <returns></returns>
        public static T FromBytes<T>(byte[] bytes)
        {
            try
            {
                using (MemoryStream stream = new MemoryStream(bytes))
                {
                    BinaryFormatter bf = new BinaryFormatter();
                    Object obj = bf.Deserialize(stream);

                    return (T)obj;
                }
            }
            catch
            {
                return default(T);
            }
        }

        /// <summary>
        /// 从Json字符串反序列化生成对象。
        /// </summary>
        /// <typeparam name="T">对象类型。</typeparam>
        /// <param name="json">Json字符串。</param>
        /// <returns></returns>
        public static T FromJson<T>(string json)
        {
            try
            {
                T deserializedObj = JsonConvert.DeserializeObject<T>(json);

                return deserializedObj;
            }
            catch
            {
                return default(T);
            }
        }



        /// <summary>
        /// 把对象序列化保存到二进制文件。
        /// </summary>
        /// <param name="obj">要序列化的对象。</param>
        /// <param name="file">文件路径。</param>
        /// <returns></returns>
        public static bool ToBinaryFile(object obj, string file)
        {
            try
            {
                using (FileStream fs = new FileStream(file, FileMode.Create))
                {
                    BinaryFormatter bf = new BinaryFormatter();
                    bf.Serialize(fs, obj);
                    fs.Close();

                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 从Xml字符串反序列化生成对象。
        /// </summary>
        /// <typeparam name="T">对象类型，不能是父类型。</typeparam>
        /// <param name="str">字符串。</param>
        /// <param name="encoding">编码默认为UTF-8。</param>
        /// <returns></returns>
        public static T FromXmlString<T>(string str, Encoding encoding = null)
        {
            Type type = typeof(T);
            if (encoding == null)
            {
                encoding = Encoding.UTF8;
            }

            try
            {
                XmlSerializer xs = new XmlSerializer(type);
                using (MemoryStream stream = new MemoryStream(encoding.GetBytes(str)))
                {
                    object obj = xs.Deserialize(stream);

                    return (T)Convert.ChangeType(obj, type);
                }
            }
            catch
            {
                return default(T);
            }
        }

        /// <summary>
        /// 把对象序列化成字节数组。
        /// </summary>
        /// <param name="obj">要序列化的对象。</param>
        /// <returns></returns>
        public static byte[] ToBytes(object obj)
        {
            try
            {
                using (MemoryStream ms = new MemoryStream())
                {
                    IFormatter formatter = new BinaryFormatter();
                    formatter.Serialize(ms, obj);

                    return ms.GetBuffer();
                }
            }
            catch
            {
                return new byte[0];
            }
        }

        /// <summary>
        /// 把对象序列化成Json字符串。
        /// </summary>
        /// <param name="obj">要序列化的对象。</param>
        /// <returns></returns>
        public static string ToJson(object obj)
        {
            try
            {
                return JsonConvert.SerializeObject(obj); ;
            }
            catch
            {
                return "";
            }
        }


        /// <summary>
        /// 把对象序列化成Xml字符串。
        /// </summary>
        /// <param name="obj">要序列化的对象。</param>
        /// <param name="encoding">编码默认为UTF-8。</param>
        /// <returns></returns>
        public static string ToXmlString(object obj, Encoding encoding = null)
        {
            Type type = obj.GetType();
            if (encoding == null)
            {
                encoding = Encoding.UTF8;
            }

            try
            {
                var xmlWriterSettings = new XmlWriterSettings
                {
                    Indent = true,
                    OmitXmlDeclaration = true // 设置不包含XML声明头
                };

                using (var stringWriter = new StringWriter())
                using (var xmlWriter = XmlWriter.Create(stringWriter, xmlWriterSettings))
                {
                    var serializer = new XmlSerializer(type);
                    serializer.Serialize(xmlWriter, obj);

                    return stringWriter.ToString();
                }
            }
            catch
            {
                return "";
            }
        }
    }


    public static class TransTool<TIn, TOut>
    {
        private static readonly Func<TIn, TOut> cache = GetFunc();

        private static Func<TIn, TOut> GetFunc()
        {
            ParameterExpression parameterExpression = Expression.Parameter(typeof(TIn), "p");
            List<MemberBinding> memberBindingList = new List<MemberBinding>();

            foreach (var item in typeof(TOut).GetProperties())
            {
                if (!item.CanWrite)
                    continue;

                MemberExpression property = Expression.Property(parameterExpression, typeof(TIn).GetProperty(item.Name));
                MemberBinding memberBinding = Expression.Bind(item, property);
                memberBindingList.Add(memberBinding);
            }

            MemberInitExpression memberInitExpression = Expression.MemberInit(Expression.New(typeof(TOut)), memberBindingList.ToArray());
            Expression<Func<TIn, TOut>> lambda = Expression.Lambda<Func<TIn, TOut>>(memberInitExpression, new ParameterExpression[] { parameterExpression });

            return lambda.Compile();
        }

        public static TOut Trans(TIn tIn)
        {
            return cache(tIn);
        }
    }
}
