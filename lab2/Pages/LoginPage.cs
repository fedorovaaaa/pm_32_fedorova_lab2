using OpenQA.Selenium;

namespace lab2.Pages
{
    public class LoginPage
    {
        private readonly IWebDriver _driver;
        private const string Url = "https://www.saucedemo.com/";

        public LoginPage(IWebDriver driver)
        {
            _driver = driver;
        }

        private IWebElement Username => _driver.FindElement(By.Id("user-name"));
        private IWebElement Password => _driver.FindElement(By.Id("password"));
        private IWebElement LoginButton => _driver.FindElement(By.Id("login-button"));

        public void GoTo()
        {
            _driver.Navigate().GoToUrl(Url);
        }

        public void Login(string username, string password)
        {
            Username.SendKeys(username);
            Password.SendKeys(password);
            LoginButton.Click();
        }
    }
}
