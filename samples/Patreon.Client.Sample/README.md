# Patreon.Client.Sample

Receives Patreon webhooks and prints them.

```bash
cd samples/Patreon.Client.Sample
dotnet user-secrets set "Patreon:WebhookSecret" "<value>"
dotnet run --urls http://localhost:5203
```

Patreon needs a public address. A tunnel gives one, for example with [dev tunnels](https://aka.ms/devtunnels/docs):

```bash
devtunnel host -p 5203 --allow-anonymous
```

Create a webhook for `https://<tunnel>/webhooks/patreon` on
[patreon.com/portal/registration/register-webhooks](https://www.patreon.com/portal/registration/register-webhooks). The
secret is shown there, and "Send Test" sends an example.
