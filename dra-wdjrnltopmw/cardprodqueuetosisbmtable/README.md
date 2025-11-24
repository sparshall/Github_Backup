# cardprodqueuetosisbmtable

Base Solution for DRA Integration.  Basic functionality as well as naming conventions.

## Configuration

Secrets needs to contain authentication credentials in the form of:
```json
    "Swagger": {
    "ClientID": "<Swagger ClientID>",
    "Secret": "<Swagger Secret>"
  }
```
### Do not include client id's or secrets in any other config file and/or source code as this would be exposed in source control.

Verify Email options in the appsettings.Development.json file so that test emails will be sent to you during dev.

## Routes
There are three routes contained in the Controllers that are accessable.

```C#
    /Help
    /Status
    /RunTask
```

## Utilize the swagger route /swagger to allow for debugging code.
![DRABASETEMPLATE](https://user-images.githubusercontent.com/55846601/223846766-7feee0c8-3447-433f-acdb-6cd6e490379d.jpg)

## Logic for the order of processing.
The /RunTask route calls RunAsync, all processing threads should be started within ProcessData included in RunAsync.

## Notes

**Dependency Injection** should be utilized and injected at the constructor of your class.

Any custom services and their interfaces should be in the Services folder and included in the **CustomServiceCollectionExtension** file.

Utilize **ProcessData** for uniformity in the order of the data processing.  (Already included by DI)