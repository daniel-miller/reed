using System.Collections;
using System.Collections.Specialized;
using System.Web;
using Loom.Diagnostics;
using Moq;
using Xunit;

namespace Loom.Tests
{
    public class RequestIdTests
    {
        private static (Mock<HttpContextBase> ctx, Hashtable items, NameValueCollection headers) Build(
            string inboundHeader = null)
        {
            var items = new Hashtable();
            var headers = new NameValueCollection();
            if (inboundHeader != null)
                headers[RequestId.HeaderName] = inboundHeader;

            var request = new Mock<HttpRequestBase>();
            request.SetupGet(r => r.Headers).Returns(headers);

            var ctx = new Mock<HttpContextBase>();
            ctx.SetupGet(c => c.Items).Returns(items);
            ctx.SetupGet(c => c.Request).Returns(request.Object);

            return (ctx, items, headers);
        }

        [Fact]
        public void GetOrCreate_generates_guid_when_no_inbound_header()
        {
            var (ctx, items, _) = Build();

            var id = RequestId.GetOrCreate(ctx.Object);

            Assert.NotNull(id);
            Assert.Equal(32, id.Length); // Guid.N is 32 hex chars
            Assert.Equal(id, items[RequestId.ItemKey]);
        }

        [Fact]
        public void GetOrCreate_returns_existing_when_already_in_items()
        {
            var (ctx, items, _) = Build();
            items[RequestId.ItemKey] = "preexisting-id";

            var id = RequestId.GetOrCreate(ctx.Object);

            Assert.Equal("preexisting-id", id);
        }

        [Theory]
        [InlineData("abc123")]
        [InlineData("a-b-c")]
        [InlineData("a_b_c")]
        [InlineData("UPPERCASE-and-lower-123")]
        public void GetOrCreate_reuses_safe_inbound_header(string inbound)
        {
            var (ctx, _, _) = Build(inboundHeader: inbound);

            var id = RequestId.GetOrCreate(ctx.Object);

            Assert.Equal(inbound, id);
        }

        [Theory]
        [InlineData("has spaces")]
        [InlineData("has;semicolon")]
        [InlineData("has\nnewline")]
        [InlineData("")]
        [InlineData("   ")]
        public void GetOrCreate_rejects_unsafe_inbound_header(string inbound)
        {
            var (ctx, _, _) = Build(inboundHeader: inbound);

            var id = RequestId.GetOrCreate(ctx.Object);

            Assert.NotEqual(inbound, id);
            Assert.Equal(32, id.Length);
        }

        [Fact]
        public void GetOrCreate_rejects_inbound_header_over_64_chars()
        {
            var oversize = new string('a', 65);
            var (ctx, _, _) = Build(inboundHeader: oversize);

            var id = RequestId.GetOrCreate(ctx.Object);

            Assert.NotEqual(oversize, id);
        }

        [Fact]
        public void GetOrCreate_trims_whitespace_around_safe_inbound()
        {
            var (ctx, _, _) = Build(inboundHeader: "  abc-123  ");

            var id = RequestId.GetOrCreate(ctx.Object);

            Assert.Equal("abc-123", id);
        }

        [Fact]
        public void GetOrCreate_throws_on_null_context()
        {
            Assert.Throws<System.ArgumentNullException>(() => RequestId.GetOrCreate(null));
        }
    }
}
