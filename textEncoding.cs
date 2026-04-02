using System;
using System.Collections.Generic;
using System.Text;

namespace Ive
{
    class TELNETtextEncoding : Encoding
    {
        private static char[] table = new char[]{' ',
                                                '!',
                                                '"',
                                                '#',
                                                '$',
                                                '%',
                                                '&',
                                                '\'',
                                                '(',
                                                ')',
                                                '*',
                                                '+',
                                                ',',
                                                '-',
                                                '.',
                                                '/',
                                                '0',
                                                '1',
                                                '2',
                                                '3',
                                                '4',
                                                '5',
                                                '6',
                                                '7',
                                                '8',
                                                '9',
                                                ':',
                                                ';',
                                                '<',
                                                '=',
                                                '>',
                                                '?',
                                                '@',
                                                'A',
                                                'B',
                                                'C',
                                                'D',
                                                'E',
                                                'F',
                                                'G',
                                                'H',
                                                'I',
                                                'J',
                                                'K',
                                                'L',
                                                'M',
                                                'N',
                                                'O',
                                                'P',
                                                'Q',
                                                'R',
                                                'S',
                                                'T',
                                                'U',
                                                'V',
                                                'W',
                                                'X',
                                                'Y',
                                                'Z',
                                                '[',
                                                '\\',
                                                ']',
                                                '^',
                                                '_',
                                                '`',
                                                'a',
                                                'b',
                                                'c',
                                                'd',
                                                'e',
                                                'f',
                                                'g',
                                                'h',
                                                'i',
                                                'j',
                                                'k',
                                                'l',
                                                'm',
                                                'n',
                                                'o',
                                                'p',
                                                'q',
                                                'r',
                                                's',
                                                't',
                                                'u',
                                                'v',
                                                'w',
                                                'x',
                                                'y',
                                                'z',
                                                '{',
                                                '|',
                                                '}',
                                                '~'};

        public override int GetByteCount(char[] chars, int index, int count)
        {
            throw new NotImplementedException();
        }

        public override int GetBytes(char[] chars, int charIndex, int charCount, byte[] bytes, int byteIndex)
        {
            int l = charCount;
            int c = 0;
            while (charCount > 0)
            {
                c = 0;
                if (!Char.IsControl(chars[charIndex]))
                {
                    while (c < table.Length && table[c] != chars[charIndex]) c++;
                    if (c < table.Length) bytes[byteIndex] = (byte)(c + 32);
                    if (c == table.Length) bytes[byteIndex] = (byte)95;
                }
                else
                {
                    if (chars[charIndex] == '\r') bytes[byteIndex] = 0x0D;
                    if (chars[charIndex] == '\n') bytes[byteIndex] = 0x0A;
                }
                byteIndex++;
                charCount--;
                charIndex++;             
            }

            return l;
        }

        public override int GetCharCount(byte[] bytes, int index, int count)
        {
            return count;
        }

        public override int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex)
        {
            int l = byteCount;
            int c = 0;
            while (byteCount > 0)
            {
                //c = 0;
                //while (c < table.Length && table[c].AsciiVal != bytes[byteIndex]) c++;
                //if (c < table.Length) chars[charIndex] = table[c].Char;
                //if (c = table.Length) chars[charIndex] = ' ';

                if ((int)bytes[byteIndex] > 31 && (int)bytes[byteIndex] <= 126)
                {
                    c = (int)bytes[byteIndex] - 32;
                    chars[charIndex] = table[c];
                }
                else
                {
                    chars[charIndex] = '_';
                }

                if (bytes[byteIndex] == 0x0D) chars[charIndex] = '\r';
                if (bytes[byteIndex] == 0x0A) chars[charIndex] = '\n';

                byteIndex++;
                byteCount--;
                charIndex++;            
            }

            return l;
        }

        public static char EncodeSingleByte(byte b)
        {
            if (b == 0x0D) return '\r';
            if (b == 0x0A) return '\n';
            if ((int)b > 31 && (int)b < 126)
            {
                int c = (int)b - 32;
                return table[c];
            }
            else
            {
                return '_';
            }
        }

        public static byte DecodeSingleChar(char ca)
        {
            byte bb = (byte)95;
            int c = 0;
            if (!Char.IsControl(ca))
            {
                while (c < table.Length && table[c] != ca) c++;
                if (c < table.Length) bb = (byte)(c + 32);                
            }
            else
            {
                if (ca == '\r') bb = 0x0D;
                if (ca == '\n') bb = 0x0A;
            }

            return bb;
        }

        public override int GetMaxByteCount(int charCount)
        {
            return charCount;
        }

        public override int GetMaxCharCount(int byteCount)
        {
            return byteCount;
        }
    }
}
