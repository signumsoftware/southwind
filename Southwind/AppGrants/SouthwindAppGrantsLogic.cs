using Signum.API;
using Signum.Authorization;
using Signum.Authorization.AppGrants;
using Signum.Authorization.Rules;
using Southwind.Customers;
using Southwind.Globals;
using Southwind.Orders;

namespace Southwind.AppGrants;

/// <summary>An active Grant in Southwind: the role of the App and the customer it may see.</summary>
public class SouthwindGrantInfo : GrantInfo
{
    public SouthwindGrantInfo(GrantEntity grant) : base(grant)
    {
        var gm = grant.Mixin<SouthwindGrantMixin>();
        Role = gm.Role;
        Customer = gm.Customer;
    }

    public override Lite<RoleEntity>? Role { get; }

    /// <summary>The customer whose orders the App may see; null: all.</summary>
    public Lite<CustomerEntity>? Customer { get; }

    /// <summary>The customer of the current request's Grant, or null if the user is not acting through an App or the Grant sets none.</summary>
    public static Lite<CustomerEntity>? CurrentCustomer => (AppGrantsLogic.CurrentGrant as SouthwindGrantInfo)?.Customer;
}

public static class SouthwindAppGrantsLogic
{
    /// <summary>
    /// Apps (CLI, MCP clients, third-party web apps) acting on behalf of users, limited by <see cref="SouthwindGrantMixin"/>.
    /// Needs the mixin declared on <see cref="GrantEntity"/>.
    /// </summary>
    public static void Start(SchemaBuilder sb)
    {
        if (sb.AlreadyDefined(MethodInfo.GetCurrentMethod()))
            return;

        AppGrantsLogic.Start(sb, (grant, app) => new SouthwindGrantInfo(grant));
        AppGrantsLogic.RegisterUserTypeCondition(sb, SouthwindTypeCondition.UserEntities);

        // Without a Grant, or a Grant with no customer, everything passes: the role decides
        TypeConditionLogic.Register<OrderEntity>(SouthwindTypeCondition.CurrentCustomer,
            o => SouthwindGrantInfo.CurrentCustomer == null || o.Customer.Is(SouthwindGrantInfo.CurrentCustomer));
        TypeConditionLogic.Register<CompanyEntity>(SouthwindTypeCondition.CurrentCustomer,
            c => SouthwindGrantInfo.CurrentCustomer == null || c.Is(SouthwindGrantInfo.CurrentCustomer));
        TypeConditionLogic.Register<PersonEntity>(SouthwindTypeCondition.CurrentCustomer,
            p => SouthwindGrantInfo.CurrentCustomer == null || p.Is(SouthwindGrantInfo.CurrentCustomer));

        // The namespace has no entities, only the mixin: send it to whoever can see Grants
        if (sb.WebServerBuilder != null)
            ReflectionServer.RegisterLike(typeof(SouthwindGrantMixin), () =>
                TypeAuthLogic.GetAllowed(typeof(GrantEntity)).MaxUI() >= TypeAllowedBasic.Read);
    }
}
