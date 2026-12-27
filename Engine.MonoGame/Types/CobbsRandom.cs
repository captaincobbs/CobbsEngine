using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using System.Threading;

using Engine.Core.Exceptions;
using Engine.MonoGame.Types.Shape;

using Microsoft.Xna.Framework;

namespace Engine.MonoGame.Types
{
    // TODO: Make serializable, so you can maintain seed + state?
    // TODO: Make thread safe
    public sealed class CobbsRandom : Random
    {
        private readonly Lock _lock = new();
        private readonly PCG32 _random;


        private readonly ulong _seed;
        private readonly ulong _stream;

        [JsonIgnore]
        public ulong Seed => _seed;

        private ulong State => _random.State;

        public RandomState Snapshot
        {
            get
            {
                lock (_lock)
                {
                    return new(Seed, _stream, State);
                }
            }
        }

        public CobbsRandom(ulong seed, ulong stream = 0)
        {
            _seed = seed;
            _stream = stream;
            ArgumentOutOfRangeException.ThrowIfGreaterThan(stream, ulong.MaxValue >> 1);
            _random = new(seed, stream);
        }

        [JsonConstructor]
        private CobbsRandom(RandomState snapshot)
        {
            ArgumentNullException.ThrowIfNull(snapshot);
            ArgumentOutOfRangeException.ThrowIfGreaterThan(snapshot.Stream, ulong.MaxValue >> 1);
            _seed = snapshot.Seed;
            _stream = snapshot.Stream;
            _random = PCG32.Restore(snapshot.State, (_stream << 1) | 1UL);
        }

        public RandomState GetState() => Snapshot;

        public static CobbsRandom FromState(RandomState state)
        {
            return new(state);
        }

        public override int Next() => Next(int.MaxValue);

        public override int Next(int maxValue)
        {
            lock (_lock)
            {
                return _random.Next(maxValue);
            }
        }

        public override int Next(int minValue, int maxValue)
        {
            lock (_lock)
            {
                return _random.Next(minValue, maxValue);
            }
        }

        public override long NextInt64() => NextInt64(long.MaxValue);

        public override long NextInt64(long maxValue)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(maxValue);
            return NextInt64(0, maxValue);
        }

        public override long NextInt64(long minValue, long maxValue) => GetRange(minValue, maxValue);

        public override float NextSingle()
        {
            lock (_lock)
            {
                return _random.NextFloat();
            }
        }

        public override double NextDouble()
        {
            lock (_lock)
            {
                return _random.NextDouble();
            }
        }

        protected override double Sample() => NextDouble();

        public override void NextBytes(byte[] buffer)
        {
            ArgumentNullException.ThrowIfNull(buffer);
            NextBytes(buffer.AsSpan());
        }

        public override void NextBytes(Span<byte> buffer)
        {
            lock (_lock)
            {
                while (buffer.Length >= sizeof(uint))
                {
                    BinaryPrimitives.WriteUInt32LittleEndian(buffer, _random.NextUInt());
                    buffer = buffer[sizeof(uint)..];
                }

                if (!buffer.IsEmpty)
                {
                    uint value = _random.NextUInt();
                    for (int index = 0; index < buffer.Length; index++)
                    {
                        buffer[index] = (byte)(value & byte.MaxValue);
                        value >>= 8;
                    }
                }
            }
        }

        /// <summary>Returns a random unsigned integer</summary>
        public uint NextUInt()
        {
            lock (_lock)
            {
                return _random.NextUInt();
            }
        }

        /// <summary>Returns a random unsigned integer between [0, max)</summary>
        /// <param name="max">Exclusive maximum</param>
        /// <exception cref="ArgumentOutOfRangeException">If max is zero</exception>
        public uint NextUInt(uint max)
        {
            ArgumentOutOfRangeException.ThrowIfZero(max, nameof(max));

            return (uint)NextULong(max);
        }

        /// <summary>Returns a random unsigned integer between [min, max)</summary>
        /// <param name="min">Inclusive minimum</param>
        /// <param name="max">Exclusive maximum</param>
        /// <exception cref="ArgumentOutOfRangeException">If min is greater than max</exception>
        public uint GetRange(uint min, uint max)
        {
            ArgumentOutOfRangeException.ThrowIfGreaterThan(min, max);

            if (min == max)
            {
                return min;
            }

            return min + NextUInt(max - min);
        }

        /// <summary>Returns a random positive integer</summary>
        public int NextInt()
        {
            lock (_lock)
            {
                return _random.Next();
            }
        }

        /// <summary>Returns a random positive integer between [0, max)</summary>
        /// <param name="max">Exclusive maximum</param>
        /// <exception cref="ArgumentOutOfRangeException">If max is zero or negative</exception>
        public int NextInt(int max)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(max, nameof(max));

