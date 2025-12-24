using System.Text;

namespace CryptX
{
    internal static class DataConverter
    {
        public static byte[] GetInput(string data, string format)
        {
            byte[] result = format.ToLower() switch
            {
                "hex" => Convert.FromHexString(data),
                "base64" => Convert.FromBase64String(data),
                "plain" => Encoding.UTF8.GetBytes(data),
                _ => throw new Exception("Invalid input format. Supported: plain, hex, base64.")
            };
            return result;
        }

        public static string GetOutput(byte[] data, string format)
        {
            string result = format.ToLower() switch
            {
                "hex" => Convert.ToHexString(data).ToLowerInvariant(),
                "base64" => Convert.ToBase64String(data),
                _ => throw new Exception("Invalid output format. Supported: hex, base64.")
            };
            return result;
        }
    }
}
