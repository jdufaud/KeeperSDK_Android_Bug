using System.Text;
using KeeperSecurity.Authentication.Sync;
using KeeperSecurity.Configuration;

namespace KeeperSDKTest;

[Activity(Label = "@string/app_name", MainLauncher = true)]
public class MainActivity : Activity
{
    private const string ENCRYPTION_KEY = "FESFkl485()%#()%fewjkweg";

    private const string PROTECTION_NAME = "protection";

    private string username = "johann.dufaud@gmail.com";
    
    private string password = "qwerty123456";
    
    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);

        // Set our view from the "main" layout resource
        SetContentView(Resource.Layout.activity_main);
    }

    protected override void OnResume()
    {
        base.OnResume();
        Task.Run(async () =>
        {
            KeeperJsonConfigurationLoader loader = new();
            ConfigurationProtectionFactory factory = new();
            factory.RegisterProtection(PROTECTION_NAME,
                new KeeperEncryptionAesV2Protector(Encoding.ASCII.GetBytes(ENCRYPTION_KEY)));

            JsonConfigurationStorage configuration = new(loader)
            {
                SkipSecurity = false,
                ConfigurationProtection = factory,
                SecurityAlgorithm = PROTECTION_NAME
            };

            AuthSync auth = new(configuration);
            
            await auth.Login(username, password);
        });
    }
}

public class KeeperJsonConfigurationLoader : IJsonConfigurationLoader
{
    private byte[] storage;
    public byte[] LoadJson()
    {
        try
        {
            return storage;
        }
        catch (Exception e)
        {
            return [];
        }
    }

    public void StoreJson(byte[] json)
    {
        try
        {
            storage = json;
        }
        catch (Exception e)
        {
        }
    }
}