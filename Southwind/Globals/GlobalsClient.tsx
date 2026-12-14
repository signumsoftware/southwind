import * as React from 'react'
import { RouteObject } from 'react-router'
import { Navigator, EntitySettings } from '@framework/Navigator'

import { UserEntity } from '@extensions/Signum.Authorization/Signum.Authorization'

import { EntityLine } from '@framework/Lines'
import { SearchValueLine } from '@framework/Search'
import { GrantEntity } from '@extensions/Signum.Authorization.AppGrants/Signum.Authorization.AppGrants'
import { ApplicationConfigurationEntity, UserEmployeeMixin } from './Southwind.Globals'

export namespace GlobalsClient {
  
  export function start(options: { routes: RouteObject[] }): void {
  
    Navigator.addSettings(new EntitySettings(ApplicationConfigurationEntity, a => import('./ApplicationConfiguration')));
    


    Navigator.getSettings(UserEntity)!.overrideView((rep) => {
      rep.insertAfterLine(u => u.role, ctx => [
        <EntityLine ctx={ctx.subCtx(UserEmployeeMixin).subCtx(uem => uem.employee)} />,
        /*AppGrants*/...(!ctx.value.isNew && GrantEntity.tryTypeInfo() ? [<SearchValueLine ctx={ctx} findOptions={GrantEntity.findOptions(token => ({
          filterOptions: [
            token(a => a.user).filter("EqualTo", ctx.value, { frozen: true }),
            token(a => a.state).filter("EqualTo", "Active", { pinned: { active: "WhenHasValue" } }),
          ]
        }))} />] : [])/*AppGrants*/
      ])
    });
  
  }
}
