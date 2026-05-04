using PlaywrightReqnRollEcommerce.Drivers;
using PlaywrightReqnRollEcommerce.Pages;
using Reqnroll;

namespace PlaywrightReqnRollEcommerce.StepDefinitions;

[Binding]
public class EcommerceStepDefinitions
{
    private readonly BrowserDriver _browserDriver;

    private LoginPage LoginPage => new(_browserDriver.Page!, _browserDriver.BaseUrl);
    private ProductsPage ProductsPage => new(_browserDriver.Page!);
    private ProductDetailsPage ProductDetailsPage => new(_browserDriver.Page!);
    private CartPage CartPage => new(_browserDriver.Page!);
    private CheckoutPage CheckoutPage => new(_browserDriver.Page!);

    public EcommerceStepDefinitions(BrowserDriver browserDriver)
    {
        _browserDriver = browserDriver;
    }

    [Given("the user opens the SauceDemo website")]
    public async Task GivenTheUserOpensTheSauceDemoWebsite()
    {
        await LoginPage.OpenAsync();
    }

    [When("the user logs in with username {string} and password {string}")]
    public async Task WhenTheUserLogsInWithUsernameAndPassword(string username, string password)
    {
        await LoginPage.LoginAsync(username, password);
    }

    [When("the user clicks on the login button without entering credentials")]
    public async Task WhenTheUserClicksOnTheLoginButtonWithoutEnteringCredentials()
    {
        await LoginPage.ClickLoginWithoutCredentialsAsync();
    }

    [Then("the user should be redirected to the products page")]
    public async Task ThenTheUserShouldBeRedirectedToTheProductsPage()
    {
        await ProductsPage.VerifyProductsPageAsync();
    }

    [Then("the products page title should be {string}")]
    public async Task ThenTheProductsPageTitleShouldBe(string expectedTitle)
    {
        await ProductsPage.VerifyPageTitleAsync(expectedTitle);
    }

    [Then("the login error message should be displayed")]
    public async Task ThenTheLoginErrorMessageShouldBeDisplayed()
    {
        await LoginPage.VerifyLoginErrorDisplayedAsync();
    }

    [Then("the products list should be visible")]
    public async Task ThenTheProductsListShouldBeVisible()
    {
        await ProductsPage.VerifyProductsAreVisibleAsync();
    }

    [Then("the product count should be greater than 0")]
    public async Task ThenTheProductCountShouldBeGreaterThanZero()
    {
        await ProductsPage.VerifyProductCountGreaterThanZeroAsync();
    }

    [When("the user adds product {string} to the cart")]
    public async Task WhenTheUserAddsProductToTheCart(string productName)
    {
        await ProductsPage.AddProductToCartAsync(productName);
    }

    [When("the user removes product {string} from the cart")]
    public async Task WhenTheUserRemovesProductFromTheCart(string productName)
    {
        await ProductsPage.RemoveProductFromCartAsync(productName);
    }

    [Then("the cart badge should show {string}")]
    public async Task ThenTheCartBadgeShouldShow(string expectedCount)
    {
        await ProductsPage.VerifyCartBadgeAsync(expectedCount);
    }

    [Then("the cart badge should not be visible")]
    public async Task ThenTheCartBadgeShouldNotBeVisible()
    {
        await ProductsPage.VerifyCartBadgeNotVisibleAsync();
    }

    [When("the user opens the cart page")]
    public async Task WhenTheUserOpensTheCartPage()
    {
        await ProductsPage.OpenCartAsync();
    }

    [Then("product {string} should be visible in the cart")]
    public async Task ThenProductShouldBeVisibleInTheCart(string productName)
    {
        await CartPage.VerifyProductInCartAsync(productName);
    }

    [When("the user proceeds to checkout")]
    public async Task WhenTheUserProceedsToCheckout()
    {
        await CartPage.ProceedToCheckoutAsync();
    }

    [When("the user clicks continue without entering checkout information")]
    public async Task WhenTheUserClicksContinueWithoutEnteringCheckoutInformation()
    {
        await CheckoutPage.ClickContinueWithoutInformationAsync();
    }

