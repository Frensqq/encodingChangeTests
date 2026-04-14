using encodingChange;
using NUnit.Framework.Interfaces;
using System.Text;
using static encodingChange.EncodingTypes;


namespace encodingChangeTests
{
    public class Tests
    {
        private string _testFilePath;
        private string _testData;

        [SetUp]
        public void Setup()
        {
            _testFilePath = "testFile.txt";
            _testData = "Привет мир! Hello world!";
        }

        [TearDown]
        public void CleanUp()
        {
            if (File.Exists(_testFilePath))
            {
                File.Delete(_testFilePath);
            }
        }

        [Test]
        public void ConvertString_Utf8ToWindows1251()
        {
            string result = EncodingConvert.ConvertString(_testData, EncodingType.Utf8, EncodingType.Windows1251);

            Assert.That(result, Is.Not.Null);
            Assert.That(result, Is.Not.EqualTo(_testData));
        }

        [Test]
        public void ConvertString_NullInput_ThrowsException()
        {
            Assert.Throws<ArgumentException>(() =>
                EncodingConvert.ConvertString(null, EncodingType.Utf8, EncodingType.Windows1251));
        }

        [Test]
        public void ReadFileToString_Utf8File()
        {
            var utf8NoBom = new UTF8Encoding(false);
            File.WriteAllText(_testFilePath, _testData, utf8NoBom);

            string result = FileEncoding.ReadFileToString(_testFilePath, EncodingType.Utf8);

            Assert.That(result, Is.EqualTo(_testData));
        }

        [Test]
        public void ReadFileToString_FileNotFound_ThrowsException()
        {
            Assert.Throws<FileNotFoundException>(() =>
                FileEncoding.ReadFileToString("nonexistent.txt", EncodingType.Utf8));
        }

        [Test]
        public void WriteStringToFile_Utf8File()
        {
            FileEncoding.WriteStringToFile(_testData, _testFilePath, EncodingType.Utf8);

            Assert.That(File.Exists(_testFilePath), Is.True);

            var utf8NoBom = new UTF8Encoding(false);
            string result = File.ReadAllText(_testFilePath, utf8NoBom);
            Assert.That(result, Is.EqualTo(_testData));
        }

        [Test]
        public void WriteStringToFile_NullData_ThrowsException()
        {
            Assert.Throws<ArgumentException>(() =>
                FileEncoding.WriteStringToFile(null, _testFilePath, EncodingType.Utf8));
        }
    }
}