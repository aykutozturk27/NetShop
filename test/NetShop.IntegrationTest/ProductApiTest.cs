using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.VisualStudio.TestPlatform.TestHost;
using System.Net;

namespace NetShop.IntegrationTest
{
	public class ProductApiTest : IClassFixture<WebApplicationFactory<Program>>
	{
		private readonly HttpClient _client;
		public ProductApiTest(WebApplicationFactory<Program> factory) 
		{ 
			_client = factory.CreateClient(); 
		}

		[Fact]
		public async Task List_ReturnsOk()
		{
			var result = await _client.GetAsync("/api/v1/products");
			result.StatusCode.Should().Be(HttpStatusCode.OK);
		}
	}
}