using System.Net;
using FluentAssertions;
using Khalti.PaymentSdk.Configuration;
using Khalti.PaymentSdk.Http;
using Khalti.PaymentSdk.Models.Banks;
using Microsoft.Extensions.Options;
using Xunit;

namespace Khalti.PaymentSdk.ContractTests;

public class BankListContractTests
{
    [Fact]
    public async Task GetBanksAsync_ShouldRetrieveEbankingListWithoutAuthHeader()
    {
        var json = """
        {
            "total_pages": 1,
            "total_records": 1,
            "records": [
                {
                    "idx": "BANK_001",
                    "name": "Nabil Bank Limited",
                    "short_name": "NABIL",
                    "has_ebanking": true,
                    "has_mobile_checkout": true,
                    "has_cardpayment": false,
                    "has_direct_withdraw": true
                }
            ]
        }
        """;

        var handler = TestHttpMessageHandler.ReturningJson(json);
        var options = Options.Create(new KhaltiOptions { Environment = KhaltiEnvironment.Sandbox, SecretKey = "test_secret_key_123" });
        var authHandler = new KhaltiAuthHandler(options) { InnerHandler = handler };
        var httpClient = new HttpClient(authHandler) { BaseAddress = options.Value.GetBaseUri() };
        var client = new KhaltiPaymentClient(httpClient, options);

        var response = await client.GetBanksAsync(KhaltiPaymentType.Ebanking);

        handler.LastRequest!.Method.Should().Be(HttpMethod.Get);
        handler.LastRequest.RequestUri!.ToString().Should().Be("https://dev.khalti.com/api/v5/bank/?payment_type=ebanking");
        // Bank list is public - no auth header required
        handler.LastRequest.Headers.Authorization.Should().BeNull();

        response.TotalRecords.Should().Be(1);
        response.Records[0].Name.Should().Be("Nabil Bank Limited");
        response.Records[0].HasEbanking.Should().BeTrue();
    }
}
