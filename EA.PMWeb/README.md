# EA.PMWeb

Nuget package for integrating with PMWeb Endpoints.

This project is powered by CAKE build. Current version is _1.1.20_

## Usage

Register the services in your `Startup.cs` like so:

```csharp
	services.AddPMWebClient();
```

Add to your appsettings.json file in the following format:
```JSON
  "KeyVault": {
	"keyVaultUrl": "https://dra-test-kv.vault.azure.net",
	"authorization": {
	  "clientId": "clientId",
	  "secret": "secret"
	}
  },

  "PMWeb": {
	"PMWebBaseUrl": "PMWebBaseUrl",
	"ApiVaultKey": "PMWebApiKey",
	"PMWebAuthKey": "PMWebAuthKey"
  }
```

Note: PMWebBaseUrl, PMWebApiKey, and PMWebAuthKey KeyVault secret keys listed above are for demo purposes only. You will need to get the appropriate KeyVault secret keys setup in the KeyVault for your DRA.

## Utilities

- `IPMWebProvider` : Inject this where needed.
