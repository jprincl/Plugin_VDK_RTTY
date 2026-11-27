namespace SDRSharp.RTTY
{
    public class ITA2Decoder
    {
        public const int NoCharacter = -1;

        private const int CodeSpace = 0x04; // ITU-T S.1, space
        private const int CodeFigures = 0x1B; // ITU-T S.1, figure shift
        private const int CodeLetters = 0x1F; // ITU-T S.1, letter shift

        // ITU-T S.1 (ITA2), code = first data bit in bit 0; '\0' = no printable character.
        private static readonly char[] Letters =
        {
            '\0', 'E', '\n', 'A', ' ', 'S', 'I', 'U',
            '\r', 'D', 'R', 'J', 'N', 'F', 'C', 'K',
            'T', 'Z', 'L', 'W', 'H', 'Y', 'P', 'Q',
            'O', 'B', 'G', '\0', 'M', 'X', 'V', '\0'
        };

        // ITU-T S.1 (ITA2) figures; WRU (D) and BELL (J) print nothing; the national positions F, G, H take the
        // common US-TTY characters.
        private static readonly char[] Figures =
        {
            '\0', '3', '\n', '-', ' ', '\'', '8', '7',
            '\r', '\0', '4', '\0', ',', '!', ':', '(',
            '5', '+', ')', '2', '#', '6', '0', '1',
            '9', '?', '&', '\0', '.', '/', '=', '\0'
        };

        private bool _figures;
        private bool _unshiftOnSpace;

        public bool UnshiftOnSpace
        {
            get { return _unshiftOnSpace; }
            set
            {
                _unshiftOnSpace = value;
            }
        }

        public void Reset()
        {
            _figures = false;
        }

        // code: 5-bit ITA2 combination. Returns the character, or NoCharacter for a shift or an unprintable code.
        public int Decode(int code)
        {
            code &= 0x1F;

            if (code == CodeFigures)
            {
                _figures = true;
                return NoCharacter;
            }
            if (code == CodeLetters)
            {
                _figures = false;
                return NoCharacter;
            }

            var c = _figures ? Figures[code] : Letters[code];

            if (code == CodeSpace && _unshiftOnSpace)
            {
                _figures = false;
            }

            if (c == '\0')
            {
                return NoCharacter;
            }
            return c;
        }
    }
}
