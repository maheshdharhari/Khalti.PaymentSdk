using System.Net;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Khalti.PaymentSdk.AspNetCore;

/// <summary>
/// Action/Endpoint result that redirects the client browser to Khalti's hosted payment checkout page.
/// Emits both HTTP 303 SeeOther and an HTML fallback page with instant JavaScript redirect.
/// </summary>
public sealed class KhaltiPaymentRedirectResult : IResult, IActionResult
{
    /// <summary>
    /// Gets the Khalti hosted payment URL to which the browser should navigate.
    /// </summary>
    public string PaymentUrl { get; }

    /// <summary>
    /// Gets the payment process identifier.
    /// </summary>
    public string Pidx { get; }

    public KhaltiPaymentRedirectResult(string paymentUrl, string pidx)
    {
        PaymentUrl = paymentUrl ?? throw new ArgumentNullException(nameof(paymentUrl));
        Pidx = pidx ?? throw new ArgumentNullException(nameof(pidx));
    }

    /// <inheritdoc />
    public async Task ExecuteAsync(HttpContext httpContext)
    {
        ArgumentNullException.ThrowIfNull(httpContext);

        httpContext.Response.StatusCode = (int)HttpStatusCode.RedirectMethod; // 303 See Other
        httpContext.Response.Headers.Location = PaymentUrl;
        httpContext.Response.ContentType = "text/html; charset=utf-8";

        var encodedUrl = WebUtility.HtmlEncode(PaymentUrl);
        var scriptUrl = WebUtility.UrlEncode(PaymentUrl);

        var sb = new StringBuilder();
        sb.AppendLine("<!DOCTYPE html>");
        sb.AppendLine("<html>");
        sb.AppendLine("<head>");
        sb.AppendLine("    <meta charset=\"utf-8\" />");
        sb.Append("    <meta http-equiv=\"refresh\" content=\"0;url=").Append(encodedUrl).AppendLine("\" />");
        sb.AppendLine("    <title>Redirecting to Khalti Payment...</title>");
        sb.AppendLine("    <style>");
        sb.AppendLine("        body { font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, sans-serif; text-align: center; padding: 50px; background: #fdfdfd; }");
        sb.AppendLine("        .spinner { margin: 20px auto; width: 40px; height: 40px; border: 4px solid #e2e8f0; border-top-color: #5c2d91; border-radius: 50%; animation: spin 1s linear infinite; }");
        sb.AppendLine("        @keyframes spin { to { transform: rotate(360deg); } }");
        sb.AppendLine("        .btn { display: inline-block; padding: 10px 20px; background: #5c2d91; color: white; text-decoration: none; border-radius: 6px; font-weight: bold; margin-top: 15px; }");
        sb.AppendLine("    </style>");
        sb.AppendLine("</head>");
        sb.AppendLine("<body>");
        sb.AppendLine("    <div class=\"spinner\"></div>");
        sb.AppendLine("    <h2>Redirecting to Khalti Payment Gateway...</h2>");
        sb.AppendLine("    <p>If you are not redirected automatically, please click below:</p>");
        sb.Append("    <a class=\"btn\" href=\"").Append(encodedUrl).AppendLine("\">Continue to Khalti Checkout</a>");
        sb.Append("    <script>window.location.href = \"").Append(encodedUrl).AppendLine("\";</script>");
        sb.AppendLine("</body>");
        sb.AppendLine("</html>");

        await httpContext.Response.WriteAsync(sb.ToString(), Encoding.UTF8).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task ExecuteResultAsync(ActionContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        await ExecuteAsync(context.HttpContext).ConfigureAwait(false);
    }
}

