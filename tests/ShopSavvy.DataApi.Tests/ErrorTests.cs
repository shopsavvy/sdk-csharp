using System;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using ShopSavvy.DataApi;
using Xunit;

namespace ShopSavvy.DataApi.Tests
{
    /// <summary>
    /// Error surface: structured error_detail fields, Retry-After, and the distinct
    /// credits-exhausted type. Runs against a real local HTTP server (HttpListener).
    /// </summary>
    public class ErrorTests
    {
        private const string RateLimitBody = "{\"success\":false,\"error\":\"Rate limit exceeded\",\"error_detail\":{\"code\":\"ERR_RATE_LIMIT\",\"message\":\"Rate limit exceeded\",\"action\":\"Wait for Retry-After seconds, then retry.\",\"docs_url\":\"https://shopsavvy.com/data/documentation/errors#err_rate_limit\"},\"meta\":{\"request_id\":\"req_rl_1\"}}";
        private const string CreditsBody = "{\"success\":false,\"error\":\"Credits exhausted\",\"error_detail\":{\"code\":\"ERR_CREDITS_EXHAUSTED\",\"message\":\"Credits exhausted\",\"action\":\"Do not retry. Credits return when the billing period resets or the plan is upgraded.\",\"docs_url\":\"https://shopsavvy.com/data/documentation/errors#err_credits_exhausted\"},\"meta\":{\"request_id\":\"req_cr_1\"}}";

        private static async Task<ShopSavvyApiException> ErrorFrom(int status, string? retryAfter, string body)
        {
            using var listener = new HttpListener();
            int port;
            var rng = new Random();
            while (true)
            {
                port = rng.Next(20000, 60000);
                listener.Prefixes.Clear();
                listener.Prefixes.Add($"http://127.0.0.1:{port}/");
                try { listener.Start(); break; } catch (HttpListenerException) { }
            }

            var serve = Task.Run(async () =>
            {
                var ctx = await listener.GetContextAsync();
                ctx.Response.StatusCode = status;
                ctx.Response.ContentType = "application/json";
                if (retryAfter != null) ctx.Response.AddHeader("Retry-After", retryAfter);
                var bytes = Encoding.UTF8.GetBytes(body);
                ctx.Response.OutputStream.Write(bytes, 0, bytes.Length);
                ctx.Response.Close();
            });

            using var client = new ShopSavvyDataApiClient(new ShopSavvyConfig
            {
                ApiKey = "ss_test_abc123",
                BaseUrl = $"http://127.0.0.1:{port}/v1"
            });
            var ex = await Assert.ThrowsAnyAsync<ShopSavvyApiException>(() => client.GetOffersAsync("611247373064"));
            await serve;
            listener.Stop();
            return ex;
        }

        [Fact]
        public async Task RateLimitCarriesDetailAndRetryAfter()
        {
            var ex = await ErrorFrom(429, "7", RateLimitBody);
            var rl = Assert.IsType<ShopSavvyRateLimitException>(ex);
            Assert.Equal("ERR_RATE_LIMIT", rl.Code);
            Assert.Equal(429, rl.StatusCode);
            Assert.Equal("req_rl_1", rl.RequestId);
            Assert.Equal("Wait for Retry-After seconds, then retry.", rl.Action);
            Assert.EndsWith("#err_rate_limit", rl.DocsUrl);
            Assert.Equal(7, rl.RetryAfterSeconds);
        }

        [Fact]
        public async Task CreditsExhaustedIsItsOwnTypeNotARateLimit()
        {
            var ex = await ErrorFrom(429, null, CreditsBody);
            var ce = Assert.IsType<ShopSavvyCreditsExhaustedException>(ex);
            Assert.False(ex is ShopSavvyRateLimitException);
            Assert.Equal("ERR_CREDITS_EXHAUSTED", ce.Code);
            Assert.Equal(429, ce.StatusCode);
            Assert.Equal("req_cr_1", ce.RequestId);
            Assert.Null(ce.RetryAfterSeconds);
            Assert.EndsWith("#err_credits_exhausted", ce.DocsUrl);
        }

        [Fact]
        public async Task Plain429WithoutCodeStaysRateLimit()
        {
            var ex = await ErrorFrom(429, null, "{\"success\":false,\"error\":\"Too many requests\"}");
            var rl = Assert.IsType<ShopSavvyRateLimitException>(ex);
            Assert.Null(rl.Code);
            Assert.Null(rl.Action);
            Assert.Null(rl.DocsUrl);
            Assert.Null(rl.RequestId);
            Assert.Null(rl.RetryAfterSeconds);
            Assert.Equal(429, rl.StatusCode);
        }

        [Fact]
        public async Task OtherErrorsCarryDetail()
        {
            var auth = await ErrorFrom(401, null, "{\"success\":false,\"error\":\"Invalid API key\",\"error_detail\":{\"code\":\"ERR_AUTH_INVALID\",\"message\":\"Invalid API key\",\"action\":\"Check your key.\",\"docs_url\":\"https://shopsavvy.com/data/documentation/errors#err_auth_invalid\"},\"meta\":{\"request_id\":\"req_a_1\"}}");
            Assert.IsType<ShopSavvyAuthenticationException>(auth);
            Assert.Equal("ERR_AUTH_INVALID", auth.Code);
            Assert.Equal("req_a_1", auth.RequestId);

            var server = await ErrorFrom(500, null, "{\"success\":false,\"error\":\"boom\",\"error_detail\":{\"code\":\"ERR_INTERNAL\",\"message\":\"boom\",\"action\":\"Retry later.\",\"docs_url\":\"https://shopsavvy.com/data/documentation/errors#err_internal\"}}");
            Assert.Equal("ERR_INTERNAL", server.Code);
            Assert.Equal(500, server.StatusCode);
            Assert.Contains("boom", server.Message);
        }

        // Live check: a well-formed but bogus key is rejected for free with ERR_AUTH_REVOKED.
        [Fact]
        public async Task LiveBogusKeyReturnsStructuredAuthError()
        {
            using var client = new ShopSavvyDataApiClient("ss_live_" + new string('a', 32));
            var ex = await Assert.ThrowsAsync<ShopSavvyAuthenticationException>(() => client.GetOffersAsync("611247373064"));
            Assert.Equal("ERR_AUTH_REVOKED", ex.Code);
            Assert.False(string.IsNullOrEmpty(ex.DocsUrl));
            Assert.Equal(401, ex.StatusCode);
        }
    }
}
