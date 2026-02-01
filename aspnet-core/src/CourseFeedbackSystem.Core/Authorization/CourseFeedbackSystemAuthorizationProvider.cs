using Abp.Authorization;
using Abp.Localization;
using Abp.MultiTenancy;

namespace CourseFeedbackSystem.Authorization;

public class CourseFeedbackSystemAuthorizationProvider : AuthorizationProvider
{
    public override void SetPermissions(IPermissionDefinitionContext context)
    {
        context.CreatePermission(PermissionNames.Pages_Users, L("Users"));
        context.CreatePermission(PermissionNames.Pages_Users_Activation, L("UsersActivation"));
        context.CreatePermission(PermissionNames.Pages_Roles, L("Roles"));
        var courses = context.CreatePermission(PermissionNames.Pages_Courses, L("Courses"));
        courses.CreateChildPermission(PermissionNames.Pages_Courses_Create, L("CreateNewCourse"));
        courses.CreateChildPermission(PermissionNames.Pages_Courses_Edit, L("EditCourse"));
        courses.CreateChildPermission(PermissionNames.Pages_Courses_Delete, L("DeleteCourse"));

        var feedbacks = context.CreatePermission(PermissionNames.Pages_Feedbacks, L("Feedbacks"));
        feedbacks.CreateChildPermission(PermissionNames.Pages_Feedbacks_Create, L("CreateNewFeedback"));
        feedbacks.CreateChildPermission(PermissionNames.Pages_Feedbacks_Edit, L("EditFeedback"));
        feedbacks.CreateChildPermission(PermissionNames.Pages_Feedbacks_Delete, L("DeleteFeedback"));

        context.CreatePermission(PermissionNames.Pages_Tenants, L("Tenants"), multiTenancySides: MultiTenancySides.Host);
    }

    private static ILocalizableString L(string name)
    {
        return new LocalizableString(name, CourseFeedbackSystemConsts.LocalizationSourceName);
    }
}

