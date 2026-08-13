using System.Reflection;
using AssignmentManagment.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace AssignmentManagment.Tests;

/// <summary>
/// Verifies that every API endpoint is protected by [Authorize] (or explicitly
/// marked [AllowAnonymous] for the login/register flows) and that the expected
/// role-based rules are in place for the core workflows.
/// </summary>
public class AuthorizationTests
{
    private static readonly Assembly ApiAssembly = typeof(SubmissionAssignmentController).Assembly;

    private static IEnumerable<Type> ApiControllers()
    {
        return ApiAssembly.GetTypes()
            .Where(t => typeof(ControllerBase).IsAssignableFrom(t) && t.Name.EndsWith("Controller") && !t.IsAbstract);
    }

    private static IEnumerable<MethodInfo> Actions(Type controller)
    {
        return controller.GetMethods(BindingFlags.Public | BindingFlags.Instance)
            .Where(m => m.GetCustomAttributes().Any(a => a is HttpGetAttribute or HttpPostAttribute or HttpPutAttribute or HttpDeleteAttribute));
    }

    private static T? AttributeOn<T>(MethodInfo method) where T : Attribute
    {
        return method.GetCustomAttribute<T>() ?? method.DeclaringType?.GetCustomAttribute<T>();
    }

    [Fact]
    public void EveryEndpoint_IsProtected_OrExplicitlyAnonymous()
    {
        var open = new List<string>();
        foreach (var controller in ApiControllers())
        {
            foreach (var action in Actions(controller))
            {
                var isAnonymous = AttributeOn<AllowAnonymousAttribute>(action) != null;
                var isAuthorized = AttributeOn<AuthorizeAttribute>(action) != null;
                if (!isAnonymous && !isAuthorized)
                {
                    open.Add($"{controller.Name}.{action.Name}");
                }
            }
        }
        Assert.True(open.Count == 0, $"Endpoints missing [Authorize]/[AllowAnonymous]: {string.Join(", ", open)}");
    }

    [Fact]
    public void LoginAndRegister_ArePublic()
    {
        var userController = ApiAssembly.GetType("AssignmentManagment.Controller.UserController")!;

        Assert.NotNull(userController.GetMethod("Login")!.GetCustomAttribute<AllowAnonymousAttribute>());
        Assert.NotNull(userController.GetMethod("Register")!.GetCustomAttribute<AllowAnonymousAttribute>());
    }

    [Fact]
    public void UserManagement_IsAdminOnly()
    {
        var userController = ApiAssembly.GetType("AssignmentManagment.Controller.UserController")!;

        Assert.True(RolesOf(userController.GetMethod("Create")!) is ["Admin"]);
        Assert.True(RolesOf(userController.GetMethod("Update")!) is ["Admin"]);
        Assert.True(RolesOf(userController.GetMethod("Delete")!) is ["Admin"]);
        Assert.Equal(["Admin", "Teacher"], RolesOf(userController.GetMethod("GetAll")!));
    }

    [Fact]
    public void AssignmentManagement_RequiresTeacherOrAdmin()
    {
        var assignmentController = ApiAssembly.GetType("AssignmentManagment.Controllers.AssignmentController")!;

        Assert.Equal(["Teacher", "Admin"], RolesOf(assignmentController.GetMethod("Create")!));
        Assert.Equal(["Teacher", "Admin"], RolesOf(assignmentController.GetMethod("Update")!));
        Assert.Equal(["Teacher", "Admin"], RolesOf(assignmentController.GetMethod("Delete")!));
        Assert.Equal(["Student", "Teacher", "Admin"], RolesOf(assignmentController.GetMethod("GetAll")!));
    }

    [Fact]
    public void SubmissionWorkflow_AllowsAllAuthenticatedRoles_ForReads()
    {
        var controller = ApiAssembly.GetType("AssignmentManagment.Controllers.SubmissionAssignmentController")!;

        Assert.Equal(["Student", "Teacher", "Admin"], RolesOf(controller.GetMethod("GetAll")!));
        Assert.Equal(["Student", "Teacher", "Admin"], RolesOf(controller.GetMethod("GetMine")!));
    }

    private static string[] RolesOf(MethodInfo method)
    {
        var auth = method.GetCustomAttribute<AuthorizeAttribute>()
            ?? method.DeclaringType?.GetCustomAttribute<AuthorizeAttribute>();
        if (auth == null) return [];
        return string.IsNullOrEmpty(auth.Roles) ? [] : auth.Roles.Split(',').Select(r => r.Trim()).ToArray();
    }
}
