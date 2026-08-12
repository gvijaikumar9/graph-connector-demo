# Minimal Microsoft Graph Connector (.NET)

A minimal .NET console app that builds a custom Microsoft Graph connector and pushes your own content into Microsoft Search. No web app and no framework. Just an app registration, a token and three Graph calls.

Full walkthrough on the blog: **[Build a Custom Microsoft Graph Connector in .NET](https://www.fivenumber.com/build-a-custom-microsoft-graph-connector-in-net/)**

## What it does

1. Creates an external connection.
2. Registers a schema. This call is asynchronous, so the code polls until it is done.
3. Pushes one item, which then shows up in Microsoft Search.

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- A Microsoft Entra app registration with these **application** permissions on Microsoft Graph, admin consented:
  - `ExternalConnection.ReadWrite.OwnedBy`
  - `ExternalItem.ReadWrite.OwnedBy`
- A client secret for that app.

## Run it

1. Open `Program.cs` and fill in your `tenantId`, `clientId` and `clientSecret`.
2. From the project folder, run:

   ```
   dotnet run
   ```

Expected output:

```
Got a token.
201 Connection created.
202 schema call returned.
  schema status: inprogress
  schema status: completed
200 Item pushed.
Done. Give it a few minutes, then search for the item.
```

Give it a few minutes, then search for the item title in Microsoft Search (Office.com or a SharePoint search box). To make it appear you also have to turn on Copilot visibility for the connection in the Microsoft 365 admin center. That step is covered in the follow-up post, [Your Microsoft Graph Connector Data Is Not Showing in Search](https://www.fivenumber.com/your-microsoft-graph-connector-data-is-not-showing-in-search/).

## A note on the client secret

Never commit real values. The placeholders in `Program.cs` are there so you can drop in your own. For anything beyond a quick test, read the secret from an environment variable or a secret store rather than the source file.

## License

MIT. See [LICENSE](LICENSE).

Built by Vijay Kumar Gilakattula. More free Microsoft 365 tools and posts at [fivenumber.com](https://www.fivenumber.com/).
