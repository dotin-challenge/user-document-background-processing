using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using FluentAssertions;
using Hangfire;
using Hangfire.InMemory;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using UserDocumentProcessor.Application.DTOs;
using UserDocumentProcessor.Infrastructure;
using UserDocumentProcessor.Infrastructure.Hangfire;
using UserDocumentProcessor.Infrastructure.Services;

namespace UserDocumentProcessor.Tests.Integration;

public class UsersControllerIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public UsersControllerIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                services.Configure<FileStorageOptions>(opt => opt.BasePath = Path.GetTempPath());
            });
        });
    }

    [Fact]
    public async Task Register_WithValidData_Returns201Created()
    {
        var client = _factory.CreateClient();

        using var content = new MultipartFormDataContent();
        content.Add(new StringContent("John Doe"), "Name");
        content.Add(new StringContent("john@example.com"), "Email");

        var fileContent = new ByteArrayContent([1, 2, 3, 4, 5]);
        fileContent.Headers.ContentType = MediaTypeHeaderValue.Parse("application/octet-stream");
        content.Add(fileContent, "document", "test-document.docx");

        var response = await client.PostAsync("/api/users/register", content);

        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var responseContent = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<RegisterUserResponse>(responseContent, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        result.Should().NotBeNull();
        result!.Status.Should().Be("Registered");
        result.Message.Should().Be("User registered successfully.");
        result.UserId.Should().NotBeEmpty();
    }

    [Fact]
    public async Task Register_WithEmptyDocument_Returns400BadRequest()
    {
        var client = _factory.CreateClient();

        using var content = new MultipartFormDataContent();
        content.Add(new StringContent("John Doe"), "Name");
        content.Add(new StringContent("john@example.com"), "Email");

        var fileContent = new ByteArrayContent([]);
        fileContent.Headers.ContentType = MediaTypeHeaderValue.Parse("application/octet-stream");
        content.Add(fileContent, "document", "empty.docx");

        var response = await client.PostAsync("/api/users/register", content);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Register_WithInvalidEmail_Returns400BadRequest()
    {
        var client = _factory.CreateClient();

        using var content = new MultipartFormDataContent();
        content.Add(new StringContent("John Doe"), "Name");
        content.Add(new StringContent("invalid-email"), "Email");

        var fileContent = new ByteArrayContent([1, 2, 3]);
        fileContent.Headers.ContentType = MediaTypeHeaderValue.Parse("application/octet-stream");
        content.Add(fileContent, "document", "test.docx");

        var response = await client.PostAsync("/api/users/register", content);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Register_ReturnsQuicklyWithoutWaiting()
    {
        var client = _factory.CreateClient();

        using var content = new MultipartFormDataContent();
        content.Add(new StringContent("Test User"), "Name");
        content.Add(new StringContent("test@example.com"), "Email");

        var fileContent = new ByteArrayContent(new byte[1024]);
        fileContent.Headers.ContentType = MediaTypeHeaderValue.Parse("application/octet-stream");
        content.Add(fileContent, "document", "large-document.docx");

        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        var response = await client.PostAsync("/api/users/register", content);
        stopwatch.Stop();

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        stopwatch.ElapsedMilliseconds.Should().BeLessThan(5000);
    }
}
