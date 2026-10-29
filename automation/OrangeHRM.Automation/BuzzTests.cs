using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using OrangeHRM.Automation.Configuration;
using OrangeHRM.Automation.Pages;

namespace OrangeHRM.Automation;

[TestFixture]
public class BuzzTests : PageTest
{
    private async Task<BuzzPage> LoginAndOpenBuzzAsync()
    {
        var loginPage = new LoginPage(Page);
        var buzzPage = new BuzzPage(Page);

        await loginPage.OpenAsync();

        await loginPage.LoginAsync(
            TestSettings.AdminUsername,
            TestSettings.AdminPassword
        );

        await buzzPage.OpenAsync();

        return buzzPage;
    }

    // Bezbedno uklanja testnu objavu ako je ostala posle pada testa.
    // Bezbedno uklanja testnu objavu ako glavni test padne.
    private async Task CleanupPostAsync(
        BuzzPage buzzPage,
        string postText)
    {
        // Ako je test pao dok je confirmation modal otvoren,
        // završavamo već započeto brisanje.
        if (await buzzPage.ConfirmDeleteButton.IsVisibleAsync())
        {
            await buzzPage.ConfirmDeleteButton.ClickAsync();

            await buzzPage.DeleteConfirmationDialog.WaitForAsync(
                new()
                {
                    State = WaitForSelectorState.Hidden,
                    Timeout = 10000
                }
            );

            return;
        }

        // Ako modal nije otvoren, ponovo otvaramo Buzz.
        await buzzPage.OpenAsync();

        try
        {
            // Proveravamo da li testna objava postoji.
            await buzzPage.PostContent(postText).WaitForAsync(
                new()
                {
                    State = WaitForSelectorState.Visible,
                    Timeout = 5000
                }
            );
        }
        catch (System.TimeoutException)
        {
            // Objava ne postoji, pa cleanup nije potreban.
            return;
        }

        // Objava postoji i možemo bezbedno da je obrišemo.
        await buzzPage.DeletePostAsync(postText);
    }

    [Test]
    public async Task TC_BUZZ_SMOKE_001_AdminCanOpenBuzzNewsfeed()
    {
        var buzzPage = await LoginAndOpenBuzzAsync();

        await Expect(buzzPage.BuzzHeading)
            .ToBeVisibleAsync();

        await Expect(buzzPage.PostInput)
            .ToBeVisibleAsync();

        await Expect(buzzPage.MostRecentPosts)
            .ToBeVisibleAsync();

        await Expect(buzzPage.MostLikedPosts)
            .ToBeVisibleAsync();

        await Expect(buzzPage.MostCommentedPosts)
            .ToBeVisibleAsync();
    }

    [Test]
    public async Task TC_BUZZ_POST_001_CreateAndDeleteTextPost()
    {
        var buzzPage = await LoginAndOpenBuzzAsync();

        var uniqueCode = Guid.NewGuid()
            .ToString("N")[..8]
            .ToUpperInvariant();

        var postText = $"QA Buzz Post {uniqueCode}";
        var postCreated = false;

        try
        {
            // Cleanup će pokušati uklanjanje čak i ako se objava
            // sačuva, ali prikaz ili osvežavanje stranice zakaže.
            postCreated = true;

            await buzzPage.CreatePostAsync(postText);

            await Expect(buzzPage.PostContent(postText))
                .ToBeVisibleAsync();

            await buzzPage.DeletePostAsync(postText);

            postCreated = false;

            await Expect(buzzPage.PostContent(postText))
                .ToHaveCountAsync(0);
        }
        finally
        {
            // Cleanup se izvršava čak i ako test padne nakon kreiranja.
            if (postCreated)
            {
                await CleanupPostAsync(
                    buzzPage,
                    postText
                );
            }
        }
    }

    [Test]
    public async Task TC_BUZZ_POST_002_EditTextPost()
    {
        var buzzPage = await LoginAndOpenBuzzAsync();

        var uniqueCode = Guid.NewGuid()
            .ToString("N")[..8]
            .ToUpperInvariant();

        var originalText =
            $"QA Buzz Original {uniqueCode}";

        var updatedText =
            $"QA Buzz Updated {uniqueCode}";

        var postCreated = false;

        try
        {
            // Cleanup uključujemo pre kreiranja jer backend može
            // sačuvati objavu čak i ako UI provera kasnije padne.
            postCreated = true;

            // 1. Kreiramo početnu objavu.
            await buzzPage.CreatePostAsync(originalText);

            await Expect(buzzPage.PostContent(originalText))
                .ToBeVisibleAsync();

            // 2. Menjamo tekst postojeće objave.
            await buzzPage.EditPostAsync(
                originalText,
                updatedText
            );

            // 3. Proveravamo da je novi tekst sačuvan.
            await Expect(buzzPage.PostContent(updatedText))
                .ToBeVisibleAsync();

            // Stari tekst više ne sme da postoji.
            await Expect(buzzPage.PostContent(originalText))
                .ToHaveCountAsync(0);

            // 4. Brišemo izmenjenu testnu objavu.
            await buzzPage.DeletePostAsync(updatedText);

            postCreated = false;

            await Expect(buzzPage.PostContent(updatedText))
                .ToHaveCountAsync(0);
        }
        finally
        {
            if (postCreated)
            {
                // Ako je izmena uspela, pokušavamo cleanup
                // pomoću novog teksta.
                await CleanupPostAsync(
                    buzzPage,
                    updatedText
                );

                // Ako izmena nije uspela, proveravamo i početni tekst.
                await CleanupPostAsync(
                    buzzPage,
                    originalText
                );
            }
        }
    }
}