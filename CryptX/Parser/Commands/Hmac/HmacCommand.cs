using System.CommandLine;
using CryptX.Parser.Commands.Hmac.Commands;

namespace CryptX.Parser.Commands.Hmac
{
    internal class HmacCommand : Command
    {
        public HmacCommand() : base("hmac", "Compute keyed-hash message authentication code (HMAC) for input data")
        {
            Add(new Md2Command());
            Add(new Md4Command());
            Add(new Md5Command());
            Add(new Sha1Command());
            Add(new Sha224Command());
            Add(new Sha256Command());
            Add(new Sha384Command());
            Add(new Sha512Command());
            Add(new Sha512_224Command());
            Add(new Sha512_256Command());
            Add(new Ripemd128Command());
            Add(new Ripemd160Command());
            Add(new Ripemd256Command());
            Add(new Ripemd320Command());
            Add(new TigerCommand());
            Add(new Gost3411Command());
            Add(new WhirlpoolCommand());
            Add(new Sm3Command());
            Add(new Sha3_224Command());
            Add(new Sha3_256Command());
            Add(new Sha3_384Command());
            Add(new Sha3_512Command());
            Add(new Shake128Command());
            Add(new Shake256Command());
            Add(new Keccak224Command());
            Add(new Keccak256Command());
            Add(new Keccak288Command());
            Add(new Keccak384Command());
            Add(new Keccak512Command());
            Add(new Blake2b_160Command());
            Add(new Blake2b_256Command());
            Add(new Blake2b_384Command());
            Add(new Blake2b_512Command());
            Add(new Blake2s_128Command());
            Add(new Blake2s_160Command());
            Add(new Blake2s_224Command());
            Add(new Blake2s_256Command());
            Add(new Blake3_256Command());
            Add(new Gost3411_2012_256Command());
            Add(new Gost3411_2012_512Command());
            Add(new Dstu7564_256Command());
            Add(new Dstu7564_384Command());
            Add(new Dstu7564_512Command());
        }
    }
}
