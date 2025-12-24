using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Macs;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;

namespace CryptX
{
    internal static class HashHelper
    {
        public static string GetDigestAlgorithm(DigestAlgorithm algorithm)
        {
            switch (algorithm)
            {
                case DigestAlgorithm.MD2:
                    return "MD2";
                case DigestAlgorithm.MD4:
                    return "MD4";
                case DigestAlgorithm.MD5:
                    return "MD5";
                case DigestAlgorithm.SHA1:
                    return "SHA1";
                case DigestAlgorithm.SHA224:
                    return "SHA224";
                case DigestAlgorithm.SHA256:
                    return "SHA256";
                case DigestAlgorithm.SHA384:
                    return "SHA384";
                case DigestAlgorithm.SHA512:
                    return "SHA512";
                case DigestAlgorithm.SHA512_224:
                    return "SHA512/224";
                case DigestAlgorithm.SHA512_256:
                    return "SHA512/256";
                case DigestAlgorithm.RIPEMD128:
                    return "RIPEMD128";
                case DigestAlgorithm.RIPEMD160:
                    return "RIPEMD160";
                case DigestAlgorithm.RIPEMD256:
                    return "RIPEMD256";
                case DigestAlgorithm.RIPEMD320:
                    return "RIPEMD320";
                case DigestAlgorithm.Tiger:
                    return "Tiger";
                case DigestAlgorithm.GOST3411:
                    return "GOST3411";
                case DigestAlgorithm.WHIRLPOOL:
                    return "WHIRLPOOL";
                case DigestAlgorithm.SM3:
                    return "SM3";
                case DigestAlgorithm.SHA3_224:
                    return "SHA3-224";
                case DigestAlgorithm.SHA3_256:
                    return "SHA3-256";
                case DigestAlgorithm.SHA3_384:
                    return "SHA3-384";
                case DigestAlgorithm.SHA3_512:
                    return "SHA3-512";
                case DigestAlgorithm.SHAKE128:
                    return "SHAKE128";
                case DigestAlgorithm.SHAKE256:
                    return "SHAKE256";
                case DigestAlgorithm.KECCAK224:
                    return "KECCAK224";
                case DigestAlgorithm.KECCAK256:
                    return "KECCAK256";
                case DigestAlgorithm.KECCAK288:
                    return "KECCAK288";
                case DigestAlgorithm.KECCAK384:
                    return "KECCAK384";
                case DigestAlgorithm.KECCAK512:
                    return "KECCAK512";
                case DigestAlgorithm.BLAKE2B_160:
                    return "BLAKE2B-160";
                case DigestAlgorithm.BLAKE2B_256:
                    return "BLAKE2B-256";
                case DigestAlgorithm.BLAKE2B_384:
                    return "BLAKE2B-384";
                case DigestAlgorithm.BLAKE2B_512:
                    return "BLAKE2B-512";
                case DigestAlgorithm.BLAKE2S_128:
                    return "BLAKE2S-128";
                case DigestAlgorithm.BLAKE2S_160:
                    return "BLAKE2S-160";
                case DigestAlgorithm.BLAKE2S_224:
                    return "BLAKE2S-224";
                case DigestAlgorithm.BLAKE2S_256:
                    return "BLAKE2S-256";
                case DigestAlgorithm.GOST3411_2012_256:
                    return "GOST3411-2012-256";
                case DigestAlgorithm.GOST3411_2012_512:
                    return "GOST3411-2012-512";
                case DigestAlgorithm.DSTU7564_256:
                    return "DSTU7564-256";
                case DigestAlgorithm.DSTU7564_384:
                    return "DSTU7564-384";
                case DigestAlgorithm.DSTU7564_512:
                    return "DSTU7564-512";
                case DigestAlgorithm.BLAKE3_256:
                    return "BLAKE3-256";
                default:
                    throw new ArgumentOutOfRangeException(nameof(algorithm), $"Unsupported digest algorithm: {algorithm}");
            }
        }

        public static byte[] Digest(string digestAlgorithm, byte[] input)
        {
            if (string.IsNullOrEmpty(digestAlgorithm))
                throw new ArgumentNullException(nameof(digestAlgorithm));

            if (input == null || input.Length == 0)
                throw new ArgumentNullException(nameof(input));

            IDigest digest = DigestUtilities.GetDigest(digestAlgorithm);
            digest.BlockUpdate(input, 0, input.Length);
            return DigestUtilities.DoFinal(digest);
        }

        public static byte[] HMac(string digestAlgorithm, byte[] input, byte[] key)
        {
            if (string.IsNullOrEmpty(digestAlgorithm))
                throw new ArgumentNullException(nameof(digestAlgorithm));

            if (input == null || input.Length == 0)
                throw new ArgumentNullException(nameof(input));

            if (key == null || key.Length == 0)
                throw new ArgumentNullException(nameof(key));

            HMac hmac = new HMac(DigestUtilities.GetDigest(digestAlgorithm));
            byte[] result = new byte[hmac.GetMacSize()];
            hmac.Init(new KeyParameter(key));
            hmac.BlockUpdate(input, 0, input.Length);
            hmac.DoFinal(result, 0);
            return result;
        }
    }
}
