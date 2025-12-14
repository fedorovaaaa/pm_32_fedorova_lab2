using OpenQA.Selenium;

namespace lab2.Pages
{
    public class ProductsPage
    {
        private readonly IWebDriver _driver;

        public ProductsPage(IWebDriver driver)
        {
            _driver = driver;
        }

        private IWebElement FirstAddToCartButton => _driver.FindElement(By.CssSelector("button.btn_inventory"));
        private IWebElement CartBadge => _driver.FindElement(By.ClassName("shopping_cart_badge"));

        public void AddFirstProductToCart()
        {
            FirstAddToCartButton.Click();
        }

        public int GetCartCount()
        {
            return int.Parse(CartBadge.Text);
        }
    }
}
