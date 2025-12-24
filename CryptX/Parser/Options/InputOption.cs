using System.CommandLine;

namespace CryptX.Parser.Options
{
    internal class InputOption : Option<string>
    {
        public InputOption() : base("--input", "-i")
        {
            Description = "Specify input format: plain, hex, base64";
        }
    }
}
