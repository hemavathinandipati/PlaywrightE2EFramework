using Microsoft.Playwright;
using System.Threading.Tasks;

public class FilterSidebarComponent
{
    private readonly IPage _page;

    public FilterSidebarComponent(IPage page)
    {
        _page = page;
    }

    public async Task SelectCategory(string name)
    {
        await CheckCheckbox(name, true);
    }

    public async Task UnselectCategory(string name)
    {
        await CheckCheckbox(name, false);
    }

    public async Task SelectSubCategory(string name)
    {
        await CheckCheckbox(name, true);
    }

    public async Task UnselectSubCategory(string name)
    {
        await CheckCheckbox(name, false);
    }

    /// <summary>
    /// Stable checkbox handler (fixed for Playwright reliability)
    /// </summary>
    private async Task CheckCheckbox(string name, bool shouldBeChecked)
    {
        // Robust locator using accessible name (best practice)
        var checkbox = _page.GetByRole(AriaRole.Checkbox, new() { Name = name });

        // Wait for element to exist and be attached to DOM
        await checkbox.WaitForAsync(new LocatorWaitForOptions
        {
            Timeout = 10000
        });

        // Ensure it's in view (important for lazy-rendered sidebars)
        await checkbox.ScrollIntoViewIfNeededAsync();

        // Re-evaluate state after UI stabilises
        bool isChecked = await checkbox.IsCheckedAsync();

        if (shouldBeChecked && !isChecked)
        {
            await checkbox.CheckAsync();
        }
        else if (!shouldBeChecked && isChecked)
        {
            await checkbox.UncheckAsync();
        }
    }
}