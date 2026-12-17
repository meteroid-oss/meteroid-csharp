// this file is @generated
#pragma warning disable CS0612, CS0618 // the API may deprecate operations
using System.Threading.Tasks;
using Xunit;

namespace Meteroid.Tests;

public class LicensesTests
{
    [Fact]
    public async Task List()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"data\":[{\"auto_issued\":false,\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"customer\":{\"id\":\"customer_id_41\",\"name\":\"sample\"},\"delivery\":\"online\",\"ephemeral_hours\":-2147483648,\"has_activation_code\":true,\"id\":\"license_id_78\",\"instance_id\":\"sample\",\"last_refreshed_at\":\"2023-12-31T23:59:59.999-05:30\",\"metadata\":{\"alpha\":\"sample\"},\"revoked_at\":\"2023-12-31T23:59:59.999-05:30\",\"revoked_immediately\":false,\"status\":\"revoked\",\"subscription\":{\"id\":\"subscription_id_8\"},\"validity_days\":-123456789}],\"has_more\":true,\"next_cursor\":\"sample\"}"
        );
        await mock.Client.Licenses.ListAsync();
        Assert.Equal(new[] { "GET /api/v2/licenses" }, mock.Requests);
    }

    [Fact]
    public async Task Create()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"auto_issued\":false,\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"customer\":{\"id\":\"customer_id_19\",\"name\":\"sample\"},\"delivery\":\"offline\",\"ephemeral_hours\":-2147483648,\"has_activation_code\":true,\"id\":\"license_id_13\",\"instance_id\":\"sample\",\"last_refreshed_at\":\"2023-12-31T23:59:59.999-05:30\",\"metadata\":{\"alpha\":\"sample\"},\"revoked_at\":\"2023-12-31T23:59:59.999-05:30\",\"revoked_immediately\":true,\"status\":\"pending\",\"subscription\":{\"id\":\"subscription_id_88\"},\"validity_days\":-123456789}"
        );
        await mock.Client.Licenses.CreateAsync(PerseidMock.Decode<global::Meteroid.Models.CreateLicense>("{}"));
        Assert.Equal(new[] { "POST /api/v2/licenses" }, mock.Requests);
    }

    [Fact]
    public async Task Retrieve()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"auto_issued\":false,\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"customer\":{\"id\":\"customer_id_19\",\"name\":\"sample\"},\"delivery\":\"offline\",\"ephemeral_hours\":-2147483648,\"has_activation_code\":true,\"id\":\"license_id_13\",\"instance_id\":\"sample\",\"last_refreshed_at\":\"2023-12-31T23:59:59.999-05:30\",\"metadata\":{\"alpha\":\"sample\"},\"revoked_at\":\"2023-12-31T23:59:59.999-05:30\",\"revoked_immediately\":true,\"status\":\"pending\",\"subscription\":{\"id\":\"subscription_id_88\"},\"validity_days\":-123456789}"
        );
        await mock.Client.Licenses.RetrieveAsync("id");
        Assert.Equal(new[] { "GET /api/v2/licenses/id" }, mock.Requests);
    }

    [Fact]
    public async Task RetrieveActivationCode()
    {
        using var mock = new PerseidMock(200, "application/json", "{\"activation_code\":\"sample\"}");
        await mock.Client.Licenses.RetrieveActivationCodeAsync("id");
        Assert.Equal(new[] { "GET /api/v2/licenses/id/activation-code" }, mock.Requests);
    }

    [Fact]
    public async Task Revoke()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"auto_issued\":false,\"created_at\":\"2024-03-15T10:30:45.123+02:00\",\"customer\":{\"id\":\"customer_id_19\",\"name\":\"sample\"},\"delivery\":\"offline\",\"ephemeral_hours\":-2147483648,\"has_activation_code\":true,\"id\":\"license_id_13\",\"instance_id\":\"sample\",\"last_refreshed_at\":\"2023-12-31T23:59:59.999-05:30\",\"metadata\":{\"alpha\":\"sample\"},\"revoked_at\":\"2023-12-31T23:59:59.999-05:30\",\"revoked_immediately\":true,\"status\":\"pending\",\"subscription\":{\"id\":\"subscription_id_88\"},\"validity_days\":-123456789}"
        );
        await mock.Client.Licenses.RevokeAsync("id", PerseidMock.Decode<global::Meteroid.Models.RevokeLicense>("{}"));
        Assert.Equal(new[] { "POST /api/v2/licenses/id/revoke" }, mock.Requests);
    }

    [Fact]
    public async Task SignOffline()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"license\":{\"auto_issued\":false,\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"customer\":{\"id\":\"customer_id_41\",\"name\":\"sample\"},\"delivery\":\"online\",\"ephemeral_hours\":-2147483648,\"has_activation_code\":true,\"id\":\"license_id_78\",\"instance_id\":\"sample\",\"last_refreshed_at\":\"2023-12-31T23:59:59.999-05:30\",\"metadata\":{\"alpha\":\"sample\"},\"revoked_at\":\"2023-12-31T23:59:59.999-05:30\",\"revoked_immediately\":false,\"status\":\"revoked\",\"subscription\":{\"id\":\"subscription_id_8\"},\"validity_days\":-123456789},\"offline_license\":\"sample\"}"
        );
        await mock.Client.Licenses.SignOfflineAsync(
            "id",
            PerseidMock.Decode<global::Meteroid.Models.SignOfflineLicense>("{}")
        );
        Assert.Equal(new[] { "POST /api/v2/licenses/id/sign-offline" }, mock.Requests);
    }

    [Fact]
    public async Task ListSigningKeys()
    {
        using var mock = new PerseidMock(
            200,
            "application/json",
            "{\"endpoints\":{\"activate_url\":\"sample\",\"events_url\":\"sample\",\"jwks_url\":\"sample\",\"refresh_url\":\"sample\"},\"keys\":[{\"created_at\":\"2023-12-31T23:59:59.999-05:30\",\"kid\":\"sample\",\"public_key_pem\":\"sample\",\"retired_at\":\"2024-03-15T10:30:45.123+02:00\",\"status\":\"active\"}]}"
        );
        await mock.Client.Licenses.ListSigningKeysAsync();
        Assert.Equal(new[] { "GET /api/v2/licensing/signing-keys" }, mock.Requests);
    }
}
