using System.CommandLine;

namespace CryptX.Parser.Options
{
    internal class DataOption : Option<string>
    {
        public DataOption() : base("--data", "-d")
        {
            Required = true;
            Description = "Input data to be hashed";
        }
    }
}
