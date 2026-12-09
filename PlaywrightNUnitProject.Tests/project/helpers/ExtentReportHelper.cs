using AventStack.ExtentReports;
using AventStack.ExtentReports.MarkupUtils;
using AventStack.ExtentReports.Reporter;
using AventStack.ExtentReports.Reporter.Config;
namespace PlaywrightNUnitProject.project.helpers

{

internal class ExtentReportHelper 
{

    public  static ExtentReports CreateExtentReportInstance(string projectRoot)
        {

            DateTime currentTime=DateTime.Now;
            string fileName="Extent"+currentTime.ToString("yyyy-MM-dd_HH--mm-ss")+".html";

            string reportsDir = Path.Combine(projectRoot, "reports");
            Directory.CreateDirectory(reportsDir);
            var htmlReporter=new  ExtentSparkReporter(Path.Combine(reportsDir,fileName));
            htmlReporter.Config.Theme = Theme.Standard;
            htmlReporter.Config.DocumentTitle="Way2automation Test Suite";
            htmlReporter.Config.ReportName="Automation test results";
            htmlReporter.Config.Encoding="utf-8";
            ExtentReports extent=new ExtentReports();
            extent.AttachReporter(htmlReporter);
            extent.AddSystemInfo("Automation test","Nastia");
            extent.AddSystemInfo("Organization ","Nastia it");
            extent.AddSystemInfo("Build No ","W2A123");
            return extent;
        }

    public static void AddStatusMarkup(ExtentTest extentTest, NUnit.Framework.Interfaces.TestStatus testStatus)
        {
            switch (testStatus)
            {
                case NUnit.Framework.Interfaces.TestStatus.Passed:
                extentTest.Pass("Test Passed");
                extentTest.Pass(MarkupHelper.CreateLabel("PASS", ExtentColor.Green));
                break;

                case NUnit.Framework.Interfaces.TestStatus.Failed:
                extentTest.Fail("Test Failed");
                extentTest.Fail(MarkupHelper.CreateLabel("Fail", ExtentColor.Red));
                break;

                case NUnit.Framework.Interfaces.TestStatus.Skipped:
                extentTest.Skip("Test Skipped");
                extentTest.Skip(MarkupHelper.CreateLabel("Skip", ExtentColor.Amber));
                break;
            }
        }

}}