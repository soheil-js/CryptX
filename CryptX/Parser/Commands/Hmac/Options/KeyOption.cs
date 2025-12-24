using System;
using System.Collections.Generic;
using System.CommandLine;
using System.Text;

namespace CryptX.Parser.Commands.Hmac.Options
{
    internal class KeyOption : Option<string>
    {
        public KeyOption() : base("--key", "-k")
        {
            Required = true;
            Description = "Secret key used for HMAC computation";
        }
    }
}
