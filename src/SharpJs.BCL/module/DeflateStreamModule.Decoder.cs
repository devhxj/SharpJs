namespace SharpJs.BCL;

internal static partial class DeflateStreamModule
{
    private static InvalidDataException InvalidBlock() => new InvalidDataException("Invalid DEFLATE block.");

    /// <summary>RFC 1951 §3.2.2 的规范 Huffman 码。按长度和符号顺序保存非零项，避免按最大码长分配查找表。</summary>
    private sealed class Codes
    {
        private readonly int[] _counts = new int[16];
        private readonly int[] _symbols;
        private readonly int _max;

        internal Codes(int[] lengths, int start, int count, bool alphabet)
        {
            _symbols = new int[count];
            for (int i = 0; i < count; i++)
            {
                int length = lengths[start + i];
                if (length > 0) _counts[length]++;
                if (length > _max) _max = length;
            }
            // 过度订阅会让短码遮住长码。只有一个符号的树可用一位码，空距离树只允许纯字面量块。
            int available = 1;
            var offsets = new int[16];
            for (int bits = 1; bits <= _max; bits++)
            {
                available = available * 2 - _counts[bits];
                if (available < 0) throw InvalidBlock();
                offsets[bits] = offsets[bits - 1] + _counts[bits - 1];
            }
            if (available > 0 && _max != 0 && (alphabet || _max > 1)) throw InvalidBlock();
            for (int i = 0; i < count; i++)
            {
                int length = lengths[start + i];
                if (length > 0) _symbols[offsets[length]++] = i;
            }
        }

        internal int Decode(Decoder input)
        {
            int code = 0, first = 0, offset = 0;
            for (int bits = 1; bits <= _max; bits++)
            {
                // 字节从低位开始消费，但单个 Huffman 码按最高位优先解读。
                code = (code << 1) | input.Bits(1);
                int count = _counts[bits];
                if (code - first < count) return _symbols[offset + code - first];
                offset += count;
                first = (first + count) << 1;
            }
            throw InvalidBlock();
        }

        // 空长度字母表没有终止符。zlib 等到本块的全部长度位可用才报告缺少终止符，
        // 此前的 EOF 仍由严格校验开关决定。空距离表若实际读到匹配则直接报错。
        internal int DecodeLength(Decoder input)
        {
            if (_max != 0) return Decode(input);
            input.Bits(1);
            return 0;
        }
    }

    private sealed class Decoder(Stream source)
    {
        private readonly byte[] _input = new byte[BufferSize];
        private readonly byte[] _window = new byte[WindowSize];
        private int _offset, _end, _bits, _bitCount;
        private int _next, _history, _remaining, _distance;
        private bool _final, _finished, _eof, _started;
        private Codes? _literals, _distances;
        private static Codes? _fixedLiterals, _fixedDistances;
        private static readonly bool Strict = AppContext.TryGetSwitch("System.IO.Compression.UseStrictValidation", out var enabled) && enabled;

        internal int Bits(int count)
        {
            while (_bitCount < count)
            {
                if (_offset == _end)
                {
                    _offset = 0;
                    _end = source.Read(_input, 0, _input.Length);
                    if (_end == 0)
                    {
                        _eof = true;
                        throw new EndOfStreamException();
                    }
                    if ((uint)_end > _input.Length) throw InvalidBlock();
                    _started = true;
                }
                _bits |= _input[_offset++] << _bitCount;
                _bitCount += 8;
            }
            int result = _bits & ((1 << count) - 1);
            _bits >>>= count;
            _bitCount -= count;
            return result;
        }

        private void Fixed()
        {
            if (_fixedLiterals == null)
            {
                var lengths = new int[288];
                for (int i = 0; i < lengths.Length; i++)
                    lengths[i] = i < 144 ? 8 : i < 256 ? 9 : i < 280 ? 7 : 8;
                _fixedLiterals = new Codes(lengths, 0, 288, false);
                for (int i = 0; i < 32; i++) lengths[i] = 5;
                _fixedDistances = new Codes(lengths, 0, 32, false);
            }
            _literals = _fixedLiterals;
            _distances = _fixedDistances;
        }

