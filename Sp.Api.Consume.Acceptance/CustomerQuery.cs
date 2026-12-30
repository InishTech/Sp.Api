using Sp.Api.Shared;
using System.Linq;
using Xunit;
using Xunit.Extensions;

namespace Sp.Api.Consume.Acceptance
{
	public static class CustomerQuery
    {
        [Theory, AutoSoftwarePotentialApiData]
        public static void FilterByKnownExternalIdShouldReturnOneOrMoreCustomersWithThatExternalId( SpCustomerApi api, RandomCustomerFromListFixture preSelectedCustomer )
        {
            var id = preSelectedCustomer.Selected.ExternalId;
            var response = api.GetCustomerList( "$filter=ExternalId eq '" + id + '"' );
            Assert.True( response.Data.results.All( x => id == x.ExternalId ), "Did not find '" + id + "' in: " + string.Join( ", ", from r in response.Data.results select r.ExternalId ) );
        }
  
        [Theory, AutoSoftwarePotentialApiData]
        public static void ShouldBeAbleToCalculateInlineCount( SpCustomerApi api, RandomCustomerFromListFixture preSelectedCustomer )
        {
            var actual = api.GetCustomerList( "$inlinecount=allpages&$top=1" ).Data.__count;

            var queryWithNoInlineCount = api.GetCustomerList().Data.results.Count();
            var queryWithInlineCount = api.GetCustomerList( "$inlinecount=allpages&$top=2" ).Data.__count;
            // The API will only return a maximum of 100 results, so if there are more than 100 results,
            // the queryWithNoInlineCount will be wrong, and we compare 2 inlined count results instead.
            // If there are 100 or fewer results, the queryWithNoInlineCount will be correct and we compare that to the actual count.
            var expected = queryWithInlineCount <= 100 ? queryWithNoInlineCount : queryWithInlineCount; 
            Assert.Equal( expected, actual ); ;
        }

        [Theory, AutoSoftwarePotentialApiData]
        public static void ShouldBePageable( SpCustomerApi api )
        {
            var firstRequest = api.GetCustomerList( "$skip=0&$top=1" );
            var secondRequest = api.GetCustomerList( "$skip=1&$top=1" );

            var firstCustomer = Assert.Single( firstRequest.Data.results );
            var secondCustomer = Assert.Single( secondRequest.Data.results );
            Assert.NotEqual( firstCustomer.Name, secondCustomer.Name );
        }

        [Theory, AutoSoftwarePotentialApiData]
        public static void ShouldBeSortable( SpCustomerApi api )
        {
            var apiResult = api.GetCustomerList( "$orderby=Name desc" );

            var customers = apiResult.Data.results;
            var resorted = customers.OrderByDescending( x => x.Name ).ToArray();
            Assert.True( resorted.SequenceEqual( customers ) );
        }
    }
}