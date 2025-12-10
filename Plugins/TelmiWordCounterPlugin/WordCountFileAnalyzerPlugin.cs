using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

using TelmiPluginSDK;
using TelmiPluginSDK.AnalysisResult;
using TelmiPluginSDK.FileAnalyzerPlugin;
using TelmiPluginSDK.FileParser;

namespace TelmiFileAnalyzer.Plugins.WordCountFileAnalyzerPlugin
{
    public class WordCountFileAnalyzerPlugin : BaseFileAnalyzerPlugin<string>
    {
        private const string ERROR_MSG = "File does not exist";
        public override IFileParser<string> FileParser => new TxtFileParser();

        public override string PluginName => "Word Count File Analyzer";

        public override string PluginDescription => "File analyzer that counts words";

        public override IAnalysisResult Analyze(string filePath)
        {
            if (!Path.Exists(filePath))
                return new ErrorAnalysisResult(PluginName, ERROR_MSG);

            AnalysisResult analysisResult = new AnalysisResult(PluginName, PluginDescription);

            string fileData = FileParser.ParseData(FileParser.ReadRawData(filePath));

            int wordCount = CountWords(fileData);

            analysisResult.AddData("file_name", Path.GetFileName(filePath));
            analysisResult.AddData("word_count", wordCount);

            return analysisResult;
        }

        private static int CountWords(string sentence)
        {
            // delete newlines
            sentence = sentence.ReplaceLineEndings().Replace(Environment.NewLine, "");
            string[] stringSplit = sentence.Split(" ");
            return stringSplit.Length;
        }

    }
}