        private void Dynamic()
        {
            int literals = 257 + Bits(5);
            int distances = 1 + Bits(5);
            int codes = 4 + Bits(4);
            if (literals > 286 || distances > 30) throw InvalidBlock();
            // §3.2.7 先描述长度字母表，再用它连续解出两棵树。重复项可以跨过两棵树的边界。
            int[] order = [16, 17, 18, 0, 8, 7, 9, 6, 10, 5, 11, 4, 12, 3, 13, 2, 14, 1, 15];
            var alphabet = new int[19];
            for (int i = 0; i < codes; i++) alphabet[order[i]] = Bits(3);
            var lengths = new Codes(alphabet, 0, 19, true);
            var table = new int[literals + distances];
            int index = 0;
            while (index < table.Length)
            {
                int symbol = lengths.DecodeLength(this);
                if (symbol < 16)
                {
                    table[index++] = symbol;
                    continue;
                }
                if (symbol == 16 && index == 0) throw InvalidBlock();
                int count = symbol == 16 ? 3 + Bits(2) : symbol == 17 ? 3 + Bits(3) : 11 + Bits(7);
                if (count > table.Length - index) throw InvalidBlock();
                int length = symbol == 16 ? table[index - 1] : 0;
                while (count-- > 0) table[index++] = length;
            }
            if (table[256] == 0) throw InvalidBlock();
            _literals = new Codes(table, 0, literals, false);
            _distances = new Codes(table, literals, distances, false);
        }

        private void Header()
        {
            _final = Bits(1) != 0;
            switch (Bits(2))
            {
                case 0:
                    _bits = _bitCount = 0;
                    _remaining = Bits(16);
                    if ((_remaining ^ Bits(16)) != 65535) throw InvalidBlock();
                    _distance = 0;
                    break;
                case 1: Fixed(); break;
                case 2: Dynamic(); break;
                default: throw InvalidBlock();
            }
        }

        private void Match(int symbol)
        {
            if (symbol > 285) throw InvalidBlock();
            int n = symbol - 257;
            int extra = (n >> 2) - 1;
            _remaining = n == 28 ? 258 : n < 8 ? n + 3 : 3 + ((4 + (n & 3)) << extra) + Bits(extra);
            int slot = _distances!.Decode(this);
            if (slot >= 30) throw InvalidBlock();
            extra = (slot >> 1) - 1;
            _distance = slot < 4 ? slot + 1 : 1 + ((2 + (slot & 1)) << extra) + Bits(extra);
            if (_distance > _history) throw InvalidBlock();
        }

        internal int Read(Span<byte> destination)
        {
            int written = 0;
            try
            {
                while (!_finished && written < destination.Length)
                {
                    int value;
                    if (_remaining > 0)
                    {
                        // 重叠匹配必须边读边写，例如距离为 1 时不断重复刚写入的字节。
                        value = _distance == 0 ? Bits(8) : _window[(_next - _distance) & WindowMask];
                        _remaining--;
                    }
                    else if (_literals != null)
                    {
                        value = _literals.Decode(this);
                        if (value == 256) { _literals = null; continue; }
                        if (value > 256) { Match(value); continue; }
                    }
                    else
                    {
                        if (_final) { _finished = true; break; }
                        Header();
                        continue;
                    }
                    destination[written++] = (byte)value;
                    _window[_next] = (byte)value;
                    _next = (_next + 1) & WindowMask;
                    if (_history < WindowSize) _history++;
                    // 有输出后先交还调用方，避免对短读流发起不必要的下一次阻塞读取。
                    if (_offset == _end && _bitCount == 0 && _remaining == 0) break;
                }
            }
            catch (EndOfStreamException)
            {
                // 仅处理底层 Read 返回 0 的情形。底层自己抛出的异常必须原样传递。
                if (!_eof) throw;
                if (Strict && _started) throw new InvalidDataException("The compressed data is truncated.");
                _finished = true;
            }
            if (_finished && written == 0 && _offset < _end && source.CanSeek)
            {
                source.Seek(_offset - _end, SeekOrigin.Current);
                _offset = _end;
            }
            return written;
        }
    }
}
