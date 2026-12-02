using System.Net;
using FluentAssertions;
using Khalti.PaymentSdk.Configuration;
using Khalti.PaymentSdk.Http;
using Khalti.PaymentSdk.Models.Transactions;
using Microsoft.Extensions.Options;
using Xunit;

namespace Khalti.PaymentSdk.ContractTests;

public class MerchantTransactionsContractTests
{
    private const string SecretKey = "test_secret_key_778899aabbcc";

    [Fact]
    public async Task GetTransactionsAsync_ShouldSendCorrectQueryAndParseResponse()
    {
        var json = """
        {
            "total_pages": 3,
            "total_records": 60,
            "next": "https://khalti.com/api/v2/merchant-transaction/?page=2",
            "previous": null,
            "record_range": [1, 20],
            "current_page": 1,
            "records": [
                {
                    "idx": "txn_idx_123",
                    "amount": 10000,
                    "fee_amount": 150,
                    "created_on": "2026-10-27T10:00:00+05:45",
                    "refunded": false,
                    "can_refund": true,
                    "user": {
                        "idx": "usr_idx_1",
                        "name": "Ram Bahadur",
                        "mobile": "9800000001"
                    }
                }
            ]
        }
        """;

        var handler = TestHttpMessageHandler.ReturningJson(json);
        var options = Options.Create(new KhaltiOptions { Environment = KhaltiEnvironment.Sandbox, SecretKey = SecretKey });
        var authHandler = new KhaltiAuthHandler(options) { InnerHandler = handler };
        var httpClient = new HttpClient(authHandler) { BaseAddress = options.Value.GetBaseUri() };
        var client = new KhaltiPaymentClient(httpClient, options);

        var response = await client.GetTransactionsAsync(new KhaltiTransactionQuery { Page = 1, PageSize = 20 });

        handler.LastRequest!.Method.Should().Be(HttpMethod.Get);
        handler.LastRequest.RequestUri!.ToString().Should().Be("https://dev.khalti.com/api/v2/merchant-transaction/?page=1&page_size=20");

        response.TotalPages.Should().Be(3);
        response.TotalRecords.Should().Be(60);
        response.Records.Should().HaveCount(1);
        response.Records[0].Idx.Should().Be("txn_idx_123");
        response.Records[0].AmountInPaisa.Should().Be(10000);
        response.Records[0].User!.Name.Should().Be("Ram Bahadur");
    }

    [Fact]
    public async Task GetTransactionDetailAsync_ShouldRetrieveSpecificTransaction()
    {
        var json = """
        {
            "idx": "txn_detail_456",
            "amount": 25000,
            "fee_amount": 300,
            "created_on": "2026-10-27T11:00:00+05:45",
            "refunded": false,
            "can_refund": true,
            "can_complete": true
        }
        """;

        var handler = TestHttpMessageHandler.ReturningJson(json);
        var options = Options.Create(new KhaltiOptions { Environment = KhaltiEnvironment.Sandbox, SecretKey = SecretKey });
        var authHandler = new KhaltiAuthHandler(options) { InnerHandler = handler };
        var httpClient = new HttpClient(authHandler) { BaseAddress = options.Value.GetBaseUri() };
        var client = new KhaltiPaymentClient(httpClient, options);

        var txn = await client.GetTransactionDetailAsync("txn_detail_456");

        handler.LastRequest!.Method.Should().Be(HttpMethod.Get);
        handler.LastRequest.RequestUri!.ToString().Should().Be("https://dev.khalti.com/api/v2/merchant-transaction/txn_detail_456/");

        txn.Idx.Should().Be("txn_detail_456");
        txn.AmountInPaisa.Should().Be(25000);
        txn.CanRefund.Should().BeTrue();
    }
}
