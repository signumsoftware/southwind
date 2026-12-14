import * as React from 'react'
import { RouteObject } from 'react-router'
import { Navigator } from '@framework/Navigator'
import { EntityLine, TypeContext } from '@framework/Lines'
import { AppGrantsClient } from '@extensions/Signum.Authorization.AppGrants/AppGrantsClient'
import { GrantEntity } from '@extensions/Signum.Authorization.AppGrants/Signum.Authorization.AppGrants'
import { SouthwindAppGrantsMessage, SouthwindGrantMixin } from './Southwind.AppGrants'

export namespace SouthwindAppGrantsClient {

  export function start(options: { routes: RouteObject[] }): void {
    AppGrantsClient.start(options);

    // Also on the consent page: the user limits the App to a role and / or a customer
    Navigator.getSettings(GrantEntity)!.overrideView(rep => {
      rep.insertAfterLine(g => g.user, ctx => [<GrantLimits key="southwind-grant-limits" ctx={ctx.subCtx(SouthwindGrantMixin)} />]);
    });
  }
}

function GrantLimits(p: { ctx: TypeContext<SouthwindGrantMixin> }): React.JSX.Element {
  const ctx = p.ctx.subCtx({ labelColumns: 3 });
  return (
    <div className="my-3">
      <EntityLine ctx={ctx.subCtx(m => m.role)} helpText={SouthwindAppGrantsMessage.TheAppNeverGetsMoreRightsThanTheUserWithARoleItGetsNoMoreThanThisRoleEither.niceToString()} />
      <EntityLine ctx={ctx.subCtx(m => m.customer)} helpText={SouthwindAppGrantsMessage.WithARoleLikeCustomerAppTheAppOnlySeesTheOrdersOfThisCustomer.niceToString()} />
    </div>
  );
}
