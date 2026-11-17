using System.Linq;
using System.Net;
using Xunit;
using Xunit.Extensions;

namespace Sp.Api.Develop.Acceptance
{
    public class RegisterWebHook
    {
        [Theory, AutoSoftwarePotentialWebHookData]
        public static void ShouldYieldAcceptedWithALocationHref( SpWebHookApi api, SpWebHookApi.WebHookRegistrationModel webHook )
        {
            var response = api.CreateWebHook( webHook );

            Assert.Equal( HttpStatusCode.Accepted, response.StatusCode );
            Assert.True( response.Headers.Any( h => h.Name == "Location" ) );
            Assert.NotEmpty( response.Headers.Single( x => x.Name == "Location" ).Value.ToString() );
        }

        public class BadRequest
        {

            [Theory, AutoSoftwarePotentialWebHookData]
            public static void TooShortSecret( SpWebHookApi api, SpWebHookApi.WebHookRegistrationModel webHook )
            {
                var response = api.CreateWebHook( new SpWebHookApi.WebHookRegistrationModel() {
                    Actions = webHook.Actions,
                    Secret = "short", 
                    WebHookUri = webHook.WebHookUri } );

                Assert.Equal( HttpStatusCode.BadRequest, response.StatusCode );
             //   Assert.Contains( "The Shared Secret field is required and must be between 32 and 64 characters.", response.Content );
            }

            [Theory, AutoSoftwarePotentialWebHookData]
            public static void UnknownAction( SpWebHookApi api, SpWebHookApi.WebHookRegistrationModel webHook, string[] anonymousInvalidActions )
            {
                var response = api.CreateWebHook( new SpWebHookApi.WebHookRegistrationModel() { 
                    Actions = anonymousInvalidActions,
                    Secret = webHook.Secret,
                    WebHookUri = webHook.WebHookUri } );

                Assert.Equal( HttpStatusCode.BadRequest, response.StatusCode );
            //    Assert.Contains( "Unknown WebHook Action: " + anonymousInvalidActions.First() + ". Action must be one of the following known actions", response.Content );
            }

            [Theory, AutoSoftwarePotentialWebHookData]
            public static void InvalidUri( SpInvalidWebHookApi api, SpWebHookApi.WebHookRegistrationModel webHook, string anonymousInvalidUri )
            {
                var response = api.CreateWebHook( new SpInvalidWebHookApi.InvalidWebHookRegistrationModel() {
                    Actions = webHook.Actions,
                    Secret = webHook.Secret,
                    WebHookUri = anonymousInvalidUri } );

                Assert.Equal( HttpStatusCode.BadRequest, response.StatusCode );
             //   Assert.Contains( "Invalid URI ", response.Content );
            }
        }
    }
}
