using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>A season or episode number, or a range of them, like the seasons <c>9</c> to <c>11</c>.</summary>
    /// <remarks>Simkl writes a single number as a number, like <c>12</c>, and a range as an array of its first and last number, like <c>[9, 11]</c>.</remarks>
    [JsonConverter(typeof(SimklNumberRangeJsonConverter))]
    public record class SimklNumberRange
    {
        /// <summary>Initializes a new instance of the <see cref="SimklNumberRange" /> class.</summary>
        public SimklNumberRange()
        {
        }

        /// <summary>Initializes a new instance of the <see cref="SimklNumberRange" /> class with a single number.</summary>
        /// <param name="number">The number.</param>
        public SimklNumberRange(uint number) : this(number, number)
        {
        }

        /// <summary>Initializes a new instance of the <see cref="SimklNumberRange" /> class with a range.</summary>
        /// <param name="first">The first number.</param>
        /// <param name="last">The last number.</param>
        public SimklNumberRange(uint first, uint last)
        {
            First = first;
            Last = last;
        }

        /// <summary>The first number.</summary>
        public uint First { get; set; }

        /// <summary>The last number. The same as <see cref="First" /> for a single number.</summary>
        public uint Last { get; set; }

        /// <summary>Whether the range has only one number.</summary>
        [JsonIgnore]
        public bool IsSingleNumber => First == Last;

        /// <summary>Returns whether the range includes a number.</summary>
        /// <param name="number">The number.</param>
        /// <returns><see langword="true" />, if <paramref name="number" /> is between <see cref="First" /> and <see cref="Last" />.</returns>
        public bool Contains(uint number) => number >= First && number <= Last;
    }
}
