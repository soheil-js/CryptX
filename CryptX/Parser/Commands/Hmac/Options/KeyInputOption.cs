using System;
using System.Collections.Generic;
using System.CommandLine;
using System.Text;

namespace CryptX.Parser.Commands.Hmac.Options
{
    internal class KeyInputOption : Option<string>
    {
        public KeyInputOption() : base("--key-input", "-ki")
        {
            Description = "Specify key input format: plain, hex, or base64";
        }
    }
}
