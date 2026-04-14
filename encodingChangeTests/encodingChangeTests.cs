using encodingChange;
using System.Text;
using static encodingChange.EncodingTypes;

namespace encodingChangeTests
{
    public class Tests
    {
        private string _testFilePath = "testFile.txt";
        private string _testData = "Привет мир! Hello world!";

        [TearDown]
        public void CleanUp()
        {
            if (File.Exists(_testFilePath))
            {
                File.Delete(_testFilePath);
            }
        }

        //ConvertString

        [Test]
        public void ConvertStringCorrect()
        {
            string result = EncodingConvert.ConvertString(_testData, EncodingType.Utf8, EncodingType.Windows1251);
            Assert.That(result, Is.Not.EqualTo(_testData));
        }

        [Test]
        public void ConvertStringError()
        {
            Assert.Throws<ArgumentException>(() =>
            EncodingConvert.ConvertString(null, EncodingType.Utf8, EncodingType.Windows1251));
        }

        //ReadFileToString
        [Test]
        public void ReadFileToStringCorrect()
        {
            var utf8NoBom = new UTF8Encoding(false);
            File.WriteAllText(_testFilePath, _testData, utf8NoBom);
            string result = FileEncoding.ReadFileToString(_testFilePath, EncodingType.Utf8);
            Assert.That(result, Is.EqualTo(_testData));
        }

        [Test]
        public void ReadFileToStringError()
        {
            Assert.Throws<FileNotFoundException>(() 
                => FileEncoding.ReadFileToString("ReadFileToStringError.txt", EncodingType.Utf8));
        }

        //WriteStringToFile
        [Test]
        public void WriteStringToFileCorrect()
        {
            FileEncoding.WriteStringToFile(_testData, _testFilePath, EncodingType.Utf8);
            Assert.That(File.Exists(_testFilePath), Is.True);
        }

        [Test]
        public void WriteStringToFileError()
        {
            Assert.Throws<ArgumentException>(() 
                => FileEncoding.WriteStringToFile(null, _testFilePath, EncodingType.Utf8));
        }
    }
}