using CommonTestUtilities.Requests;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Recevita.Exception;
using Shouldly;
using System.Diagnostics.CodeAnalysis;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace WebApi.Tests;

public class RegisterUserAccountTests : IClassFixture<WebApplicationFactory<Program>>
{

    private const string REQUEST_URI = "/users";

    private readonly HttpClient _httpClient;

    public RegisterUserAccountTests(WebApplicationFactory<Program> factory)
    {
        _httpClient = factory.CreateClient();
        var scope = factory.Services.CreateScope();
    }


    [Fact]
    public async Task Success()
    {
        var request = RequestRegisterUserAccountJsonBuilder.Build();
        var response = await _httpClient.PostAsJsonAsync(REQUEST_URI, request);

        response.StatusCode.ShouldBe(HttpStatusCode.Created);

        await using var responseBody = await response.Content.ReadAsStreamAsync();

        var responseData = await JsonDocument.ParseAsync(responseBody);

        responseData.RootElement.GetProperty("name").GetString().ShouldBe(request.Name);
        responseData.RootElement.GetProperty("tokens").GetProperty("accessToken").GetString().ShouldBeEmpty();
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    [InlineData("         ")]
    [SuppressMessage("Usage", "xUnit1012:Null should only be used for nullable parameters", Justification = "Intetional because is a unit test")]
    public async Task Validate_ShouldBeAnErrorResponse_WhenNameIsEmpety(string name)
    {
        var request = RequestRegisterUserAccountJsonBuilder.Build();
        request.Name = name;

        var response = await _httpClient.PostAsJsonAsync(REQUEST_URI, request);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);


        await using var responseBody = await response.Content.ReadAsStreamAsync();

        var responseData = await JsonDocument.ParseAsync(responseBody);

        var errors = responseData.RootElement
            .GetProperty("errors")
            .EnumerateArray()
            .Select(error => error.GetString())
            .ToList();

        errors.Count.ShouldBe(1);

        errors.ShouldContain(
            ResourceMessagesException.NAME_EMPTY);
    }


    [Theory]
    [InlineData("")]
    [InlineData(null)]
    [InlineData("         ")]
    [SuppressMessage("Usage", "xUnit1012:Null should only be used for nullable parameters", Justification = "Intetional because is a unit test")]
    public async Task Validate_ShouldBeAnErrorResponse_WhenEmailIsEmpety(string email)
    {
        var request = RequestRegisterUserAccountJsonBuilder.Build();
        request.Email = email;

        var response = await _httpClient.PostAsJsonAsync(REQUEST_URI, request);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);


        await using var responseBody = await response.Content.ReadAsStreamAsync();

        var responseData = await JsonDocument.ParseAsync(responseBody);

        var errors = responseData.RootElement
            .GetProperty("errors")
            .EnumerateArray()
            .Select(error => error.GetString())
            .ToList();

        errors.Count.ShouldBe(1);

        errors.ShouldContain(
            ResourceMessagesException.EMAIL_EMPTY);
    }


    [Theory]
    [InlineData("")]
    [InlineData(null)]
    [InlineData("         ")]
    [SuppressMessage("Usage", "xUnit1012:Null should only be used for nullable parameters", Justification = "Intetional because is a unit test")]
    public async Task Validate_ShouldBeAnErrorResponse_WhenPasswordIsEmpety(string password)
    {
        var request = RequestRegisterUserAccountJsonBuilder.Build();
        request.Password = password;

        var response = await _httpClient.PostAsJsonAsync(REQUEST_URI, request);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);


        await using var responseBody = await response.Content.ReadAsStreamAsync();

        var responseData = await JsonDocument.ParseAsync(responseBody);

        var errors = responseData.RootElement
            .GetProperty("errors")
            .EnumerateArray()
            .Select(error => error.GetString())
            .ToList();

        errors.Count.ShouldBe(password is null ? 1 : 2);

        errors.ShouldContain(
            ResourceMessagesException.PASSWORD_EMPTY);
    }


}
