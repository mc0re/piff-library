using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using System.Linq;
using System.Text;


namespace PiffLibrary.Test
{
    [TestClass]
    public class PiffFileSignatureTests
    {
        [TestMethod]
        [DataRow(new byte[] { 0x00, 0x00, 0x01, 0xBA, 0x21, 0x00, 0x01 }, "an MPEG-1 program stream (.mpg)")]
        [DataRow(new byte[] { 0x00, 0x00, 0x01, 0xBA, 0x44, 0x00, 0x04 }, "an MPEG-2 program stream (.mpg, .vob)")]
        [DataRow(new byte[] { 0x00, 0x00, 0x01, 0xB3, 0x16, 0x00, 0xF0 }, "an MPEG video stream (.m1v, .m2v)")]
        [DataRow(new byte[] { 0x1A, 0x45, 0xDF, 0xA3, 0x9F, 0x42, 0x86 }, "a Matroska or WebM file (.mkv, .webm)")]
        [DataRow(new byte[] { 0x30, 0x26, 0xB2, 0x75, 0x8E, 0x66, 0xCF, 0x11 }, "a Windows Media file (.wmv, .wma, .asf)")]
        [DataRow(new byte[] { 0xFF, 0xF1, 0x50, 0x80 }, "an AAC audio stream (.aac)")]
        [DataRow(new byte[] { 0xFF, 0xFB, 0x90, 0x64 }, "an MPEG audio file (.mp3, .mp2)")]
        [DataRow(new byte[0], "an empty file")]
        public void PiffFileSignature_Describe_Binary(byte[] data, string expected) =>
            Assert.AreEqual(expected, PiffFileSignature.Describe(data, data.Length));


        [TestMethod]
        [DataRow("RIFF$...AVI LIST", "an AVI file (.avi)")]
        [DataRow("RIFF$...WAVEfmt ", "a WAV audio file (.wav)")]
        [DataRow("FLV\u0001\u0005", "a Flash video (.flv)")]
        [DataRow("OggS\0\u0002", "an Ogg file (.ogg, .ogv)")]
        [DataRow("fLaC\0\0\0\"", "a FLAC audio file (.flac)")]
        [DataRow("ID3\u0004\0", "an MP3 audio file (.mp3)")]
        public void PiffFileSignature_Describe_Text(string text, string expected)
        {
            var data = Encoding.ASCII.GetBytes(text);

            Assert.AreEqual(expected, PiffFileSignature.Describe(data, data.Length));
        }


        [TestMethod]
        public void PiffFileSignature_TransportStream_Ok()
        {
            var data = new byte[PiffFileSignature.Length];
            data[0] = 0x47;
            data[188] = 0x47;

            Assert.AreEqual("an MPEG transport stream (.ts)", PiffFileSignature.Describe(data, data.Length));
        }


        [TestMethod]
        public void PiffFileSignature_TextStartingWithG_Null()
        {
            var data = Encoding.ASCII.GetBytes(string.Concat(Enumerable.Repeat("Good morning. ", 30)));

            Assert.IsNull(PiffFileSignature.Describe(data, data.Length));
        }


        [TestMethod]
        public void PiffFileSignature_CountBelowSignature_Null()
        {
            var data = new byte[] { 0x1A, 0x45, 0xDF, 0xA3 };

            Assert.IsNull(PiffFileSignature.Describe(data, 2));
        }


        [TestMethod]
        public void PiffFileSignature_AnalyzerReportsFormat_Ok()
        {
            var data = new byte[] { 0x00, 0x00, 0x01, 0xBA, 0x21, 0x00, 0x01, 0x00, 0x01, 0x80, 0x1B, 0x91 };

            var report = PiffEditListAnalyzer.Read(new MemoryStream(data), "clip.mp4", new PiffEditListTolerance(default, default));

            Assert.IsFalse(report.IsMp4);
            Assert.AreEqual("....!...", report.Header);
            Assert.AreEqual("an MPEG-1 program stream (.mpg)", report.Format);
        }
    }
}
