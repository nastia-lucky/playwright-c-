using PlaywrightNUnitProject.project.components;
using PlaywrightNUnitProject.project.pages;
using PlaywrightNUnitProject.project.utilities;

namespace PlaywrightNUnitProject.project.tests

{

[TestFixture]
[Parallelizable(ParallelScope.Fixtures)]

internal class FindNewCarTest : BaseTest
{

[Test, TestCaseSource(nameof(GetTestData)), Smoke, Regression]
[Parallelizable(ParallelScope.Self)]
    public async Task FindCarTest(string carbrand, string browserType, string runmode)
        {

            if (runmode.Equals("N"))
            {
                Assert.Ignore("Ignoring the test as the run mode as NO");
            }
            HomePage homePage=new HomePage(page);
            await homePage.CloseCookies();
            NewCarsPage newCarsPage=await homePage.Menu.GoToFindNewCars();
            CarDetailsPage carDetailsPage= await newCarsPage.SelectBrand(carbrand);
            Assert.That(await carDetailsPage.GetCarTitlePage(), Does.Contain(carbrand).IgnoreCase);

        }

        [Test, TestCaseSource(nameof(GetTestData)), Regression]
[Parallelizable(ParallelScope.Self)]
    public async Task CheckCarLinksTEst(string carbrand, string browserType, string runmode)
        {

            if (runmode.Equals("N"))
            {
                Assert.Ignore("Ignoring the test as the run mode as NO");

            }
            HomePage homePage=new HomePage(page);
            await homePage.CloseCookies();
            NewCarsPage newCarsPage=await homePage.Menu.GoToFindNewCars();
            CarDetailsPage carDetailsPage= await newCarsPage.SelectBrand(carbrand);
            List<CarWidget> widgets=await carDetailsPage.GetCarWidgets();
            Assert.That(widgets, Is.Not.Empty, "На странице нет ни одной карточки модели");

            await Assert.MultipleAsync(async () =>
            {
                for (int i = 0; i < widgets.Count; i++)
                {
                    CarWidget widget = widgets[i];
                    bool hasTitle = await widget.HasTitle();
                    Assert.That(hasTitle, Is.True, $"Widget #{i}: нет title");
                    Assert.That(await widget.HasPrice(), Is.True, $"Widget #{i}: нет price");
                    if (hasTitle)
                    {
                        Assert.That(await widget.GetTitle(), Does.Contain(carbrand).IgnoreCase, $"Widget #{i}: title без бренда");
                    }
                }
            });
        }

        public static  IEnumerable<TestCaseData> GetTestData()
        {
            var columns =new List<string> {"carbrand", "browserType", "runmode" };
            return DataUtil.GetTestDataFromExcel(Path.Combine(AppContext.BaseDirectory, "resources", "testdata.xlsx"), "FindCarTest", columns  );
        }


        public static IEnumerable<TestCaseData> SearchCarBrands()
        {
            yield return new TestCaseData("BMW").SetName("CheckSearch_BMW");
            yield return new TestCaseData("Honda").SetName("CheckSearch_Honda");
            yield return new TestCaseData("Toyota").SetName("CheckSearch_Toyota");
        }

 [Test, TestCaseSource(nameof(SearchCarBrands)), Smoke, Regression]
[Parallelizable(ParallelScope.Self)]
    public async Task CheckSearch(string carBrand)
        {
            HomePage homePage=new HomePage(page);
            await homePage.CloseCookies();
            CarDetailsPage carDetailsPage=await homePage.Search.SearchCars(carBrand);
            await Assert.MultipleAsync(async () =>
            {
                Assert.That(await carDetailsPage.GetCarTitlePage(), Does.Contain(carBrand).IgnoreCase);
                Assert.That(await carDetailsPage.GetAllTitles(), Has.All.Contains(carBrand).IgnoreCase);
            });
        }

        [Test]
[Parallelizable(ParallelScope.Self), Regression]
    public async Task CheckSwiitcherNewCars()
        {
            HomePage homePage=new HomePage(page);
            await homePage.CloseCookies();
            await homePage.Search.ClickSwitcher("Used");
            await homePage.Search.ChooseLocation("Mumbai");
            await new UsedCarsPage(page).AssertTitleContains("Mumbai");
        }

        [Test, Now]
[Parallelizable(ParallelScope.Self), Smoke, Regression]
    public async Task CheckFilter()
        {
            HomePage homePage=new HomePage(page);
            await homePage.CloseCookies();
            await homePage.Search.OpenFilter("Budget");
            FilterWindow filterWindow=new FilterWindow(page);
            await filterWindow.InputOption(100, "Min");
            await filterWindow.InputOption(200, "Max");
            await Task.Delay(2000);
            await filterWindow.ClickApplyChanges();
        }

}}
