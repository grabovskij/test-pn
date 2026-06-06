using System.Reflection;
using Microsoft.AspNetCore.Authorization;
using PnMaterials.WebApi.Authorization;
using PnMaterials.WebApi.Controllers;

namespace PnMaterials.WebApi.Tests;

public class AuthorizationAttributeTests
{
    [Theory]
    [InlineData(nameof(MaterialGroupsController.GetAllAsync), PolicyNames.Policies.MaterialsRead)]
    [InlineData(nameof(MaterialGroupsController.GetByIdAsync), PolicyNames.Policies.MaterialsRead)]
    [InlineData(nameof(MaterialGroupsController.CreateAsync), PolicyNames.Policies.MaterialsWrite)]
    [InlineData(nameof(MaterialGroupsController.UpdateAsync), PolicyNames.Policies.MaterialsWrite)]
    [InlineData(nameof(MaterialGroupsController.DeleteAsync), PolicyNames.Policies.MaterialsWrite)]
    public void MaterialGroupsController_Methods_HaveExpectedPolicy(string methodName, string expectedPolicy)
    {
        AssertMethodHasPolicy(typeof(MaterialGroupsController), methodName, expectedPolicy);
    }

    [Theory]
    [InlineData(nameof(MaterialsController.GetAllAsync), PolicyNames.Policies.MaterialsRead)]
    [InlineData(nameof(MaterialsController.GetByCodeAsync), PolicyNames.Policies.MaterialsRead)]
    [InlineData(nameof(MaterialsController.CreateAsync), PolicyNames.Policies.MaterialsWrite)]
    [InlineData(nameof(MaterialsController.UpdateAsync), PolicyNames.Policies.MaterialsWrite)]
    [InlineData(nameof(MaterialsController.DeleteAsync), PolicyNames.Policies.MaterialsWrite)]
    public void MaterialsController_Methods_HaveExpectedPolicy(string methodName, string expectedPolicy)
    {
        AssertMethodHasPolicy(typeof(MaterialsController), methodName, expectedPolicy);
    }

    [Theory]
    [InlineData(nameof(PurchaseRequestsController.GetAllAsync), PolicyNames.Policies.RequestsRead)]
    [InlineData(nameof(PurchaseRequestsController.GetByNumberAsync), PolicyNames.Policies.RequestsRead)]
    [InlineData(nameof(PurchaseRequestsController.CreateAsync), PolicyNames.Policies.RequestsWrite)]
    [InlineData(nameof(PurchaseRequestsController.UpdateAsync), PolicyNames.Policies.RequestsWrite)]
    [InlineData(nameof(PurchaseRequestsController.ChangeStatusAsync), PolicyNames.Policies.RequestsChangeStatus)]
    public void PurchaseRequestsController_Methods_HaveExpectedPolicy(string methodName, string expectedPolicy)
    {
        AssertMethodHasPolicy(typeof(PurchaseRequestsController), methodName, expectedPolicy);
    }

    private static void AssertMethodHasPolicy(Type controllerType, string methodName, string expectedPolicy)
    {
        var method = controllerType.GetMethod(methodName, BindingFlags.Instance | BindingFlags.Public);
        Assert.NotNull(method);

        var attr = method!.GetCustomAttribute<AuthorizeAttribute>();
        Assert.NotNull(attr);
        Assert.Equal(expectedPolicy, attr!.Policy);
    }
}
