using Microsoft.Playwright;

namespace PlaywrightReqnRollEcommerce.Pages;

public class CheckoutPage
{
    private readonly IPage _page;

    private const string FirstNameInput = "#first-name";
    private const string LastNameInput = "#last-name";
    private const string PostalCodeInput = "#postal-code";
    private const string ContinueButton = "#continue";
    private const string FinishButton = "#finish";
    private const string BackHomeButton = "#back-to-products";
    private const string ErrorMessage = "[data-test='error']";
    private const string CompleteHeader = ".complete-header";
    private const string PaymentInfo = "[data-test='payment-info-value']";
    private const string ShippingInfo = "[data-test='shipping-info-value']";
    private const string TotalLabel = ".summary_total_label";

    public CheckoutPage(IPage page)
    {
        _page = page;
    }

    public async Task ClickContinueWithoutInformationAsync()
    {
        await _page.ClickAsync(ContinueButton);
    }

    public async Task VerifyCheckoutErrorDisplayedAsync()
    {
        await Assertions.Expect(_page.Locator(ErrorMessage)).ToBeVisibleAsync();
    }

    public async Task EnterCheckoutInformationAsync(string firstName, string lastName, string postalCode)
    {
        await _page.FillAsync(FirstNameInput, firstName);
        await _page.FillAsync(LastNameInput, lastName);
        await _page.FillAsync(PostalCodeInput, postalCode);
    }

    public async Task ContinueToOverviewAsync()
    {
        await _page.ClickAsync(ContinueButton);
    }

    public async Task VerifyProductInCheckoutOverviewAsync(string productName)
    {
        var product = _page.Locator(".cart_item").Filter(new()
        {
            HasTextString = productName
        });

        await Assertions.Expect(product).ToBeVisibleAsync();
    }

    public async Task VerifyPaymentInformationDisplayedAsync()
    {
        await Assertions.Expect(_page.Locator(PaymentInfo)).ToBeVisibleAsync();
    }

    public async Task VerifyShippingInformationDisplayedAsync()
    {
        await Assertions.Expect(_page.Locator(ShippingInfo)).ToBeVisibleAsync();
    }

    public async Task VerifyTotalPriceDisplayedAsync()
    {
        await Assertions.Expect(_page.Locator(TotalLabel)).ToBeVisibleAsync();
    }

    public async Task FinishOrderAsync()
    {
        await Assertions.Expect(_page.Locator(FinishButton)).ToBeVisibleAsync();
        await _page.ClickAsync(FinishButton);
    }

    public async Task VerifyOrderConfirmationMessageAsync(string expectedMessage)
    {
        await Assertions.Expect(_page.Locator(CompleteHeader)).ToHaveTextAsync(expectedMessage);
    }

    public async Task BackHomeAsync()
    {
        await Assertions.Expect(_page.Locator(BackHomeButton)).ToBeVisibleAsync();
        await _page.ClickAsync(BackHomeButton);
    }
}