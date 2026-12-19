namespace SimklNET.SourceGeneration.Common
{
    internal static class HashHelpers
    {
        internal static int Combine(int hash1, int hash2)
        {
            // The algorithm of System.Numerics.Hashing.HashHelpers.Combine, which is internal in .NET: rotates the first hash 5 bits to the left.
            // System.HashCode is not available in netstandard2.0, the target of source generators.
            uint rotateLeft = ((uint)hash1 << 5) | ((uint)hash1 >> 27);
            return ((int)rotateLeft + hash1) ^ hash2;
        }
    }
}
