using Signum.Authorization;
using Southwind.Customers;

namespace Southwind.AppGrants;

/// <summary>
/// The user's choice for one App, on the consent page: the <see cref="Role"/> the App is limited to (intersected with the
/// user's role) and the <see cref="Customer"/> it may see (through <see cref="SouthwindTypeCondition.CurrentCustomer"/>).
/// </summary>
public class SouthwindGrantMixin : MixinEntity
{
    SouthwindGrantMixin(ModifiableEntity mainEntity, MixinEntity? next) : base(mainEntity, next)
    {
    }

    /// <summary>Intersected with the user's role: the App never gets more rights than the user, nor than this role.</summary>
    [Description("Limit to role")]
    public Lite<RoleEntity>? Role { get; set; }

    /// <summary>Only for the roles that use <see cref="SouthwindTypeCondition.CurrentCustomer"/> (Customer App).</summary>
    [Description("Limit to customer")]
    [ImplementedBy(typeof(CompanyEntity), typeof(PersonEntity))]
    public Lite<CustomerEntity>? Customer { get; set; }
}

public enum SouthwindAppGrantsMessage
{
    [Description("The App never gets more rights than the user. With a role, it gets no more than this role either.")]
    TheAppNeverGetsMoreRightsThanTheUserWithARoleItGetsNoMoreThanThisRoleEither,
    [Description("With a role like Customer App, the App only sees the orders of this customer.")]
    WithARoleLikeCustomerAppTheAppOnlySeesTheOrdersOfThisCustomer,
}
