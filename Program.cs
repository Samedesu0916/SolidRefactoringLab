using System;

namespace SolidRefactoringLab
{
    public interface IReportFormatter
    {
        //socket, only FormatReport type devices can plug into the socket
        void FormatReport();
    }

    public class PdfFormatter : IReportFormatter //device 1 that can plug into the socket
    {
        public void FormatReport() =>
            Console.WriteLine("Formatting report as PDF...");
    }

    public class WordFormatter : IReportFormatter //device 2 that can plug intothe socket
    {
        public void FormatReport() =>
            Console.WriteLine("Formatting report as Word...");
    }

    public class PlainTXTFormatter : IReportFormatter //device 3 that can plug into the socket
    {
        public void FormatReport() =>
            Console.WriteLine("Formatting report as Plain Text...");
    }

    public class ExcelFormatter : IReportFormatter //device 4 that can plug into the socket
    {
        public void FormatReport() =>
            Console.WriteLine("Formatting report as Excel...");
    }

    //You can add more formatters in the future THIS PART

    public class ReportSaver //This class ONLY SAVES the reports
    {
        public void SaveToFile(string filename) =>
            Console.WriteLine($"Saving report to {filename}...");  //$ for string interpolation      

    }

    public class ReportManger
    {
        private readonly IReportFormatter _formatter; // only this class can acess it. only set on constrtrcuctor ONCE then locked

        public string ReportData { get; set; }

        public ReportManger(IReportFormatter formatter) //constructor injection
        {
            _formatter = formatter;
        }

        public void GenerateReport()
        {
            _formatter.FormatReport(); //Formatter DO YOUR JOB
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            IReportFormatter formatter = new PdfFormatter();

            ReportManger manager = new ReportManger(new PdfFormatter());
            manager.GenerateReport();

            ReportSaver saver = new ReportSaver();
            saver.SaveToFile("Q1_Report.pdf");
        }
    }
}