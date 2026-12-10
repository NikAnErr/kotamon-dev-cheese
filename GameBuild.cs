using System;
using System.IO;
using System.Security.Cryptography;

namespace KotamonDevCheat
{
    internal static class GameBuild
    {
        internal const string SteamBuildId = "26931535";
        internal const string InteropAssemblyHash = "c6e5d2df973b99020e6f559710cfe7f2";
        internal const string GameAssemblySha256 = "F3486850695DDD4BD745A569B6BCA2474A5DB10CF61883AE72D0C85A3F49EF22";
        internal const string MetadataSha256 = "0E426FEA6D9E9D692BC3AE68D5D7CE7794AC05BEF9AA86F92BC971C01239B04B";

        internal static void EnsureSupported(string root)
        {
            var native = Path.Combine(root, "GameAssembly.dll");
            var metadata = Path.Combine(root, "Kotamon_Data", "il2cpp_data", "Metadata", "global-metadata.dat");
            if (!Matches(native, GameAssemblySha256) || !Matches(metadata, MetadataSha256))
                throw new InvalidOperationException("Эта версия KOTAMON не поддерживается. Программа рассчитана на Steam build " +
                    SteamBuildId + ". Обновите программу под установленную игру.");
        }

        private static bool Matches(string path, string expected)
        {
            if (!File.Exists(path))
                return false;

            using (var stream = File.OpenRead(path))
            using (var hash = SHA256.Create())
                return string.Equals(BitConverter.ToString(hash.ComputeHash(stream)).Replace("-", string.Empty),
                    expected, StringComparison.OrdinalIgnoreCase);
        }
    }
}
