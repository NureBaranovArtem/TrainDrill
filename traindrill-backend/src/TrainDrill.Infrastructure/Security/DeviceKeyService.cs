using System.Buffers.Text;
using System.Security.Cryptography;
using System.Text;
using TrainDrill.Application.Abstractions;

namespace TrainDrill.Infrastructure.Security;

internal sealed class DeviceKeyService : IDeviceKeyService
{
    public string Generate()
    {
        return Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(32));
    }

    // The key is 256 random bits, so a fast unsalted hash is enough and allows lookup by hash.
    public string Hash(string deviceKey)
    {
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(deviceKey)));
    }
}
