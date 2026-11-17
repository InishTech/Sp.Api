using AutoFixture;
using AutoFixture.Xunit;
using Newtonsoft.Json;
using Sp.Api.Shared;
using Sp.Test.Helpers;
using System;
using System.Linq;
using System.Net;
using Xunit;

namespace Sp.Api.Develop.Acceptance
{
    public static class WebHookAcceptance
    {
        public static readonly string UrlPrefix = "https://test.webhook.";
    }

    public class AutoSoftwarePotentialWebHookData : AutoDataAttribute
    {
        public AutoSoftwarePotentialWebHookData()
            : base( () => new Fixture()
                .Customize( new SkipSSlCertificateValidationIfRequestedCustomization() )
                .Customize( new SoftwarePotentialApiConfigurationFromAppSettingsCustomization() )
                .Customize( new SoftwarePotentialWebHookCustomization() ) )
        {
        }
    }

    public class SoftwarePotentialWebHookCustomization : ICustomization
    {

        public void Customize( IFixture fixture )
        {
            var secret = fixture.Create<string>();
            fixture.Inject( new SpWebHookApi.WebHookRegistrationModel()
            {
                Actions = new[] { WebHookEvents.LicenseIssue.ToString() },
                Secret = secret,
                WebHookUri = new Uri( $"{WebHookAcceptance.UrlPrefix}{typeof( SoftwarePotentialWebHookCustomization ).Namespace}.{GetTimestamp()}_{secret}" ),
                IsPaused = true // deactivate test webhooks
            } );
        }

        static string GetTimestamp() => DateTime.Now.ToString( "yyyyMMddHHmmssffff" );
    }

    public class ExistingWebHookFixture
    {
        public string Location { get; private set; }
        public SpWebHookApi.WebHookRegistrationModel RegisteredWebHook { get; private set; }
        public ExistingWebHookFixture( SpWebHookApi api, SpWebHookApi.WebHookRegistrationModel webHook )
        {
            // Don't create a new webhook for this test run if one already exists
            var existingWebHook = GetExistingWebHookOrDefault( api );
            if( existingWebHook != null )
            {
                Location = existingWebHook._links.self.href;
                RegisteredWebHook = existingWebHook;
                return;
            }

            RegisteredWebHook = webHook;
            var response = api.CreateWebHook( RegisteredWebHook );

            Location = response.Headers.Single( x => x.Name == "Location" ).Value.ToString();
            // Verify it has successfully created before proceeding to update
            Verify.EventuallyWithBackOff( () =>
            {
                var apiResult = api.GetWebhook( Location );
                Assert.Equal( HttpStatusCode.OK, apiResult.StatusCode );
            }, 12 );
        }

        static SpWebHookApi.WebHookRegistrationModel GetExistingWebHookOrDefault( SpWebHookApi api ) =>
            JsonConvert.DeserializeObject<SpWebHookApi.WebHookRegistrationIndexModel>( api.ListWebHooks().Content )
                .Results
                .Where( x => x.WebHookUri.ToString().StartsWith( WebHookAcceptance.UrlPrefix ) )
                .FirstOrDefault();
    }
}
