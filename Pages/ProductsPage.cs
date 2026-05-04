using Microsoft.Playwright;
using NUnit.Framework;
using System.Text.RegularExpressions;

namespace PlaywrightReqnRollEcommerce.Pages;

public class ProductsPage
{
    private readonly IPage _page;

    private const string PageTitle = ".title";
    private const string ProductItems = ".inventory_item";
    private const string ProductNames = ".inventory_item_name";
    private const string ProductPrices = ".inventory_item_price";
    private const string SortDropdown = ".product_sort_container";
    private const string CartBadge = ".shopping_cart_badge";
    private const string CartLink = ".shopping_cart_link";
    private const string MenuButton = "#react-burger-menu-btn";
    private const string LogoutLink = "#logout_sidebar_link";

    public ProductsPage(IPage page)
    {
        _page = page;
    }

    public async Task VerifyProductsPageAsync()
    {
        await Assertions.Expect(_page).ToHaveURLAsync(new Regex(".*inventory.*"));
    }

    public async Task VerifyPageTitleAsync(string expectedTitle)
    {
        await Assertions.Expect(_page.Locator(PageTitle)).ToHaveTextAsync(expectedTitle);
    }

    public async Task VerifyProductsAreVisibleAsync()
    {
        await Assertions.Expect(_page.Locator(ProductItems).First).ToBeVisibleAsync();
    }

    public async Task VerifyProductCountGreaterThanZeroAsync()
    {
        var count = await _page.Locator(ProductItems).CountAsync();
        Assert.That(count, Is.GreaterThan(0));
    }

    private ILocator GetProductCardByName(string productName)
    {
        return _page.Locator(".inventory_item").Filter(new()
        {
            HasTextString = productName
        });
    }

    public async Task AddProductToCartAsync(string productName)
    {
        var productCard = GetProductCardByName(productName);
        var button = productCard.Locator("button");

        await Assertions.Expect(button).ToBeVisibleAsync();
        await button.ClickAsync();
    }

    public async Task RemoveProductFromCartAsync(string productName)
    {
        var productCard = GetProductCardByName(productName);
        var button = productCard.Locator("button");

        await Assertions.Expect(button).ToBeVisibleAsync();
        await button.ClickAsync();
    }

    public async Task VerifyCartBadgeAsync(string expectedCount)
    {
        await Assertions.Expect(_page.Locator(CartBadge)).ToHaveTextAsync(expectedCount);
    }

    public async Task VerifyCartBadgeNotVisibleAsync()
    {
        await Assertions.Expect(_page.Locator(CartBadge)).ToHaveCountAsync(0);
    }

    public async Task OpenCartAsync()
    {
        await _page.ClickAsync(CartLink);
    }

    public async Task LogoutAsync()
    {
        await _page.ClickAsync(MenuButton);
        await Assertions.Expect(_page.Locator(LogoutLink)).ToBeVisibleAsync();
        await _page.ClickAsync(LogoutLink);
    }

    public async Task SortProductsByAsync(string sortOption)
    {
        string optionValue = sortOption switch
        {
            "Name (A to Z)" => "az",
            "Name (Z to A)" => "za",
            "Price (low to high)" => "lohi",
            "Price (high to low)" => "hilo",
            _ => throw new ArgumentException($"Invalid sort option: {sortOption}")
        };

        await _page.SelectOptionAsync(SortDropdown, optionValue);
    }

    public async Task VerifyProductsSortedByPriceLowToHighAsync()
    {
        var priceTexts = await _page.Locator(ProductPrices).AllInnerTextsAsync();

        var actualPrices = priceTexts
            .Select(price => decimal.Parse(price.Replace("$", "")))
            .ToList();

        var expectedPrices = actualPrices
            .OrderBy(price => price)
            .ToList();

        Assert.That(actualPrices, Is.EqualTo(expectedPrices));
    }

    public async Task VerifyProductsSortedByNameZToAAsync()
    {
        var actualNames = await _page.Locator(ProductNames).AllInnerTextsAsync();

        var expectedNames = actualNames
            .OrderByDescending(name => name)
            .ToList();

        Assert.That(actualNames, Is.EqualTo(expectedNames));
    }

    public async Task OpenProductDetailsAsync(string productName)
    {
        var product = _page.Locator(ProductNames).Filter(new()
        {
            HasTextString = productName
        });

        await Assertions.Expect(product).ToBeVisibleAsync();
        await product.ClickAsync();
    }
}