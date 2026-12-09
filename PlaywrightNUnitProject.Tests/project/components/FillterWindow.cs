using System.Globalization;
using PlaywrightNUnitProject.project.core;
using PlaywrightNUnitProject.project.core.elements;
using PlaywrightNUnitProject.project.pages;

namespace PlaywrightNUnitProject.project.components
{
    internal class FilterWindow : BaseComponent
    {
private Input InputBudgetOption(string inputOption) =>
    Input($"//input[@placeholder='{inputOption}']", $"'{inputOption}' Input Option");

    private Button ButtonApplyChanges()=>Button("//button[contains(text(),'Apply Changes')]", "Apply Changes button");

        public FilterWindow(IPage page) : base(page, page.Locator("//p[normalize-space()='Filter']/ancestor::div[.//button[normalize-space()='Apply Changes']][1]")) { }

        public async Task InputOption(int number, String option)
        {
            Step($"Enter {number} into '{option}' budget field");
            await InputBudgetOption(option).Clear();
            await InputBudgetOption(option).Type(number.ToString());
        }

        public async Task ClickApplyChanges()
        {
            Step("Apply filter changes");
            await ButtonApplyChanges().Click();
        }

       
       
    }
}
