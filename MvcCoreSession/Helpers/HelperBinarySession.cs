using System.Net.NetworkInformation;
using System.Runtime.Serialization.Formatters.Binary;

namespace MvcCoreSession.Helpers
{
    public class HelperBinarySession
    {
        //VAMOS A CREAR LOS METODOS DE TIPO static
        //PORQUE PARA CONVERTIR NO VOY A UTILIZAR NADA DE ESTA CLASE
        //SOLO LA FUNCIONALIDAD
        public static byte[] ObjectToByte(Object objeto)
        {
            BinaryFormatter formatter =
                new BinaryFormatter();
            using (MemoryStream stream = new MemoryStream())
            {
                formatter.Serialize(stream, objeto);
                return stream.ToArray();
            } 
        }

        public static Object ByteToObject(byte[] data)
        {
            BinaryFormatter formatter =
               new BinaryFormatter();
            using (MemoryStream stream = new MemoryStream())
            {
                stream.Write(data, 0 , data.Length);
                stream.Seek(0, SeekOrigin.Begin);
                Object objeto = (Object)formatter.Deserialize(stream);
                return objeto;
            }
        }
    }
}
