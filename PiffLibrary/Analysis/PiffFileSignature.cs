using System;
using System.Text;

namespace PiffLibrary
{
    /// <summary>
    /// Recognises common non-MP4 media formats by their first bytes.
    /// </summary>
    public static class PiffFileSignature
    {
        #region Constants

        /// <summary>
        /// Bytes to read for <see cref="Describe"/>: two MPEG transport stream packets.
        /// </summary>
        public const int Length = 2 * TsPacketSize;


        /// <summary>
        /// Size of an MPEG transport stream packet, each starting with <see cref="TsSync"/>.
        /// </summary>
        private const int TsPacketSize = 188;


        private const byte TsSync = 0x47;

        #endregion


        #region API

        /// <summary>
        /// Name of the format the bytes start with, e.g. "an MPEG-1 program stream (.mpg)";
        /// <see langword="null"/> when not recognised.
        /// </summary>
        /// <param name="data">The first bytes of the file, at most <see cref="Length"/> are inspected.</param>
        /// <param name="count">Number of valid bytes in <paramref name="data"/>; 0 for an empty file.</param>
        public static string Describe(byte[] data, int count)
        {
            if (data == null) throw new ArgumentNullException(nameof(data));

            count = Math.Min(count, data.Length);
            if (count == 0) return "an empty file";

            if (StartsWith(data, count, 0x00, 0x00, 0x01, 0xBA) && count > 4)
            {
                return
                    (data[4] & 0xF0) == 0x20
                    ? "an MPEG-1 program stream (.mpg)"
                    : "an MPEG-2 program stream (.mpg, .vob)";
            }

            if (StartsWith(data, count, 0x00, 0x00, 0x01, 0xB3)) return "an MPEG video stream (.m1v, .m2v)";
            if (count > TsPacketSize && data[0] == TsSync && data[TsPacketSize] == TsSync) return "an MPEG transport stream (.ts)";
            if (StartsWith(data, count, 0x1A, 0x45, 0xDF, 0xA3)) return "a Matroska or WebM file (.mkv, .webm)";
            if (StartsWith(data, count, 0x30, 0x26, 0xB2, 0x75, 0x8E, 0x66, 0xCF, 0x11)) return "a Windows Media file (.wmv, .wma, .asf)";
            if (StartsWithText(data, count, "RIFF") && HasText(data, count, 8, "AVI ")) return "an AVI file (.avi)";
            if (StartsWithText(data, count, "RIFF") && HasText(data, count, 8, "WAVE")) return "a WAV audio file (.wav)";
            if (StartsWithText(data, count, "FLV")) return "a Flash video (.flv)";
            if (StartsWithText(data, count, "OggS")) return "an Ogg file (.ogg, .ogv)";
            if (StartsWithText(data, count, "fLaC")) return "a FLAC audio file (.flac)";
            if (StartsWithText(data, count, "ID3")) return "an MP3 audio file (.mp3)";

            if (count > 1 && data[0] == 0xFF && (data[1] & 0xF6) == 0xF0) return "an AAC audio stream (.aac)";
            if (count > 1 && data[0] == 0xFF && (data[1] & 0xE0) == 0xE0) return "an MPEG audio file (.mp3, .mp2)";

            return null;
        }

        #endregion


        #region Utility

        private static bool StartsWith(byte[] data, int count, params byte[] prefix) =>
            HasBytes(data, count, 0, prefix);


        private static bool StartsWithText(byte[] data, int count, string prefix) =>
            HasText(data, count, 0, prefix);


        private static bool HasText(byte[] data, int count, int offset, string text) =>
            HasBytes(data, count, offset, Encoding.ASCII.GetBytes(text));


        private static bool HasBytes(byte[] data, int count, int offset, byte[] expected)
        {
            if (offset + expected.Length > count) return false;

            for (var i = 0; i < expected.Length; i++)
            {
                if (data[offset + i] != expected[i]) return false;
            }

            return true;
        }

        #endregion
    }
}
