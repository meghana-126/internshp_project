using Microsoft.Playwright;

namespace PlaywrightReqnRollEcommerce.Pages;

public class CartPage
{
    private readonly IPage _page;

    private const string CheckoutButton = "#checkout";
    private const string ContinueShoppingButton = "#continue-shopping";

    public CartPage(IPage page)
    {
        _page = page;
    }

    public async Task VerifyProductInCartAsync(string productName)
    {
        var product = _page.Locator(".cart_item").Filter(new()
        {
            HasTextString = productName
        });

        await Assertions.Expect(product).ToBeVisibleAsync();
    }

    public async Task ProceedToCheckoutAsync()
    {
        await Assertions.Expect(_page.Locator(CheckoutButton)).ToBeVisibleAsync();
        await _page.ClickAsync(CheckoutButton);
    }

    public async Task ContinueShoppingAsync()
    {
        await Assertions.Expect(_page.Locator(ContinueShoppingButton)).ToBeVisibleAsync();
        await _page.ClickAsync(ContinueShoppingButton);
    }
}