using System;

namespace NOEMA.Core
{
    /// <summary>可复现的随机源。</summary>
    public interface IRandomSource
    {
        /// <summary>返回零到上限之间的整数，不含上限。</summary>
        int Next(int limit);
    }

    /// <summary>使用固定的 32 位混合算法，状态可用于继续序列。</summary>
    public sealed class SeedStream : IRandomSource
    {
        /// <summary>下一次抽取前的状态。</summary>
        public uint State { get; private set; }

        /// <summary>从种子或先前保存的状态开始。</summary>
        public SeedStream(uint seed) => State = seed;

        /// <inheritdoc/>
        public int Next(int limit)
        {
            if (limit <= 0) throw new ArgumentOutOfRangeException(nameof(limit));
            uint bound = (uint)limit;
            uint threshold = unchecked(0u - bound) % bound;
            unchecked
            {
                while (true)
                {
                    uint x = State += 0x9e3779b9u;
                    x = (x ^ (x >> 16)) * 0x85ebca6bu;
                    x = (x ^ (x >> 13)) * 0xc2b2ae35u;
                    x ^= x >> 16;
                    if (x >= threshold) return (int)(x % bound);
                }
            }
        }
    }
}
