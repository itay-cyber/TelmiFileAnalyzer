using TelmiPluginSDK.AnalysisResult;
using TelmiFileAnalyzer.Plugins.WordCountFileAnalyzerPlugin;
using TelmiPluginSDK.Utilities;

namespace TelmiFileAnalyzer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            WordCountFileAnalyzerPlugin plugin = new();

            Console.Write("Welcome to Telmi!! enter file path: ");

            // todo: easy file browser
            string? path = Console.ReadLine();
            path = Path.GetFullPath(path);
            

            IAnalysisResult analysisResult = plugin.Analyze(path);
            Dictionary<string, object>? data = analysisResult.AnalysisData;

            string serializedDict = PrettyPrinter.SerializeJson(data);
            Console.WriteLine(serializedDict);
            Console.Read();
        }
    }
}
