using System.Security.Cryptography;
using System.Text;
using EOP.BuildingBlocks.Microsoft;
using Microsoft.Extensions.Options;

namespace EOP.Infrastructure.Microsoft.Security;

internal sealed class MicrosoftTokenEncryptionService : IMicrosoftTokenEncryptionService
{
    private readonly byte[] _key;

    public MicrosoftTokenEncryptionService(IOptions<Microsoft365Options> options)
    {
        var keyMaterial = options.Value.TokenEncryptionKey;
        if (string.IsNullOrWhiteSpace(keyMaterial))
            keyMaterial = "eop-microsoft-token-encryption-dev-key!";
        _key = SHA256.HashData(Encoding.UTF8.GetBytes(keyMaterial));
    }

    public string Encrypt(string plainText)
    {
        var nonce = RandomNumberGenerator.GetBytes(12);
        var plainBytes = Encoding.UTF8.GetBytes(plainText);
        var cipherBytes = new byte[plainBytes.Length];
        var tag = new byte[16];
        using var aes = new AesGcm(_key, 16);
        aes.Encrypt(nonce, plainBytes, cipherBytes, tag);
        var combined = new byte[nonce.Length + tag.Length + cipherBytes.Length];
        Buffer.BlockCopy(nonce, 0, combined, 0, nonce.Length);
        Buffer.BlockCopy(tag, 0, combined, nonce.Length, tag.Length);
        Buffer.BlockCopy(cipherBytes, 0, combined, nonce.Length + tag.Length, cipherBytes.Length);
        return Convert.ToBase64String(combined);
    }

    public string Decrypt(string cipherText)
    {
        var combined = Convert.FromBase64String(cipherText);
        var nonce = combined[..12];
        var tag = combined[12..28];
        var cipherBytes = combined[28..];
        var plainBytes = new byte[cipherBytes.Length];
        using var aes = new AesGcm(_key, 16);
        aes.Decrypt(nonce, cipherBytes, tag, plainBytes);
        return Encoding.UTF8.GetString(plainBytes);
    }
}
