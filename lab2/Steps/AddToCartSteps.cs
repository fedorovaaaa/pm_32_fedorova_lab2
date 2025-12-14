using lab2.Pages;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using TechTalk.SpecFlow;
using WebDriverManager;
using WebDriverManager.DriverConfigs.Impl;

namespace lab2.Steps
{
    [Binding]
    public class AddToCartSteps
    {
        private IWebDriver _driver;
        private LoginPage _loginPage;
        private ProductsPage _productsPage;

        [BeforeScenario]
        public async Task Setup()
        {
            new DriverManager().SetUpDriver(new ChromeConfig());
            _driver = new ChromeDriver();
            _driver.Manage().Window.Maximize();

            _loginPage = new LoginPage(_driver);
            _productsPage = new ProductsPage(_driver);

            await Task.Delay(1000);
        }

        [AfterScenario]
        public async Task TearDown()
        {
            await Task.Delay(1000); 
            _driver.Quit();
        }

        [Given(@"the user is on the SauceDemo login page")]
        public async Task GivenTheUserIsOnTheSauceDemoLoginPage()
        {
            _loginPage.GoTo();
            await Task.Delay(1000); 
        }

        [When(@"the user logs in with username ""(.*)"" and password ""(.*)""")]
        public async Task WhenTheUserLogsIn(string username, string password)
        {
            _loginPage.Login(username, password);
            await Task.Delay(2000); 
        }

        [When(@"the user adds a product to the cart")]
        public async Task WhenTheUserAddsAProductToTheCart()
        {
            _productsPage.AddFirstProductToCart();
            await Task.Delay(1500); 
        }

        [Then(@"the cart should contain (.*) item")]
        public async Task ThenTheCartShouldContainItem(int expectedCount)
        {
            await Task.Delay(1000);

            int actualCount = _productsPage.GetCartCount();
            Assert.AreEqual(expectedCount, actualCount);

            await Task.Delay(1000); 
        }
    }
}
