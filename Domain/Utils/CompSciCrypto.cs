using System.Security.Cryptography;
using System.Text;

namespace CompSci.Domain;

public class CompSciCrypto
{
    private const string CryptoKey = "8*CompSciWebService1234*8";
    private const string CompSciCryptoKey = "8*CompSciWebService*8";
    
    public static string Decrypt(string? decryptString)
    {
        if (decryptString == null)
            return "";
        var aes = Aes.Create();
        aes.Mode = CipherMode.CBC;
        aes.Padding = PaddingMode.PKCS7;
        aes.KeySize = 128;
        aes.BlockSize = 128;
        var inputBuffer = Convert.FromBase64String(decryptString);
        var bytes = Encoding.UTF8.GetBytes(CryptoKey);
        var destinationArray = new byte[16];
        var length = bytes.Length;
        if (length > destinationArray.Length)
            length = destinationArray.Length;
        Array.Copy(bytes, destinationArray, length);
        aes.Key = destinationArray;
        aes.IV = destinationArray;
        return Encoding.UTF8.GetString(aes.CreateDecryptor().TransformFinalBlock(inputBuffer, 0, inputBuffer.Length));
    }
    
    public static string Encrypt(string encryptString)
    {
        var aes = Aes.Create();
        aes.Mode = CipherMode.CBC;
        aes.Padding = PaddingMode.PKCS7;
        aes.KeySize = 128;
        aes.BlockSize = 128;
        var bytes1 = Encoding.UTF8.GetBytes(CompSciCryptoKey);
        var destinationArray = new byte[16];
        var length = bytes1.Length;
        if (length > destinationArray.Length)
            length = destinationArray.Length;
        Array.Copy(bytes1, destinationArray, length);
        aes.Key = destinationArray;
        aes.IV = destinationArray;
        var encryptor = aes.CreateEncryptor();
        var bytes2 = Encoding.UTF8.GetBytes(encryptString);
        return Convert.ToBase64String(encryptor.TransformFinalBlock(bytes2, 0, bytes2.Length));
    }
}