using Newtonsoft.Json;
using Sp.Api.Shared;
using Sp.Test.Helpers;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using Xunit;
using Xunit.Extensions;

namespace Sp.Api.Develop.Acceptance
{
    public class UpdateWebHook
    {
        [Theory, AutoSoftwarePotentialWebHookData]
        public static void UnmodifiedShouldYieldAccepted( SpWebHookApi api, ExistingWebHookFixture existingWebHook )
        {
            var response = api.UpdateWebHook( existingWebHook.Location, existingWebHook.RegisteredWebHook );

            Assert.Equal( HttpStatusCode.Accepted, response.StatusCode );
        }

        [Smoke]
        [Theory, AutoSoftwarePotentialWebHookData]
        public static void ModifiedShouldYieldAccepted( SpWebHookApi api, ExistingWebHookFixture existingWebHook )
        {
            var updatedActions = UpdateActions( existingWebHook.RegisteredWebHook.Actions );
            var updated = new SpWebHookApi.WebHookRegistrationModel
            {
                Actions = updatedActions,
                Secret = existingWebHook.RegisteredWebHook.Secret,
                WebHookUri = existingWebHook.RegisteredWebHook.WebHookUri,
                IsPaused = true // keep test webhooks deactivated
            };
            var response = api.UpdateWebHook( existingWebHook.Location, updated );

            Assert.Equal( HttpStatusCode.Accepted, response.StatusCode );

            Verify.EventuallyWithBackOff( () =>
            {
                var apiResult = api.GetWebhook( existingWebHook.Location );
                Assert.Equal( HttpStatusCode.OK, apiResult.StatusCode );
                var updatedWebhook = JsonConvert.DeserializeObject<SpWebHookApi.WebHookRegistrationModel>( apiResult.Content );
                Assert.Equal( updated.Actions.Distinct(), updatedWebhook.Actions );
                Assert.Equal( updated.WebHookUri, updatedWebhook.WebHookUri );
                Assert.Equal( updated.IsPaused, updatedWebhook.IsPaused );

                // For security reasons the shared secret is not returned so this value cannot be covered in acceptance tests (it is fully covered by internal unit and integration)
            }, 7 );
        }

        static string[] UpdateActions( string[] actions )
        {
            var actionToSwitch = WebHookEvents.LicenseReissue.ToString();
            var actionToKeep = WebHookEvents.LicenseIssue.ToString();
            var updatedActions = new List<string>( actions );
            if( !updatedActions.Contains( actionToSwitch ) )
                updatedActions.Add( actionToSwitch );
            else
                updatedActions.Remove( actionToSwitch );

            if( updatedActions.Count == 0 )
                updatedActions.Add( actionToKeep );

            return updatedActions.ToArray();
        }
    }
}
