using System.Globalization;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace ProductManagement.Tests.Pages;

internal sealed class InventoryMovementPage(IWebDriver driver) : BrowserPage(driver)
{
    public string Success => Visible(By.Id("movement-success")).Text;
    public int UpdatedStock => int.Parse(Visible(By.Id("movement-stock")).Text, CultureInfo.InvariantCulture);
    public string Error(string field) => Visible(By.Id($"inventory-{field}-error")).Text;

    public void OpenEntry()
    {
        OpenPath("/Inventory/Entry");
        Visible(By.Id("inventory-form"));
    }

    public void RegisterEntry(int product, int supplier, int quantity)
    {
        ChooseProductAndQuantity(product, quantity);
        new SelectElement(Visible(By.Id("inventory-supplier"))).SelectByValue(supplier.ToString(CultureInfo.InvariantCulture));
        Visible(By.Id("inventory-submit-button")).Click();
    }

    public void OpenExit()
    {
        OpenPath("/Inventory/Exit");
        Visible(By.Id("inventory-form"));
    }

    public void RegisterExit(int product, int quantity, string reason)
    {
        ChooseProductAndQuantity(product, quantity);
        Fill("inventory-reason", reason);
        Visible(By.Id("inventory-submit-button")).Click();
    }

    private void ChooseProductAndQuantity(int product, int quantity)
    {
        new SelectElement(Visible(By.Id("inventory-product"))).SelectByValue(product.ToString(CultureInfo.InvariantCulture));
        Fill("inventory-quantity", quantity.ToString(CultureInfo.InvariantCulture));
    }
}
