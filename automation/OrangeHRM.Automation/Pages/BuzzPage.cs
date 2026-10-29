using Microsoft.Playwright;

namespace OrangeHRM.Automation.Pages;

/// <summary>
/// Page Object Model za Buzz modul.
/// </summary>
public class BuzzPage
{
    private readonly IPage _page;

    public BuzzPage(IPage page)
    {
        _page = page;
    }

    #region Locators

    // Buzz stavka u levom glavnom meniju.
    public ILocator BuzzMenu =>
        _page.GetByRole(
            AriaRole.Link,
            new() { Name = "Buzz", Exact = true }
        );

    // Vizuelni naslov Buzz stranice nije semantički heading,
    // zato ga pronalazimo prema tekstu.
    public ILocator BuzzHeading =>
        _page.GetByText(
            "Buzz Newsfeed",
            new() { Exact = true }
        );

    // Polje za unos nove tekstualne objave.
    public ILocator PostInput =>
        _page.GetByPlaceholder("What's on your mind?");

    // Dugme za objavljivanje teksta.
    public ILocator PostButton =>
        _page.GetByRole(
            AriaRole.Button,
            new() { Name = "Post", Exact = true }
        );

    // Filter za najnovije objave.
    public ILocator MostRecentPosts =>
        _page.GetByText(
            "Most Recent Posts",
            new() { Exact = true }
        );

    // Filter za najviše lajkovane objave.
    public ILocator MostLikedPosts =>
        _page.GetByText(
            "Most Liked Posts",
            new() { Exact = true }
        );

    // Filter za objave sa najviše komentara.
    public ILocator MostCommentedPosts =>
        _page.GetByText(
            "Most Commented Posts",
            new() { Exact = true }
        );

    // Pronalazi tačan tekst konkretne objave.
    // Jedinstveni GUID garantuje da postoji samo jedna.
    public ILocator PostContent(string postText) =>
        _page.GetByText(
            postText,
            new() { Exact = true }
        );

    // Pronalazi celu karticu koja sadrži testnu objavu.
    public ILocator PostCard(string postText) =>
        PostContent(postText)
            .Locator(
                "xpath=ancestor::div[contains(@class,'oxd-grid-item')][1]"
            );

    // Pronalazi dugme sa tri tačke samo unutar
    // kartice konkretne objave.
    public ILocator PostOptionsButton(string postText) =>
        PostCard(postText)
            .Locator(
                ".orangehrm-buzz-post-header-config button.oxd-icon-button"
            );

    // Dashboard koristimo da napustimo Buzz pre ponovnog ulaska.
    public ILocator DashboardMenu =>
        _page.GetByRole(
            AriaRole.Link,
            new() { Name = "Dashboard", Exact = true }
        );

    // Opcija za brisanje iz menija objave.
    // Stvarni HTML tekst glasi "Delete Post".
    public ILocator DeleteOption =>
        _page.GetByText(
            "Delete Post",
            new() { Exact = true }
        );

    // Modalni prozor za potvrdu brisanja.
    public ILocator DeleteConfirmationDialog =>
        _page.Locator("div[role='dialog']");

    // Crveno dugme za potvrdu trajnog brisanja
    // unutar modalnog prozora.
    public ILocator ConfirmDeleteButton =>
        DeleteConfirmationDialog
            .Locator("button.oxd-button--label-danger");

    // Edit Post opcija iz menija objave.
    public ILocator EditOption =>
        _page.GetByText(
            "Edit Post",
            new() { Exact = true }
        );

    // Modalni prozor za izmenu objave.
    public ILocator EditPostDialog =>
        _page.GetByRole(AriaRole.Dialog)
            .Filter(new() { HasText = "Edit Post" });

    // Polje sa tekstom unutar Edit Post modala.
    public ILocator EditPostInput =>
        EditPostDialog
            .GetByRole(AriaRole.Textbox);

    // Post dugme unutar Edit Post modala.
    public ILocator SaveEditedPostButton =>
        EditPostDialog.GetByRole(
            AriaRole.Button,
            new() { Name = "Post", Exact = true }
        );

    #endregion

    #region Actions

    // Otvara Buzz modul.
    public async Task OpenAsync()
    {
        await BuzzMenu.ClickAsync();

        await BuzzHeading.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );
    }

    // Kreira novu tekstualnu objavu.
    public async Task CreatePostAsync(string postText)
    {
        await PostInput.FillAsync(postText);
        await PostButton.ClickAsync();

        // Dajemo backendu vreme da sačuva objavu.
        await _page.WaitForTimeoutAsync(1000);

        // Buzz trenutno ne osvežava automatski newsfeed,
        // pa napuštamo stranicu i ponovo je otvaramo.
        await ReopenBuzzAsync();

        // Proveravamo da je objava prikazana.
        await PostContent(postText).WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );
    }

    // Napušta Buzz i ponovo ga otvara.
    public async Task ReopenBuzzAsync()
    {
        await DashboardMenu.ClickAsync();
        await BuzzMenu.ClickAsync();

        await BuzzHeading.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );

        // Osiguravamo prikaz najnovijih objava.
        await MostRecentPosts.ClickAsync();
    }

    // Briše konkretnu Buzz objavu.
    public async Task DeletePostAsync(string postText)
    {
        // Proveravamo da testna objava postoji.
        await PostContent(postText).WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );

        // Otvaramo meni sa tri tačke konkretne objave.
        await PostOptionsButton(postText).ClickAsync();

        // Biramo Delete Post.
        await DeleteOption.ClickAsync();

        // Čekamo crveno dugme za potvrdu.
        await ConfirmDeleteButton.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );

        // Potvrđujemo trajno brisanje.
        await ConfirmDeleteButton.ClickAsync();

        // Čekamo da modalni prozor nestane.
        await DeleteConfirmationDialog.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Hidden,
                Timeout = 10000
            }
        );

        // Dajemo backendu vreme da završi brisanje.
        await _page.WaitForTimeoutAsync(1000);

        // Ponovo otvaramo Buzz radi provere backend stanja.
        await ReopenBuzzAsync();

        // Objava više ne sme postojati.
        await PostContent(postText).WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Detached,
                Timeout = 10000
            }
        );
    }

    // Menja tekst postojeće Buzz objave.
    public async Task EditPostAsync(
        string originalText,
        string updatedText)
    {
        // Otvaramo meni konkretne objave.
        await PostOptionsButton(originalText).ClickAsync();

        // Biramo Edit Post.
        await EditOption.ClickAsync();

        await EditPostDialog.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );

        // Brišemo stari tekst i unosimo novi.
        await EditPostInput.FillAsync(updatedText);

        // Čuvamo izmenu.
        await SaveEditedPostButton.ClickAsync();

        // Ponovo otvaramo Buzz zbog poznatog problema
        // sa automatskim osvežavanjem newsfeeda.
        await _page.WaitForTimeoutAsync(1000);
        await ReopenBuzzAsync();

        // Proveravamo da je izmenjeni tekst prikazan.
        await PostContent(updatedText).WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );
    }

    #endregion
}