            lock (_lock)
            {
                return _random.Next(max);
            }
        }

        /// <summary>Returns a random integer between [min, max)</summary>
        /// <param name="min">Inclusive minimum</param>
        /// <param name="max">Exclusive maximum</param>
        /// <exception cref="ArgumentOutOfRangeException">If min is greater than max</exception>
        public int GetRange(int min, int max)
        {
            ArgumentOutOfRangeException.ThrowIfGreaterThan(min, max);

            if (min == max)
            {
                return min;
            }

            lock (_lock)
            {
                return _random.Next(min, max);
            }
        }

        /// <summary>Returns a random positive long</summary>
        public long NextLong()
        {
            return (long)NextULong(1UL << 63);
        }

        /// <summary>Returns a random positive long between [0, max)</summary>
        /// <param name="max">Exclusive maximum</param>
        /// <exception cref="ArgumentOutOfRangeException">If max is negative or zero</exception>
        public long NextLong(long max)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(max, nameof(max));

            return (long)NextULong((ulong)max);
        }

        /// <summary>Returns a random long between [min, max)</summary>
        /// <param name="min">Inclusive minimum</param>
        /// <param name="max">Exclusive maximum</param>
        /// <exception cref="ArgumentOutOfRangeException">If min is greater than max</exception>
        public long GetRange(long min, long max)
        {
            ArgumentOutOfRangeException.ThrowIfGreaterThan(min, max);

            if (min == max)
            {
                return min;
            }

            // Flip the sign bit to max signed ordering to unsigned ordering
            const ulong signBit = 1UL << 63;

            ulong lower = unchecked((ulong)min) ^ signBit;
            ulong upper = unchecked((ulong)max) ^ signBit;

            ulong result = lower + NextULong(upper - lower);

            return unchecked((long)(result ^ signBit));
        }

        /// <summary>Returns a random unsigned long</summary>
        public ulong NextULong()
        {
            lock (_lock)
            {
                return _random.NextULong();
            }
        }

        /// <summary>Returns a random positive long between [0, max)</summary>
        /// <param name="max">Exclusive maximum</param>
        /// <exception cref="ArgumentOutOfRangeException">If max is zero</exception>
        public ulong NextULong(ulong max)
        {
            ArgumentOutOfRangeException.ThrowIfZero(max, nameof(max));
            lock (_lock)
            {
                return _random.NextULong(max);
            }
        }

        /// <summary>Returns a random unsigned long between [min, max)</summary>
        /// <param name="min">Inclusive minimum</param>
        /// <param name="max">Exclusive maximum</param>
        /// <exception cref="ArgumentOutOfRangeException">If min is greater than max</exception>
        public ulong GetRange(ulong min, ulong max)
        {
            ArgumentOutOfRangeException.ThrowIfGreaterThan(min, max);

            if (min == max)
            {
                return min;
            }

            return min + NextULong(max - min);
        }

        /// <summary>Returns a random float between 0 and max, max is 1 by default</summary>
        /// <param name="max">Exclusive maximum</param>
        public float NextFloat(float max = 1.0f)
        {
            lock (_lock)
            {
                return _random.NextFloat() * max;
            }
        }

        /// <summary>Returns the same float, but randomly positive or negative</summary>
        public float RandomSign(float number)
        {
            lock (_lock)
            {
                return _random.NextBool() ? -number : number;
            }
        }

        /// <summary>Returns a random float between [min, max)</summary>
        /// <param name="min">Inclusive minimum</param>
        /// <param name="max">Exclusive maximum</param>
        /// <exception cref="ArgumentOutOfRangeException">If min is greater than max</exception>
        public float GetRange(float min, float max)
        {
            ArgumentOutOfRangeException.ThrowIfGreaterThan(min, max);

            if (float.IsNaN(min) || float.IsNaN(max))
            {
                throw new ArgumentException("Bounds cannot be NaN.");
            }

            if (min == max)
            {
                return min;
            }

            lock (_lock)
            {
                return min + (_random.NextFloat() * (max - min));
            }
        }

        /// <summary>Returns a random double scaled by max</summary>
        /// <param name="max">Exclusive maximum</param>
        public double NextDouble(double max) => NextDouble() * max;

        /// <summary>Returns the same double, but randomly positive or negative</summary>
        public double RandomSign(double number)
        {
            lock (_lock)
            {
                return _random.NextBool() ? -number : number;
            }
        }

        /// <summary>Returns a random double within the specified range</summary>
        /// <param name="min">Inclusive minimum</param>
        /// <param name="max">Exclusive maximum</param>
        /// <exception cref="ArgumentOutOfRangeException">If min is greater than max</exception>
        public double GetRange(double min, double max)
        {
            ArgumentOutOfRangeException.ThrowIfGreaterThan(min, max);

            if (double.IsNaN(min) || double.IsNaN(max))
            {
                throw new ArgumentException("Bounds cannot be NaN.");
            }

            if (min == max)
            {
                return min;
            }

            return min + (NextDouble() * (max - min));
        }


        /// <summary>Returns a random decimal between 0 and max, max is 1 by default</summary>
        /// <param name="max">Exclusive maximum</param>
        public decimal NextDecimal(decimal max = 1.0m)
        {
            lock (_lock)
            {
                ulong bits = ((ulong)(uint)_random.Next() << 22) | ((uint)_random.Next() & 0x3FFFFFu);
                return (decimal)bits / 9007199254740992.0m * max;
            }
        }

        /// <summary>Returns the same decimal, but randomly positive or negative</summary>
        public decimal RandomSign(decimal number)
        {
            lock (_lock)
            {
                return _random.NextBool() ? -number : number;
            }
        }

        /// <summary>Returns a random decimal within the specified range</summary>
        /// <param name="min">Inclusive minimum</param>
        /// <param name="max">Exclusive maximum</param>
        /// <exception cref="ArgumentOutOfRangeException">If min is greater than max</exception>
        public decimal GetRange(decimal min, decimal max)
        {
            ArgumentOutOfRangeException.ThrowIfGreaterThan(min, max);

            if (min == max)
            {
                return min;
            }

            return min + (NextDecimal() * (max - min));
        }

        /// <summary>Generate a random bool</summary>
        public bool NextBool()
        {
            lock (_lock)
            {
                return _random.NextBool();
            }
        }

        /// <summary>Chooses a random element from the list</summary>
        /// <typeparam name="T">The type of elements in the list</typeparam>
        /// <param name="list">The list to choose from</param>
        /// <exception cref="ArgumentEmptyException">If the list is empty</exception>
        /// <returns>The chosen element</returns>
        public T Pick<T>(IList<T> list)
        {
            ArgumentEmptyException.ThrowIfNullOrEmpty(list, nameof(list));

            lock (_lock)
            {
                return list[_random.Next(list.Count)];
            }
        }

        /// <summary>Chooses a specified number of random elements from the list</summary>
        /// <typeparam name="T">The type of elements in the list</typeparam>
        /// <param name="list">The list to choose from</param>
        /// <param name="count">The number of elements to choose</param>
        /// <param name="duplicates">Whether to allow choosing duplicate elements</param>
        /// <returns>A list of the chosen random elements</returns>
        /// <exception cref="ArgumentOutOfRangeException">Throws if count is negative</exception>
        /// <exception cref="ArgumentNullException">Throws if the list is null</exception>
        public List<T> Choose<T>(IReadOnlyList<T> list, int count = 1, bool duplicates = true)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(count, nameof(count));
            ArgumentNullException.ThrowIfNull(list, nameof(list));

            if (count == 0)
            {
                return [];
            }

            ArgumentEmptyException.ThrowIfEmpty(list, nameof(list));

            if (!duplicates && count > list.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(count), "Cannot choose more unique elements than are available in the list.");
            }

            lock (_lock)
            {
                List<T> result = new(count);
                if (duplicates)
                {
                    for (int i = 0; i < count; i++)
                    {
                        result.Add(list[_random.Next(list.Count)]);
                    }

                    return result;
                }

                T[] pool = new T[list.Count];

                for (int i = 0; i < list.Count; i++)
                {
                    pool[i] = list[i];
                }

                for (int i = 0; i < count; i++)
                {
                    int j = _random.Next(i, pool.Length);
                    (pool[i], pool[j]) = (pool[j], pool[i]);
                    result.Add(pool[i]);
                }

                return result;
            }
        }

        /// <summary>Performs an in-place shuffle of elements in the list.</summary>
        /// <exception cref="ArgumentNullException">If the list is null</exception>
        public void Shuffle<T>(IList<T> list)
        {
            ArgumentNullException.ThrowIfNull(list);

            lock (_lock)
            {
                int n = list.Count;
                while (n > 1)
                {
                    n--;
                    int k = _random.Next(n + 1);
                    (list[n], list[k]) = (list[k], list[n]);
                }
            }
        }

        public Vector2 PointInside(IShape shape)
        {
            ArgumentNullException.ThrowIfNull(shape);
            ArgumentEmptyException.ThrowIfNullOrEmpty(shape.Points);
            ArgumentOutOfRangeException.ThrowIfLessThan(shape.Points.Count, 3, nameof(shape));

            Rectangle bounds = shape.Bounds;
            if (bounds.Width <= 0 || bounds.Height <= 0)
            {
                throw new ArgumentException("Shape bounds must have positive width and height.", nameof(shape));
            }

            Vector2 point;

            do
            {
                point = new()
                {
                    X = (NextSingle() * (bounds.Right - bounds.Left)) + bounds.Left,
                    Y = (NextSingle() * (bounds.Bottom - bounds.Top)) + bounds.Top,
                };
            } while (!shape.Contains(point));

            return point;
        }

        public Vector2 PointOnEdge(IShape shape)
        {
            ArgumentNullException.ThrowIfNull(shape);
            ArgumentEmptyException.ThrowIfNullOrEmpty(shape.Points);
            ArgumentOutOfRangeException.ThrowIfLessThan(shape.Points.Count, 3, nameof(shape));

            IReadOnlyList<Vector2> points = shape.Points;

            // Get perimeter
            float perimeter = 0f;
            for (int i = 0; i < points.Count; i++)
            {
                int next = (i + 1) % points.Count;
                perimeter += Vector2.Distance(points[i], points[next]);
            }

            if (perimeter <= 0f || float.IsNaN(perimeter))
            {
                throw new ArgumentException("Shape has no valid perimeter.", nameof(shape));
            }

            // Pick random distance along perimiter
            float distance = NextSingle() * perimeter;

            // Find edge containing that distance
            for (int i = 0; i < points.Count; i++)
            {
                int next = (i + 1) % points.Count;

                Vector2 a = points[i];
                Vector2 b = points[next];
                float length = Vector2.Distance(a, b);

                if (distance <= length)
                {
                    float t = distance / length;
                    return Vector2.Lerp(a, b, t);
                }

                distance -= length;
            }

            return points[0];
        }

        /// <summary>Returns a random value of an <see cref="Enum"/> type</summary>
        public T RandomEnum<T>() where T : Enum
        {
            Array values = Enum.GetValues(typeof(T));
            return (T)values.GetValue(NextInt(values.Length));
        }

        sealed class PCG32
        {
            private const ulong MULTIPLIER = 6364136223846793005UL;

            public ulong State { get; private set; }
            public ulong Increment { get; init; }

            public PCG32(ulong seed, ulong stream = 0)
            {
                State = 0;
                Increment = (stream << 1) | 1;

                NextUInt();
                State = unchecked(State + seed);
                NextUInt();
            }
            private PCG32(ulong state, ulong increment, bool _)
            {
                State = state;
                Increment = increment;
            }

            public int Next() => Next(int.MaxValue);

            public int Next(int maxValue)
            {
                ArgumentOutOfRangeException.ThrowIfNegative(maxValue);
                return Next(0, maxValue);
            }

            public int Next(int minValue, int maxValue)
            {
                ArgumentOutOfRangeException.ThrowIfGreaterThan(minValue, maxValue);
                if (minValue == maxValue)
                {
                    return minValue;
                }

                uint range = (uint)((long)maxValue - minValue);
                uint threshold = unchecked(0u - range) % range;
                uint value;
                do
                {
                    value = NextUInt();
                }
                while (value < threshold);

                return (int)(minValue + (long)(value % range));
            }

            public ulong NextULong(ulong maxValue)
            {
                ulong threshold = unchecked(0UL - maxValue) % maxValue;
                ulong value;
                do
                {
                    value = NextULong();
                }
                while (value < threshold);

                return value % maxValue;
            }

            public uint NextUInt()
            {
                ulong oldState = State;
                State = unchecked(oldState * MULTIPLIER + Increment);
                uint xorShifted = unchecked((uint)(((oldState >> 18) ^ oldState) >> 27));
                int rotation = (int)(oldState >> 59);
                return System.Numerics.BitOperations.RotateRight(xorShifted, rotation);
            }

            public ulong NextULong()
            {
                return ((ulong)NextUInt() << 32) | NextUInt();
            }

            public bool NextBool()
            {
                return (NextUInt() & 1) != 0;
            }

            public float NextFloat()
            {
                return (NextUInt() >> 8) * (1.0f / (1u << 24));
            }

            public double NextDouble()
            {
                ulong bits = ((ulong)(NextUInt() >> 5) << 26) | (NextUInt() >> 6);
                return bits * (1.0 / (1UL << 53));
            }

            public static PCG32 Restore(ulong state, ulong increment)
            {
                if ((increment & 1) == 0)
                {
                    throw new ArgumentException("PCG increment must be odd.", nameof(increment));
                }

                return new(state: state, increment: increment, true);
            }
        }

        public sealed record RandomState(ulong Seed, ulong Stream, ulong State);
    }
}