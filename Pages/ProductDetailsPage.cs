using Microsoft.Playwright;

namespace PlaywrightReqnRollEcommerce.Pages;

public class ProductDetailsPage
{
    private readonly IPage _page;

    private const string ProductName = ".inventory_details_name";
    private const string AddToCartButton = "button:has-text('Add to cart')";
    private const string BackToProductsButton = "#back-to-products";

    public ProductDetailsPage(IPage page)
    {
        _page = page;
    }

    public async Task VerifyProductDetailsPageAsync(string expectedProductName)
    {
        await Assertions.Expect(_page.Locator(ProductName)).ToHaveTextAsync(expectedProductName);
    }

    public async Task AddCurrentProductToCartAsync()
    {
        await Assertions.Expect(_page.Locator(AddToCartButton)).ToBeVisibleAsync();
        await _page.ClickAsync(AddToCartButton);
    }

    public async Task BackToProductsAsync()
    {
        await _page.ClickAsync(BackToProductsButton);
    }
}