    [Then("the checkout error message should be displayed")]
    public async Task ThenTheCheckoutErrorMessageShouldBeDisplayed()
    {
        await CheckoutPage.VerifyCheckoutErrorDisplayedAsync();
    }

    [When("the user enters checkout information with first name {string}, last name {string}, and postal code {string}")]
    public async Task WhenTheUserEntersCheckoutInformationWithFirstNameLastNameAndPostalCode(
        string firstName,
        string lastName,
        string postalCode)
    {
        await CheckoutPage.EnterCheckoutInformationAsync(firstName, lastName, postalCode);
    }

    [When("the user continues to checkout overview")]
    public async Task WhenTheUserContinuesToCheckoutOverview()
    {
        await CheckoutPage.ContinueToOverviewAsync();
    }

    [Then("product {string} should be visible in the checkout overview")]
    public async Task ThenProductShouldBeVisibleInTheCheckoutOverview(string productName)
    {
        await CheckoutPage.VerifyProductInCheckoutOverviewAsync(productName);
    }

    [When("the user finishes the order")]
    public async Task WhenTheUserFinishesTheOrder()
    {
        await CheckoutPage.FinishOrderAsync();
    }

    [Then("the order confirmation message should be {string}")]
    public async Task ThenTheOrderConfirmationMessageShouldBe(string expectedMessage)
    {
        await CheckoutPage.VerifyOrderConfirmationMessageAsync(expectedMessage);
    }

    [When("the user logs out")]
    public async Task WhenTheUserLogsOut()
    {
        await ProductsPage.LogoutAsync();
    }

    [Then("the user should be redirected to the login page")]
    public async Task ThenTheUserShouldBeRedirectedToTheLoginPage()
    {
        await LoginPage.VerifyUserIsOnLoginPageAsync();
    }

    [When("the user sorts products by {string}")]
    public async Task WhenTheUserSortsProductsBy(string sortOption)
    {
        await ProductsPage.SortProductsByAsync(sortOption);
    }

    [Then("the products should be sorted by price from low to high")]
    public async Task ThenTheProductsShouldBeSortedByPriceFromLowToHigh()
    {
        await ProductsPage.VerifyProductsSortedByPriceLowToHighAsync();
    }

    [Then("the products should be sorted by name from Z to A")]
    public async Task ThenTheProductsShouldBeSortedByNameFromZToA()
    {
        await ProductsPage.VerifyProductsSortedByNameZToAAsync();
    }

    [When("the user opens product details for {string}")]
    public async Task WhenTheUserOpensProductDetailsFor(string productName)
    {
        await ProductsPage.OpenProductDetailsAsync(productName);
    }

    [Then("the product details page should display product {string}")]
    public async Task ThenTheProductDetailsPageShouldDisplayProduct(string productName)
    {
        await ProductDetailsPage.VerifyProductDetailsPageAsync(productName);
    }

    [When("the user adds the current product to the cart from details page")]
    public async Task WhenTheUserAddsTheCurrentProductToTheCartFromDetailsPage()
    {
        await ProductDetailsPage.AddCurrentProductToCartAsync();
    }

    [When("the user goes back to the products page")]
    public async Task WhenTheUserGoesBackToTheProductsPage()
    {
        await ProductDetailsPage.BackToProductsAsync();
    }

    [When("the user continues shopping from cart")]
    public async Task WhenTheUserContinuesShoppingFromCart()
    {
        await CartPage.ContinueShoppingAsync();
    }

    [Then("the checkout overview should display payment information")]
    public async Task ThenTheCheckoutOverviewShouldDisplayPaymentInformation()
    {
        await CheckoutPage.VerifyPaymentInformationDisplayedAsync();
    }

    [Then("the checkout overview should display shipping information")]
    public async Task ThenTheCheckoutOverviewShouldDisplayShippingInformation()
    {
        await CheckoutPage.VerifyShippingInformationDisplayedAsync();
    }

    [Then("the checkout overview should display total price")]
    public async Task ThenTheCheckoutOverviewShouldDisplayTotalPrice()
    {
        await CheckoutPage.VerifyTotalPriceDisplayedAsync();
    }

    [When("the user returns back home after checkout")]
    public async Task WhenTheUserReturnsBackHomeAfterCheckout()
    {
        await CheckoutPage.BackHomeAsync();
    }
}