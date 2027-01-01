namespace SharpJs.BCL;

internal static partial class DeflateStreamModule
{
    /// <summary>写入 RFC 1951 未压缩块或固定码块。每个 Write 单独选择匹配范围，Flush 通过空块对齐字节。</summary>
    /// <remarks>CompressionLevel 是压缩偏好，结果只保证可互操作，块划分和 zlib 字节流可以不同。</remarks>
    private sealed class Encoder(Stream destination, bool store)
    {
        private readonly byte[] _output = new byte[BufferSize];
        private int _count, _bits, _length;
        private int[]? _recent;
        private bool _dirty;

        private void Drain()
        {
            if (_count == 0) return;
            destination.Write(_output, 0, _count);
            _count = 0;
        }

        private void Put(int value, int count)
        {
            _bits |= value << _length;
            _length += count;
            while (_length >= 8)
            {
                _output[_count++] = (byte)_bits;
                if (_count == _output.Length) Drain();
                _length -= 8;
                _bits >>>= 8;
            }
        }

        private void Align() => Put(0, (8 - _length) & 7);

        private void Code(int code, int count)
        {
            int reversed = 0;
            for (int i = 0; i < count; i++)
            {
                reversed = (reversed << 1) | (code & 1);
                code >>= 1;
            }
            Put(reversed, count);
        }

        private void Literal(int symbol)
        {
            if (symbol < 144) Code(48 + symbol, 8);
            else if (symbol < 256) Code(400 + symbol - 144, 9);
            else if (symbol < 280) Code(symbol - 256, 7);
            else Code(192 + symbol - 280, 8);
        }

        private void Match(int length, int distance)
        {
            if (length == 258) Literal(285);
            else if (length < 11) Literal(257 + length - 3);
            else
            {
                int n = length - 3, extra = 1;
                while ((n >> extra) >= 8) extra++;
                Literal(257 + (extra << 2) + (n >> extra));
                Put(n & ((1 << extra) - 1), extra);
            }
            if (distance <= 4) Code(distance - 1, 5);
            else
            {
                int n = distance - 1, extra = 1;
                while ((n >> extra) >= 4) extra++;
                Code((extra << 1) + (n >> extra), 5);
                Put(n & ((1 << extra) - 1), extra);
            }
        }

        private void StoredHeader(int size, bool final)
        {
            Put(final ? 1 : 0, 3);
            Align();
            Put(size, 16);
            Put(size ^ 65535, 16);
        }

        internal void Write(ReadOnlySpan<byte> data)
        {
            if (data.IsEmpty) return;
            _dirty = true;
            if (store)
            {
                while (!data.IsEmpty)
                {
                    int size = data.Length > 65535 ? 65535 : data.Length;
                    StoredHeader(size, false);
                    Drain();
                    destination.Write(data.Slice(0, size));
                    data = data.Slice(size);
                }
                return;
            }

            Put(2, 3);
            var recent = _recent ??= new int[4096];
            if (data.Length >= 3) System.Array.Clear(recent);
            int pos = 0;
            while (pos < data.Length)
            {
                if (pos + 2 < data.Length)
                {
                    int hash = ((data[pos] * 251 + data[pos + 1]) * 251 + data[pos + 2]) & 4095;
                    int match = recent[hash] - 1;
                    recent[hash] = pos + 1;
                    if (match >= 0 && pos - match <= WindowSize)
                    {
                        int length = 0;
                        while (length < 258 && pos + length < data.Length &&
                            data[pos + length] == data[match + length]) length++;
                        if (length >= 3)
                        {
                            Match(length, pos - match);
                            pos += length;
                            continue;
                        }
                    }
                }
                Literal(data[pos++]);
            }
            Literal(256);
            Drain();
        }

        internal void Flush()
        {
            if (!_dirty) return;
            StoredHeader(0, false);
            Drain();
            _dirty = false;
            destination.Flush();
        }

        internal void Finish()
        {
            if (store) StoredHeader(0, true);
            else
            {
                Put(3, 3);
                Literal(256);
                Align();
            }
            Drain();
        }
    }
}
